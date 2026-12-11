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

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Amazon.CognitoIdentity;
using Amazon.CognitoIdentity.Model;
using Amazon.Runtime;
using Amazon.Util;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// Verifies the review comment on the credential refresh pull request: a background refresh that is already in
    /// its <c>GetCredentialsForIdentity</c> call when the application logs the user out can publish the logged-out
    /// identity's credentials afterwards, because the background refresh rechecks the cache before the source call
    /// and not after it.
    /// <para />
    /// This race is new to the credential refresh work. Before it, Cognito credentials refreshed only once they had
    /// expired, on a caller's thread, so there was no background fetch for <see cref="CognitoAWSCredentials.Clear"/>
    /// to race.
    /// </summary>
    [TestClass]
    public class CognitoClearDuringBackgroundRefreshTests
    {
        private const string TestIdentityPoolId = "us-east-1:00000000-0000-0000-0000-000000000000";
        private const string FirstIdentityId = "us-east-1:11111111-1111-1111-1111-111111111111";
        private const string SecondIdentityId = "us-east-1:22222222-2222-2222-2222-222222222222";
        private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(30);

        [TestMethod]
        [DoNotParallelize]
        public void ClearWhileTheBackgroundFetchIsInFlight_MustNotPublishTheLoggedOutIdentitysCredentials()
        {
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            using (new AWSConfigsDateFaker(() => now))
            using (var cognito = new GatedCognito(() => now))
            {
                var creds = new PoolCredentials(cognito.Object);

                var first = creds.GetCredentials();
                Assert.AreEqual("ASIA_" + FirstIdentityId, first.AccessKey);
                Assert.AreEqual(FirstIdentityId, creds.CachedIdentityIdForTest);

                // Inside the 15-minute background refresh window of the 60-minute credentials: this call serves the
                // cached credentials and dispatches the background refresh.
                now = now.AddMinutes(50);
                cognito.HoldNextCredentialsCall();
                Assert.AreEqual(first.AccessKey, creds.GetCredentials().AccessKey);

                Assert.IsTrue(SpinWait.SpinUntil(() => cognito.CredentialsCallsEntered >= 2, WaitTimeout),
                    "the background refresh did not reach GetCredentialsForIdentity");

                // The application logs the user out while that call is in flight.
                creds.Clear();

                cognito.ReleaseHeldCredentialsCall();
                Assert.IsTrue(SpinWait.SpinUntil(() => cognito.CredentialsCallsCompleted >= 2, WaitTimeout),
                    "the background refresh did not finish");
                // The publish happens after the call returns; give it a moment to land.
                SpinWait.SpinUntil(() => creds.GetCachedStateForTest() != null, TimeSpan.FromSeconds(1));


                var afterLogout = creds.GetCredentials();
                Assert.AreNotEqual("ASIA_" + FirstIdentityId, afterLogout.AccessKey,
                    "a background refresh that was in flight when Clear() ran must not publish the logged-out " +
                    "identity's credentials");
                Assert.AreNotEqual(FirstIdentityId, creds.CachedIdentityIdForTest,
                    "a background refresh that was in flight when Clear() ran must not restore the logged-out identity");
            }
        }

        /// <summary>
        /// Enhanced-flow credentials for an identity pool: no role ARNs, so resolution is
        /// <c>GetId</c> followed by <c>GetCredentialsForIdentity</c>. The identity is not persisted between calls, so
        /// <see cref="CognitoAWSCredentials.Clear"/> really does force a new <c>GetId</c>.
        /// </summary>
        private sealed class PoolCredentials : CognitoAWSCredentials
        {
            private string _cachedIdentityId;

            public PoolCredentials(IAmazonCognitoIdentity cognito)
                : base(null, TestIdentityPoolId, null, null, cognito, null) { }

            public override string GetCachedIdentityId() => _cachedIdentityId;

            public override void CacheIdentityId(string identityId) => _cachedIdentityId = identityId;

            public override void ClearIdentityCache() => _cachedIdentityId = null;

            public CredentialsRefreshState GetCachedStateForTest() => currentState;

            public string CachedIdentityIdForTest => _cachedIdentityId;
        }

        /// <summary>
        /// Cognito that hands out a new identity on each <c>GetId</c> and credentials named after the identity it was
        /// asked for, expiring 60 minutes from the faked clock. One <c>GetCredentialsForIdentity</c> call can be held
        /// open, which is how the test puts the background refresh inside its source call.
        /// </summary>
        private sealed class GatedCognito : IDisposable
        {
            private readonly Mock<IAmazonCognitoIdentity> _mock = new Mock<IAmazonCognitoIdentity>();
            private readonly ManualResetEventSlim _gate = new ManualResetEventSlim(initialState: true);
            private readonly Func<DateTime> _now;
            private readonly List<string> _identities = new List<string> { FirstIdentityId, SecondIdentityId };
            private int _getIdCalls;
            private int _credentialsEntered;
            private int _credentialsCompleted;
            private int _holdNext;

            public GatedCognito(Func<DateTime> now)
            {
                _now = now;

                _mock.Setup(x => x.GetIdAsync(It.IsAny<GetIdRequest>(), It.IsAny<CancellationToken>()))
                     .Returns(() => Task.FromResult(new GetIdResponse { IdentityId = NextIdentity() }));
#if NETFRAMEWORK
                _mock.Setup(x => x.GetId(It.IsAny<GetIdRequest>()))
                     .Returns(() => new GetIdResponse { IdentityId = NextIdentity() });
                _mock.Setup(x => x.GetCredentialsForIdentity(It.IsAny<GetCredentialsForIdentityRequest>()))
                     .Returns((GetCredentialsForIdentityRequest request) => Respond(request));
#endif
                _mock.Setup(x => x.GetCredentialsForIdentityAsync(It.IsAny<GetCredentialsForIdentityRequest>(), It.IsAny<CancellationToken>()))
                     .Returns((GetCredentialsForIdentityRequest request, CancellationToken token) => Task.FromResult(Respond(request)));
            }

            public IAmazonCognitoIdentity Object => _mock.Object;
            public int CredentialsCallsEntered => Volatile.Read(ref _credentialsEntered);
            public int GetIdCalls => Volatile.Read(ref _getIdCalls);
            public int CredentialsCallsCompleted => Volatile.Read(ref _credentialsCompleted);

            public void HoldNextCredentialsCall()
            {
                Volatile.Write(ref _holdNext, 1);
                _gate.Reset();
            }

            public void ReleaseHeldCredentialsCall() => _gate.Set();

            private string NextIdentity()
            {
                var call = Interlocked.Increment(ref _getIdCalls);
                return _identities[Math.Min(call, _identities.Count) - 1];
            }

            private GetCredentialsForIdentityResponse Respond(GetCredentialsForIdentityRequest request)
            {
                Interlocked.Increment(ref _credentialsEntered);
                if (Interlocked.Exchange(ref _holdNext, 0) == 1)
                {
                    Assert.IsTrue(_gate.Wait(WaitTimeout), "the test gate was never released");
                }

                var response = new GetCredentialsForIdentityResponse
                {
                    IdentityId = request.IdentityId,
                    Credentials = new Amazon.CognitoIdentity.Model.Credentials
                    {
                        AccessKeyId = "ASIA_" + request.IdentityId,
                        SecretKey = "secret",
                        SessionToken = "token",
                        Expiration = _now().AddMinutes(60)
                    }
                };
                Interlocked.Increment(ref _credentialsCompleted);
                return response;
            }

            public void Dispose()
            {
                _gate.Set();
                _gate.Dispose();
            }
        }
    }
}
