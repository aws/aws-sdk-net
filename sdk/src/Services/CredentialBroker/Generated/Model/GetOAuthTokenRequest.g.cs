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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.CredentialBroker.Model
{
    /// <summary>
    /// Container for the parameters to the GetOAuthToken operation. Retrieves an OAuth access
    /// token from a credential provider. The broker authenticates to the provider's authorization
    /// server with the client credentials configured on the provider, obtains a token, and
    /// returns it — so your workload never handles the provider's client secret. <para> The
    /// broker caches the access token it obtains until that token expires, or for up to one
    /// hour when the token's own lifetime is longer than an hour. A call made while a cached
    /// token is still valid returns that token instead of requesting a new one; set <c>forceAuthentication</c>
    /// to bypass the cache and force a fresh request to the authorization server. </para>
    /// <para> The grant type you name must be one the provider allows. CLIENT_CREDENTIALS
    /// returns a token representing the workload itself; TOKEN_EXCHANGE returns a token that
    /// preserves the identity of the caller the workload is acting for; AUTHORIZATION_CODE
    /// returns a token representing an end user who granted consent, and requires a consent
    /// session that user has already completed, named in <c>sessionUri</c>; JWT_AUTHORIZATION_GRANT
    /// presents a signed JWT as the grant, so no client secret is sent on the token request.
    /// Of the supported vendors, only Microsoft Entra ID accepts this grant today: Entra
    /// implements on-behalf-of delegation with the RFC 7523 JWT bearer grant (<c>urn:ietf:params:oauth:grant-type:jwt-bearer</c>),
    /// where other authorization servers use RFC 8693 token exchange. </para>
    /// </summary>
    public partial class GetOAuthTokenRequest : AmazonCredentialBrokerRequest
    {
        /// <summary>
        /// Gets and sets the property Audiences. 
        /// <para>
        /// Audience values (RFC 8693) naming the intended recipients of this token. Omit unless
        /// the authorization server requires them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> Audiences { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Audiences property is set.
        /// </summary>
        internal bool IsSetAudiences() => this.Audiences != null && (this.Audiences.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CredentialProviderArn. 
        /// <para>
        /// Amazon Resource Name of the credential provider to obtain the token from. The provider
        /// must be an OAuth provider and must be READY.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CredentialProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderArn property is set.
        /// </summary>
        internal bool IsSetCredentialProviderArn() => this.CredentialProviderArn != null;

        /// <summary>
        /// Gets and sets the property CustomParameters. 
        /// <para>
        /// Extra parameters to include in the request to the authorization server, for vendor
        /// extensions. Added to the standard OAuth parameters; they never override them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public Dictionary<string, string> CustomParameters { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the CustomParameters property is set.
        /// </summary>
        internal bool IsSetCustomParameters() => this.CustomParameters != null && (this.CustomParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ForceAuthentication. 
        /// <para>
        /// Request a new token from the authorization server even when the broker already holds
        /// a valid one for this provider. Defaults to false, which returns the held token when
        /// one is available.
        /// </para>
        /// </summary>
        public bool? ForceAuthentication { get; set; }

        /// <summary>
        /// Checks to see if the ForceAuthentication property is set.
        /// </summary>
        internal bool IsSetForceAuthentication() => this.ForceAuthentication.HasValue;

        /// <summary>
        /// Gets and sets the property GrantType. 
        /// <para>
        /// How the token is obtained. Must be one of the grant types the provider allows; a grant
        /// the provider does not allow is rejected.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GrantType GrantType { get; set; }

        /// <summary>
        /// Checks to see if the GrantType property is set.
        /// </summary>
        internal bool IsSetGrantType() => this.GrantType != null;

        /// <summary>
        /// Gets and sets the property Resources. 
        /// <para>
        /// Resource indicators (RFC 8707) naming the APIs this token is for. Omit unless the
        /// authorization server requires them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> Resources { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Resources property is set.
        /// </summary>
        internal bool IsSetResources() => this.Resources != null && (this.Resources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Scopes. 
        /// <para>
        /// The OAuth scopes to request from the authorization server.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 20)]
        public List<string> Scopes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Scopes property is set.
        /// </summary>
        internal bool IsSetScopes() => this.Scopes != null && (this.Scopes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SessionUri. 
        /// <para>
        /// Return the token obtained for a consent session that a user has already completed.
        /// Supply the handle returned when the session was started.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string SessionUri { get; set; }

        /// <summary>
        /// Checks to see if the SessionUri property is set.
        /// </summary>
        internal bool IsSetSessionUri() => this.SessionUri != null;
    }
}
