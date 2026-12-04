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
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Amazon.CognitoIdentity;
using Amazon.CognitoIdentity.Model;
using Amazon.Runtime;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The credential refresh specification requires that a non-recoverable error be cached: "the SDK <b>MUST</b>
    /// cache the non-recoverable error for a short, jittered period and re-raise the cached error to subsequent
    /// callers without repeating the fetch or refresh attempt during that period."
    /// <para />
    /// Cognito resolves an identity ID before it asks for credentials, and a new identity ID runs
    /// <c>UpdateIdentity</c>, which calls <c>ClearCredentials()</c> from inside the fetch. The caching layer records
    /// the clear count when an attempt starts and discards a failure from an attempt that saw a clear, so Cognito's
    /// own in-fetch clear threw away the first error and the next caller contacted Cognito again.
    /// </summary>
    [TestClass]
    public class CognitoNonRecoverableErrorCacheTests
    {
        private const string TestIdentityPoolId = "us-east-1:00000000-0000-0000-0000-000000000000";
        private const string TestIdentityId = "us-east-1:11111111-1111-1111-1111-111111111111";

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task FirstNonRecoverableError_IsCached_SoTheNextCallDoesNotContactCognito(bool useAsync)
        {
            var cognito = new Mock<IAmazonCognitoIdentity>();
            var credentialsCalls = 0;

            cognito.Setup(x => x.GetIdAsync(It.IsAny<GetIdRequest>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new GetIdResponse { IdentityId = TestIdentityId });
            cognito.Setup(x => x.GetCredentialsForIdentityAsync(It.IsAny<GetCredentialsForIdentityRequest>(), It.IsAny<CancellationToken>()))
                   .Returns(() =>
                   {
                       Interlocked.Increment(ref credentialsCalls);
                       return Task.FromException<GetCredentialsForIdentityResponse>(RejectedIdentity());
                   });
#if NETFRAMEWORK
            cognito.Setup(x => x.GetId(It.IsAny<GetIdRequest>()))
                   .Returns(new GetIdResponse { IdentityId = TestIdentityId });
            cognito.Setup(x => x.GetCredentialsForIdentity(It.IsAny<GetCredentialsForIdentityRequest>()))
                   .Returns(() =>
                   {
                       Interlocked.Increment(ref credentialsCalls);
                       throw RejectedIdentity();
                   });
#endif

            var creds = new PoolCredentials(cognito.Object);

            // The first call resolves the identity, which clears the credentials from inside the fetch, and then
            // fails. That error must be cached even though the clear happened during the attempt.
            await AssertRejected(creds, useAsync);
            Assert.AreEqual(1, Volatile.Read(ref credentialsCalls));

            await AssertRejected(creds, useAsync);
            Assert.AreEqual(1, Volatile.Read(ref credentialsCalls),
                "the call right after a non-recoverable error must be served from the error cache, not from Cognito");

            await AssertRejected(creds, useAsync);
            Assert.AreEqual(1, Volatile.Read(ref credentialsCalls),
                "the error stays cached for its full duration");
        }

        private static NotAuthorizedException RejectedIdentity() =>
            new NotAuthorizedException("Access to Identity is forbidden.", null,
                ErrorType.Sender, "NotAuthorizedException", "req-id", HttpStatusCode.BadRequest);

        private static async Task AssertRejected(PoolCredentials creds, bool useAsync)
        {
            if (useAsync)
                await Assert.ThrowsExactlyAsync<NotAuthorizedException>(() => creds.GetCredentialsAsync());
            else
                Assert.ThrowsExactly<NotAuthorizedException>(() => creds.GetCredentials());
        }

        /// <summary>
        /// Enhanced-flow credentials with no persisted identity, so the first fetch resolves a new identity ID and
        /// Cognito's own <c>UpdateIdentity</c> clears the credentials while that fetch is running.
        /// </summary>
        private sealed class PoolCredentials : CognitoAWSCredentials
        {
            private string _cachedIdentityId;

            public PoolCredentials(IAmazonCognitoIdentity cognito)
                : base(null, TestIdentityPoolId, null, null, cognito, null) { }

            public override string GetCachedIdentityId() => _cachedIdentityId;
            public override void CacheIdentityId(string identityId) => _cachedIdentityId = identityId;
            public override void ClearIdentityCache() => _cachedIdentityId = null;
        }
    }
}
