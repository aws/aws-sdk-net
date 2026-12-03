/*
 * Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */

using Amazon.CognitoIdentity.Model;
using Amazon.Runtime;
using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Amazon.CognitoIdentity
{
    /// <summary>
    /// Temporary, short-lived session credentials that are automatically retrieved from
    /// Amazon Cognito Identity Service and AWS Security Token Service.
    /// Depending on configured Logins, credentials may be authenticated or unauthenticated.
    /// </summary>
    public partial class CognitoAWSCredentials : RefreshingAWSCredentials
    {
        /// <inheritdoc/>
        protected sealed override bool UsesManagedRefreshLifecycle => true;

        #region Private members
        private static object refreshIdLock = new object();
        private readonly object identityChangeEventLock = new object();
        private string identityId;
        private static int DefaultDurationSeconds = (int)TimeSpan.FromHours(1).TotalSeconds;
        private IAmazonCognitoIdentity cib;
        private IAmazonSecurityTokenService sts;
        private bool IsIdentitySet
        {
            get
            {
                if (string.IsNullOrEmpty(identityId))
                {
                    identityId = GetCachedIdentityId();
                }
                return !string.IsNullOrEmpty(identityId);
            }
        }

        // Updates IdentityId to new value and fires IdentityChangedEvent
        private void UpdateIdentity(string newIdentityId)
        {
            // The identity this resolution was for has been discarded while it was running: Clear() or
            // RemoveLogin() logged the user out, on another thread, after the request was sent. Writing the identity
            // back here would restore it and its cache entry, so the logged-out identity would be used for the next
            // resolution and the logout would never take effect. The resolved credentials are discarded with it;
            // the caching provider drops them because the cache no longer holds the state the refresh began from.
            if (WasResetDuringFetch)
                return;

            // No-op if new IdentityId is same as old
            if (string.Equals(identityId, newIdentityId, StringComparison.Ordinal))
                return;

            //save the new identity id and destroy the credentials associated with the old id.
            CacheIdentityId(newIdentityId);
            // Not ClearCredentials(): this runs from inside our own fetch, which is resolving the new identity, so
            // the attempt's outcome is current and must still be recorded. ClearCredentials() would mark it as
            // belonging to discarded state, which threw away the first non-recoverable error and sent the next
            // caller back to Cognito instead of raising it from the error cache.
            DiscardCachedStateForIdentityChange();

            // Swap in new identity
            string oldIdentityId = identityId;
            identityId = newIdentityId;
            // Fire the event
            var handler = mIdentityChangedEvent;
            if (handler != null)
            {
                var args = new IdentityChangedArgs(oldIdentityId, newIdentityId);
                handler(this, args);
            }
        }

        #endregion

        #region protected methods and enum

        /// <summary>
        /// Returns clone of the Logins dictionary
        /// </summary>
        /// <returns>The Clone of Logins dictionary.</returns>
        protected Dictionary<string, string> CloneLogins
        {
            get
            {
                Dictionary<string, string> ret = new Dictionary<string, string>(Logins.Count,
                                                                    Logins.Comparer);
                foreach (KeyValuePair<string, string> entry in Logins)
                {
                    ret.Add(entry.Key, entry.Value);
                }

                return ret;
            }
        }

        /// <summary>
        /// Gives a namespaced key for supporting multiple identity pool id's
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected string GetNamespacedKey(string key)
        {
            return key + ":" + IdentityPoolId;
        }

        [Flags]
        private enum RefreshIdentityOptions
        {
            /// <summary>
            /// Dont refresh identity. 
            /// </summary>
            None = 0,

            /// <summary>
            /// Refresh if Id not set or If Identity Provider is BYOI
            /// </summary>
            Refresh = 1
        }


        #endregion

        #region Public properties, methods, classes, and events

        /// <summary>
        /// Information about an identity change in the CognitoAWSCredentials.
        /// </summary>
        public class IdentityChangedArgs : EventArgs
        {
            /// <summary>
            /// Gets the OldIdentityId property.
            /// </summary>
            public string OldIdentityId { get; private set; }

            /// <summary>
            /// Gets the NewIdentityId property.
            /// </summary>
            public string NewIdentityId { get; private set; }

            internal IdentityChangedArgs(string oldIdentityId, string newIdentityId)
            {
                OldIdentityId = oldIdentityId;
                NewIdentityId = newIdentityId;
            }
        }

        /// <summary>
        /// Information about the state of the identity
        /// </summary>
        public class IdentityState
        {
            /// <summary>
            /// Gets the Identity Id
            /// </summary>
            public string IdentityId { get; private set; }

            /// <summary>
            /// Gets the Login Provider
            /// </summary>
            public string LoginProvider { get; private set; }

            /// <summary>
            /// Gets the Login Token
            /// </summary>
            public string LoginToken { get; private set; }

            /// <summary>
            /// Indicates if the identity Id is from cache
            /// </summary>
            public bool FromCache { get; private set; }

            /// <summary>
            /// Creates an instance of the Identity State using identity id , token, provider, fromCache flag
            /// </summary>
            /// <param name="identityId"></param>
            /// <param name="provider"></param>
            /// <param name="token"></param>
            /// <param name="fromCache"></param>
            public IdentityState(string identityId, string provider, string token, bool fromCache)
            {
                IdentityId = identityId;
                LoginProvider = provider;
                LoginToken = token;
                FromCache = fromCache;
            }

            /// <summary>
            /// Creates an instance using the identity id and from cache flag
            /// </summary>
            /// <param name="identityId"></param>
            /// <param name="fromCache"></param>
            public IdentityState(string identityId, bool fromCache)
            {
                IdentityId = identityId;
                FromCache = fromCache;
            }

            /// <summary>
            /// returns true is the Login provider and login token values are present
            /// </summary>
            public bool LoginSpecified
            {
                get
                {
                    return (!string.IsNullOrEmpty(LoginProvider) && string.IsNullOrEmpty(LoginToken));
                }
            }
        }


        /// <summary>
        /// The AWS accountId for the account with Amazon Cognito
        /// </summary>
        public string AccountId { get; private set; }
        /// <summary>
        /// The Amazon Cogntio identity pool to use
        /// </summary>
        public string IdentityPoolId { get; private set; }

        /// <summary>
        /// The ARN of the IAM Role that will be assumed when unauthenticated
        /// </summary>
        public string UnAuthRoleArn { get; private set; }

        /// <summary>
        /// The ARN of the IAM Role that will be assumed when authenticated
        /// </summary>
        public string AuthRoleArn { get; private set; }

        /// <summary>
        /// Logins map used to authenticated with Amazon Cognito.
        /// Note: After modifying this field, you must manually call Clear on this
        /// instance of the CognitoAWSCredentials, as your Identity Id may have changed.
        /// </summary>
        private Dictionary<string, string> Logins { get; set; }

        /// <summary>
        /// Identity State which is returned by refresh identity.
        /// </summary>
        private IdentityState _identityState;

        /// <summary>
        /// Clears current credentials state. This will reset the IdentityId.
        /// Use <see cref="Amazon.Runtime.RefreshingAWSCredentials.ClearCredentials()"/> instead if you just want to trigger a credentials refresh.
        /// </summary>
        public void Clear()
        {
            identityId = null;
            ClearCredentials();
            ClearIdentityCache();
            Logins.Clear();
        }

        /// <summary>
        /// The list of current providers that are used for authenticated credentials.
        /// </summary>
        public string[] CurrentLoginProviders
        {
            get { return this.Logins.Keys.ToArray(); }
        }

        /// <summary>
        /// Returns if the providerName is present in the Logins Collection.
        /// </summary>
        /// <param name="providerName">The provider name for the login (i.e. graph.facebook.com)</param>
        /// <returns>true if the provider name is present in the logins collection, else false</returns>
        public bool ContainsProvider(string providerName)
        {
            return Logins.ContainsKey(providerName);
        }

        /// <summary>
        /// Removes a provider from the collection of logins.
        /// </summary>
        /// <param name="providerName">The provider name for the login (i.e. graph.facebook.com)</param>
        public void RemoveLogin(string providerName)
        {
            this.Logins.Remove(providerName);
            this.ClearCredentials();
        }

        /// <summary>
        /// Adds a login to be used for authenticated requests.
        /// </summary>
        /// <param name="providerName">The provider name for the login (i.e. graph.facebook.com)</param>
        /// <param name="token">The token provided by the identity provider.</param>
        public void AddLogin(string providerName, string token)
        {
            Logins[providerName] = token;
            this.ClearCredentials();
        }

        /// <summary>
        /// Returns count of Login Providers.
        /// </summary>
        /// <returns>The count of the login provider.</returns>
        public int LoginsCount
        {
            get
            {
                return Logins.Count;
            }
        }

        /// <summary>
        /// Gets the Identity Id corresponding to the credentials retrieved from Cognito.
        /// Note: this setting may change during execution. To be notified of its
        /// new value, attach a listener to IdentityChangedEvent
        /// </summary>
        public string GetIdentityId()
        {
            return GetIdentityId(RefreshIdentityOptions.None);
        }

        private string GetIdentityId(RefreshIdentityOptions options)
        {
            // Locking so that concurrent calls do not make separate network calls,
            // and instead wait for the first caller to cache the Identity ID.
            lock (refreshIdLock)
            {
                if (!IsIdentitySet || options == RefreshIdentityOptions.Refresh)
                {
                    _identityState = RefreshIdentity();

                    // Not when the user was logged out while this ran: see UpdateIdentity. Restoring the
                    // login would leave the discarded session's token in Logins for the next resolution.
                    if (!string.IsNullOrEmpty(_identityState.LoginProvider) && !WasResetDuringFetch)
                    {
                        Logins[_identityState.LoginProvider] = _identityState.LoginToken;
                    }
                    UpdateIdentity(_identityState.IdentityId);
                }
            }
            return identityId;
        }

        /// <summary>
        /// Provides a way to override fetching the identity in case of developer authenticated identities.
        /// The default behaviour will be using Cognito to retrieve the identity id.
        /// <para />
        /// If a derived class overrides this method but not <see cref="RefreshIdentityAsync"/>, the default
        /// <see cref="RefreshIdentityAsync"/> calls this method on a thread-pool thread, so the asynchronous methods and
        /// the background refresh, which runs before the credentials expire, use the same identity. Override
        /// <see cref="RefreshIdentityAsync"/> as well to fetch the identity asynchronously.
        /// </summary>
        /// <returns>returns a <see cref="IdentityState"/></returns>
        protected virtual IdentityState RefreshIdentity()
        {
            bool isCached = true;
            if (!IsIdentitySet)
            {
                var getIdRequest = new GetIdRequest
                {
                    AccountId = AccountId,
                    IdentityPoolId = IdentityPoolId,
                    Logins = Logins
                };
#if NETFRAMEWORK
                var response = cib.GetId(getIdRequest);
#else
                var response = Amazon.Runtime.Internal.Util.AsyncHelpers.RunSync<GetIdResponse>(() => cib.GetIdAsync(getIdRequest));
#endif
                isCached = false;
                UpdateIdentity(response.IdentityId);
            }
            return new IdentityState(identityId, isCached);
        }

        /// <summary>
        /// Gets the Identity Id corresponding to the credentials retrieved from Cognito.
        /// Note: this setting may change during execution. To be notified of its
        /// new value, attach a listener to IdentityChangedEvent
        /// </summary>
        public async System.Threading.Tasks.Task<string> GetIdentityIdAsync()
        {
            return await GetIdentityIdAsync(RefreshIdentityOptions.None).ConfigureAwait(false);
        }

        private async System.Threading.Tasks.Task<string> GetIdentityIdAsync(RefreshIdentityOptions options)
        {
            if (!IsIdentitySet || options == RefreshIdentityOptions.Refresh)
            {
                _identityState = await RefreshIdentityAsync().ConfigureAwait(false);
                // Not when the user was logged out while this ran: see UpdateIdentity. Restoring the
                // login would leave the discarded session's token in Logins for the next resolution.
                if (!string.IsNullOrEmpty(_identityState.LoginProvider) && !WasResetDuringFetch)
                {
                    Logins[_identityState.LoginProvider] = _identityState.LoginToken;
                }
                UpdateIdentity(_identityState.IdentityId);
            }
            return identityId;
        }


        /// <summary>
        /// Provides a way to override fetching the identity in case of developer authenticated identities.
        /// The default behaviour will be using Cognito to retrieve the identity id. If a derived class overrides
        /// <see cref="RefreshIdentity"/> but not this method, the default implementation calls
        /// <see cref="RefreshIdentity"/> on a thread-pool thread instead.
        /// </summary>
        /// <returns>returns a <see cref="IdentityState"/></returns>
        public virtual async System.Threading.Tasks.Task<IdentityState> RefreshIdentityAsync()
        {
            // The credentials refresh in the background before they expire, and that refresh is asynchronous. A derived
            // class that implements developer authenticated identities by overriding only the synchronous
            // RefreshIdentity must still supply its identity and login token there. The override is called under the
            // same lock as on the synchronous path (see GetIdentityId), so calls to it stay serialized.
            if (OverridesOnlySynchronousRefreshIdentity)
            {
                return await System.Threading.Tasks.Task.Run(() =>
                {
                    lock (refreshIdLock)
                    {
                        return RefreshIdentity();
                    }
                }).ConfigureAwait(false);
            }

            bool isCached = true;
            if (!IsIdentitySet)
            {
                var getIdRequest = new GetIdRequest
                {
                    AccountId = AccountId,
                    IdentityPoolId = IdentityPoolId,
                    Logins = Logins
                };
                var response = await cib.GetIdAsync(getIdRequest).ConfigureAwait(false);
                isCached = false;
                UpdateIdentity(response.IdentityId);
            }
            return new IdentityState(identityId, isCached);
        }

        // 0 until OverridesOnlySynchronousRefreshIdentity has been determined, then 1 when it is true and 2 when it is false.
        // Accessed through Volatile.
        private int _refreshIdentityOverride;

        /// <summary>
        /// True when the class of this instance overrides <see cref="RefreshIdentity"/> but not
        /// <see cref="RefreshIdentityAsync"/>. Determined once, from the methods that delegates to the two virtual
        /// methods bind to.
        /// </summary>
        private bool OverridesOnlySynchronousRefreshIdentity
        {
            get
            {
                var value = System.Threading.Volatile.Read(ref _refreshIdentityOverride);
                if (value == 0)
                {
                    Func<IdentityState> refreshIdentity = RefreshIdentity;
                    Func<System.Threading.Tasks.Task<IdentityState>> refreshIdentityAsync = RefreshIdentityAsync;
                    value = refreshIdentity.Method.DeclaringType != typeof(CognitoAWSCredentials)
                        && refreshIdentityAsync.Method.DeclaringType == typeof(CognitoAWSCredentials) ? 1 : 2;
                    System.Threading.Volatile.Write(ref _refreshIdentityOverride, value);
                }
                return value == 1;
            }
        }

        /// <summary>
        /// Checks the exception from a call that used an identity id and determines if the 
        /// failure was caused by a cached identity id. If it was determined then the cache
        /// is cleared and true is return.
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private bool ShouldRetry(AmazonCognitoIdentityException e)
        {
            if ((_identityState.LoginSpecified) &&
                    ((e is NotAuthorizedException && e.Message.StartsWith("Access to Identity", StringComparison.OrdinalIgnoreCase)) ||
                      e is Amazon.CognitoIdentity.Model.ResourceNotFoundException)
               )
            {
                this.identityId = null;
                this.ClearIdentityCache();

                return true;
            }

            return false;
        }
        private EventHandler<IdentityChangedArgs> mIdentityChangedEvent;

        /// <summary>
        /// Event for identity change notifications.
        /// This event will fire whenever the Identity Id changes.
        /// </summary>
        public event EventHandler<IdentityChangedArgs> IdentityChangedEvent
        {
            add
            {
                lock (identityChangeEventLock)
                {
                    mIdentityChangedEvent += value;
                }
            }
            remove
            {
                lock (identityChangeEventLock)
                {
                    mIdentityChangedEvent -= value;
                }
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Constructs a new CognitoAWSCredentials instance, which will use the
        /// specified Amazon Cognito identity pool to get short lived session credentials.
        /// </summary>
        /// <param name="identityPoolId">The Amazon Cogntio identity pool to use</param>
        /// <param name="region">Region to use when accessing Amazon Cognito and AWS Security Token Service.</param>
        public CognitoAWSCredentials(string identityPoolId, RegionEndpoint region)
            : this(
                accountId: null, identityPoolId: identityPoolId,
                unAuthRoleArn: null, authRoleArn: null,
                region: region)
        { }

        /// <summary>
        /// Constructs a new CognitoAWSCredentials instance, which will use the
        /// specified Amazon Cognito identity pool to make a requests to the
        /// AWS Security Token Service (STS) to request short lived session credentials.
        /// </summary>
        /// <param name="accountId">The AWS accountId for the account with Amazon Cognito</param>
        /// <param name="identityPoolId">The Amazon Cogntio identity pool to use</param>
        /// <param name="unAuthRoleArn">The ARN of the IAM Role that will be assumed when unauthenticated</param>
        /// <param name="authRoleArn">The ARN of the IAM Role that will be assumed when authenticated</param>
        /// <param name="region">Region to use when accessing Amazon Cognito and AWS Security Token Service.</param>
        public CognitoAWSCredentials(
            string accountId, string identityPoolId,
            string unAuthRoleArn, string authRoleArn,
            RegionEndpoint region)
            : this(
                accountId, identityPoolId,
                unAuthRoleArn, authRoleArn,
                new AmazonCognitoIdentityClient(new AnonymousAWSCredentials(), region),
                new AmazonSecurityTokenServiceClient(new AnonymousAWSCredentials(), region))
        { }

        /// <summary>
        /// Constructs a new CognitoAWSCredentials instance, which will use the
        /// specified Amazon Cognito identity pool to make a requests to the
        /// AWS Security Token Service (STS) to request short lived session credentials.
        /// </summary>
        /// <param name="accountId">The AWS accountId for the account with Amazon Cognito</param>
        /// <param name="identityPoolId">The Amazon Cogntio identity pool to use</param>
        /// <param name="unAuthRoleArn">The ARN of the IAM Role that will be assumed when unauthenticated</param>
        /// <param name="authRoleArn">The ARN of the IAM Role that will be assumed when authenticated</param>
        /// <param name="cibClient">Preconfigured Cognito Identity client to make requests with</param>
        /// <param name="stsClient">>Preconfigured STS client to make requests with</param>
        public CognitoAWSCredentials(
            string accountId, string identityPoolId,
            string unAuthRoleArn, string authRoleArn,
            IAmazonCognitoIdentity cibClient, IAmazonSecurityTokenService stsClient)
        {
            if (string.IsNullOrEmpty(identityPoolId)) throw new ArgumentNullException("identityPoolId");
            if (cibClient == null) throw new ArgumentNullException("cibClient");
            if ((unAuthRoleArn != null || authRoleArn != null) && stsClient == null) throw new ArgumentNullException("stsClient");

            AccountId = accountId;
            IdentityPoolId = identityPoolId;
            UnAuthRoleArn = unAuthRoleArn;
            AuthRoleArn = authRoleArn;
            Logins = new Dictionary<string, string>(StringComparer.Ordinal);
            cib = cibClient;
            sts = stsClient;
            //check cache for identity id
            string cachedIdentity = GetCachedIdentityId();

            if (!string.IsNullOrEmpty(cachedIdentity))
            {
                UpdateIdentity(cachedIdentity);
                //update the credentials from cache
                currentState = GetCachedCredentials();
            }

        }

        #endregion

        #region Overrides

        /// <summary>
        /// Retrieves credentials from Cognito Identity and optionally STS
        /// </summary>
        /// <returns></returns>
        protected override async System.Threading.Tasks.Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
        {
            CredentialsRefreshState credentialsState;

            // Pick role to use, depending on Logins
            string roleArn = UnAuthRoleArn;
            if (Logins.Count > 0)
                roleArn = AuthRoleArn;
            bool roleSpecified = !string.IsNullOrEmpty(roleArn);

            // Get credentials from determined role or from identity pool
            if (roleSpecified)
                credentialsState = await GetCredentialsForRoleAsync(roleArn).ConfigureAwait(false);
            else
                credentialsState = await GetPoolCredentialsAsync().ConfigureAwait(false);

            CacheCredentials(credentialsState);

            return credentialsState;
        }

        private async System.Threading.Tasks.Task<CredentialsRefreshState> GetCredentialsForRoleAsync(string roleArn)
        {
            CredentialsRefreshState credentialsState;
            // Retrieve Open Id Token
            // (Reuses existing IdentityId or creates a new one)
            var identity = await GetIdentityIdAsync(RefreshIdentityOptions.Refresh).ConfigureAwait(false);
            var getTokenRequest = new GetOpenIdTokenRequest { IdentityId = identity };
            // If logins are set, pass them to the GetOpenId call
            if (Logins.Count > 0)
                getTokenRequest.Logins = Logins;

            bool retry = false;
            GetOpenIdTokenResponse getTokenResult = null;
            try
            {
                getTokenResult = await cib.GetOpenIdTokenAsync(getTokenRequest).ConfigureAwait(false);
            }
            catch (AmazonCognitoIdentityException e)
            {
                if (ShouldRetry(e))
                    retry = true;
                else
                    throw;
            }

            if (retry)
            {
                return await GetCredentialsForRoleAsync(roleArn).ConfigureAwait(false);
            }

            string token = getTokenResult.Token;

            // IdentityId may have changed, save the new value
            UpdateIdentity(getTokenResult.IdentityId);

            // Assume role with Open Id Token
            var assumeRequest = new AssumeRoleWithWebIdentityRequest
            {
                WebIdentityToken = token,
                RoleArn = roleArn,
                RoleSessionName = "NetProviderSession",
                DurationSeconds = DefaultDurationSeconds
            };
            var credentials = (await sts.AssumeRoleWithWebIdentityAsync(assumeRequest).ConfigureAwait(false)).Credentials;

            // Return new refresh state (credentials and expiration)
            credentialsState = new CredentialsRefreshState(credentials.GetCredentials(), credentials.Expiration.GetValueOrDefault());
            return credentialsState;
        }

        // Retrieves credentials for the roles defined on the identity pool
        private async System.Threading.Tasks.Task<CredentialsRefreshState> GetPoolCredentialsAsync()
        {
            CredentialsRefreshState credentialsState;
            var identity = await GetIdentityIdAsync(RefreshIdentityOptions.Refresh).ConfigureAwait(false);
            var getCredentialsRequest = new GetCredentialsForIdentityRequest { IdentityId = identity };
            if (Logins.Count > 0)
                getCredentialsRequest.Logins = Logins;
            if (_identityState != null && !string.IsNullOrEmpty(_identityState.LoginToken))
            {
                getCredentialsRequest.Logins = new Dictionary<string, string>();
                getCredentialsRequest.Logins.Add("cognito-identity.amazonaws.com", _identityState.LoginToken);
            }

            bool retry = false;
            GetCredentialsForIdentityResponse response = null;
            try
            {
                response = (await cib.GetCredentialsForIdentityAsync(getCredentialsRequest).ConfigureAwait(false));
                // IdentityId may have changed, save the new value
                UpdateIdentity(response.IdentityId);
            }
            catch (AmazonCognitoIdentityException e)
            {
                if (ShouldRetry(e))
                    retry = true;
                else
                    throw;
            }

            if (retry)
            {
                return await GetPoolCredentialsAsync().ConfigureAwait(false);
            }


            var credentials = response.Credentials;
            credentialsState = new CredentialsRefreshState(credentials.GetCredentials(), credentials.Expiration.GetValueOrDefault());
            return credentialsState;
        }

        /// <summary>
        /// Retrieves credentials from Cognito Identity and optionally STS
        /// </summary>
        /// <returns></returns>
        protected override CredentialsRefreshState GenerateNewCredentials()
        {
            CredentialsRefreshState credentialsState;

            // Pick role to use, depending on Logins
            string roleArn = UnAuthRoleArn;
            if (Logins.Count > 0)
                roleArn = AuthRoleArn;
            bool roleSpecified = !string.IsNullOrEmpty(roleArn);

            // Get credentials from determined role or from identity pool
            if (roleSpecified)
                credentialsState = GetCredentialsForRole(roleArn);
            else
                credentialsState = GetPoolCredentials();

            CacheCredentials(credentialsState);

            // Return new refresh state (credentials and expiration)
            return credentialsState;
        }

        // Retrieves credentials for the roles defined on the identity pool
        private CredentialsRefreshState GetPoolCredentials()
        {
            CredentialsRefreshState credentialsState;
            var identity = this.GetIdentityId(RefreshIdentityOptions.Refresh);
            var getCredentialsRequest = new GetCredentialsForIdentityRequest { IdentityId = identity };

            if (Logins.Count > 0)
                getCredentialsRequest.Logins = Logins;

            //incase its BYOI provider override the logins dictionary with the new instance and set the values for cognito-identity provider
            if (_identityState != null && !string.IsNullOrEmpty(_identityState.LoginToken))
            {
                getCredentialsRequest.Logins = new Dictionary<string, string>();
                getCredentialsRequest.Logins["cognito-identity.amazonaws.com"] = _identityState.LoginToken;
            }

            bool retry = false;
            GetCredentialsForIdentityResponse response = null;
            try
            {
                response = GetCredentialsForIdentity(getCredentialsRequest);
            }
            catch (AmazonCognitoIdentityException e)
            {
                if (ShouldRetry(e))
                    retry = true;
                else
                    throw;
            }

            if (retry)
            {
                return GetPoolCredentials();
            }

            // IdentityId may have changed, save the new value
            UpdateIdentity(response.IdentityId);

            var credentials = response.Credentials;
            credentialsState = new CredentialsRefreshState(credentials.GetCredentials(), credentials.Expiration.GetValueOrDefault());
            return credentialsState;
        }

        // Retrieves credentials for the specific role, by making a call to STS
        private CredentialsRefreshState GetCredentialsForRole(string roleArn)
        {
            CredentialsRefreshState credentialsState;
            // Retrieve Open Id Token
            // (Reuses existing IdentityId or creates a new one)
            var identity = this.GetIdentityId(RefreshIdentityOptions.Refresh);
            var getTokenRequest = new GetOpenIdTokenRequest { IdentityId = identity };
            // If logins are set, pass them to the GetOpenId call
            if (Logins.Count > 0)
                getTokenRequest.Logins = Logins;

            bool retry = false;
            GetOpenIdTokenResponse getTokenResult = null;
            try
            {
                getTokenResult = GetOpenId(getTokenRequest);
            }
            catch (AmazonCognitoIdentityException e)
            {
                if (ShouldRetry(e))
                    retry = true;
                else
                    throw;
            }

            if (retry)
            {
                return GetCredentialsForRole(roleArn);
            }

            string token = getTokenResult.Token;

            // IdentityId may have changed, save the new value
            UpdateIdentity(getTokenResult.IdentityId);

            // Assume role with Open Id Token
            var assumeRequest = new AssumeRoleWithWebIdentityRequest
            {
                WebIdentityToken = token,
                RoleArn = roleArn,
                RoleSessionName = "NetProviderSession",
                DurationSeconds = DefaultDurationSeconds
            };
            var credentials = GetStsCredentials(assumeRequest);

            credentialsState = new CredentialsRefreshState(credentials.GetCredentials(), credentials.Expiration.GetValueOrDefault());
            return credentialsState;
        }

        /// <summary>
        /// In addition to the errors that <see cref="RefreshingAWSCredentials"/> treats as non-recoverable, these errors
        /// from Amazon Cognito Identity are non-recoverable, because retrying cannot succeed until the application or
        /// the identity pool's configuration changes:
        /// <list type="bullet">
        /// <item><see cref="NotAuthorizedException"/>: Amazon Cognito rejected the identity or its logins, for example
        /// because an identity provider login token has expired or is invalid. The application must supply a new login
        /// (see <see cref="AddLogin"/>).</item>
        /// <item><see cref="Amazon.CognitoIdentity.Model.ResourceNotFoundException"/>: the identity pool or the
        /// identity does not exist, for example because it was deleted.</item>
        /// <item><see cref="InvalidIdentityPoolConfigurationException"/>: the identity pool has no role configured for
        /// the request, or its role cannot be assumed.</item>
        /// </list>
        /// These exceptions are therefore raised to the caller immediately instead of the cached credentials being served
        /// while refresh attempts back off.
        /// </summary>
        /// <param name="exception">The exception raised while retrieving credentials.</param>
        /// <returns>True if retrying the credential refresh cannot succeed without action from the application.</returns>
        protected override bool IsNonRecoverableError(Exception exception)
        {
            // Fully qualified: this file imports both Amazon.CognitoIdentity.Model and Amazon.SecurityToken.Model,
            // and AWSSDK.SecurityToken also declares a ResourceNotFoundException, so the short name is ambiguous
            // wherever this project is built against the SecurityToken package rather than its project reference.
            if (exception is NotAuthorizedException
                || exception is Amazon.CognitoIdentity.Model.ResourceNotFoundException
                || exception is InvalidIdentityPoolConfigurationException)
                return true;

            return base.IsNonRecoverableError(exception);
        }

        #endregion

        private Amazon.SecurityToken.Model.Credentials GetStsCredentials(AssumeRoleWithWebIdentityRequest assumeRequest)
        {
#if NETFRAMEWORK
            var assumeResult = sts.AssumeRoleWithWebIdentity(assumeRequest);
#else
            var assumeResult = Amazon.Runtime.Internal.Util.AsyncHelpers.RunSync<AssumeRoleWithWebIdentityResponse>(() => sts.AssumeRoleWithWebIdentityAsync(assumeRequest));
#endif
            var credentials = assumeResult.Credentials;
            return credentials;
        }

        private GetCredentialsForIdentityResponse GetCredentialsForIdentity(GetCredentialsForIdentityRequest getCredentialsRequest)
        {
#if NETFRAMEWORK
            var result = cib.GetCredentialsForIdentity(getCredentialsRequest);
#else
            var result = Amazon.Runtime.Internal.Util.AsyncHelpers.RunSync<GetCredentialsForIdentityResponse>(() => cib.GetCredentialsForIdentityAsync(getCredentialsRequest));
#endif
            return result;
        }

        private GetOpenIdTokenResponse GetOpenId(GetOpenIdTokenRequest getTokenRequest)
        {
#if NETFRAMEWORK
            var getTokenResult = cib.GetOpenIdToken(getTokenRequest);
#else
            var getTokenResult = Amazon.Runtime.Internal.Util.AsyncHelpers.RunSync<GetOpenIdTokenResponse>(() => cib.GetOpenIdTokenAsync(getTokenRequest));
#endif
            return getTokenResult;
        }

        /// <summary>
        /// Gets the previously cached the identity id retrieved from Cognito.
        /// <para>
        /// For the Windows Phone and Windows Store version of the SDK the identity id is stored in the
        /// Windows.Storage.ApplicationData.Current.LocalSettings or
        /// Windows.Storage.ApplicationData.Current.RoamingSettings depending on the IdentityIdCacheMode
        /// property. By default IdentityIdCacheMode will be set LocalSettings.
        /// </para>
        /// <para>
        /// For the .NET Framework versions of the SDK the identity id is not cached. To support caching
        /// the CacheIdentityId, GetCachedIdentityId and ClearIdentityCache methods need to be overridden.
        /// </para>
        /// </summary>
        /// <returns>The previously cached identity id</returns>
        public virtual string GetCachedIdentityId()
        {
            // override this method to support caching
            return null;
        }

        /// <summary>
        /// Caches the identity id retrieved from Cognito.
        /// <para>
        /// For the Windows Phone and Windows Store version of the SDK the identity id is stored in the
        /// Windows.Storage.ApplicationData.Current.LocalSettings or
        /// Windows.Storage.ApplicationData.Current.RoamingSettings depending on the IdentityIdCacheMode
        /// property.
        /// </para>
        /// <para>
        /// For the .NET Framework versions of the SDK the identity id is not cached. To support caching
        /// the CacheIdentityId, GetCachedIdentityId and ClearIdentityCache methods need to be overridden.
        /// </para>
        /// </summary>
        /// <param name="identityId">The Cognito identity id to cache</param>
        public virtual void CacheIdentityId(string identityId)
        {
            // override this method to support caching
        }

        /// <summary>
        /// Clears the currently identity id from the cache.
        /// <para>
        /// For the .NET Framework versions of the SDK the identity id is not cached. To support caching
        /// the CacheIdentityId, GetCachedIdentityId and ClearIdentityCache methods need to be overridden.
        /// </para>
        /// </summary>
        public virtual void ClearIdentityCache()
        {
            // override this method to support caching
        }

        /// <summary>
        /// Caches the credentials to player pref's
        /// </summary>
        public virtual void CacheCredentials(CredentialsRefreshState credentialsState)
        {
            //TODO: add support for caching
        }

        /// <summary>
        /// Gets the cached credentials state
        /// </summary>
        public virtual CredentialsRefreshState GetCachedCredentials()
        {
            return null;
            //TODO: add support for caching
        }
    }
}
