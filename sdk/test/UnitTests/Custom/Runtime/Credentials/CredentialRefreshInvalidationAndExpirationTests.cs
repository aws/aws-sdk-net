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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.Credentials.Internal;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Logging;
using Amazon.Runtime.SharedInterfaces;
using Amazon.Util;
using Amazon.Util.Internal;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// Covers how the credential refresh lifecycle handles rejected credentials, SSO token refresh failures and
    /// responses without an expiration:
    /// <list type="bullet">
    /// <item>a refresh that returns the access key ID a service rejected is a recoverable refresh failure, not a
    /// success, for every provider rather than only token-backed ones and the credential daemon;</item>
    /// <item><c>Invalidate()</c> records the rejected access key ID instead of dropping the rejection when the
    /// refresh lock is already held, and the refresh that holds the lock honors it;</item>
    /// <item>a refresh that fails after such a rejection expires the cached credentials first, so the backoff is
    /// drawn from no remaining lifetime;</item>
    /// <item><c>Invalidate()</c> shortens a backoff drawn while the credentials still had lifetime left;</item>
    /// <item>a failure to refresh an expired SSO token is non-recoverable only while no valid role credentials are
    /// cached;</item>
    /// <item>a credentials response without an expiration raises an error naming the field rather than being
    /// cached, which is what reached an unguarded date subtraction on the minimum-lifetime overloads.</item>
    /// </list>
    /// </summary>
    [TestClass]
    public class CredentialRefreshInvalidationAndExpirationTests
    {
        private static readonly DateTime T0 = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
        private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(60);
        private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

        private static Task<ImmutableCredentials> Get(RefreshingAWSCredentials creds, bool useAsync)
            => useAsync ? creds.GetCredentialsAsync() : Task.FromResult(creds.GetCredentials());

        // --------------------------------------------- a refresh that returns the rejected access key ID

        /// <summary>
        /// A source that keeps serving the same credentials until it rotates them -- IMDS, a container endpoint, the
        /// credential daemon -- answers the refresh that <c>Invalidate()</c> triggered with the key the service just
        /// rejected. That is a recoverable refresh failure: the backoff is applied and the cached credentials are
        /// still returned. Accepting it as a success would clear the backoff, so every rejected request would drive
        /// another call to the source.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RefreshReturningTheRejectedKey_IsARecoverableFailure_NotASuccess(bool useAsync)
        {
            using (var log = new LogCapture())
            {
                var clock = new TestClock(T0);
                var creds = new StickyKeyCredentials(clock);
                var initial = await Get(creds, useAsync);
                Assert.AreEqual(1, creds.SourceCalls);

                creds.Invalidate(initial);

                // The mandatory refresh runs and the source answers with the rejected key again.
                var served = await Get(creds, useAsync);
                Assert.AreEqual(initial.AccessKey, served.AccessKey,
                    "the cached credentials are still served after a failed refresh (static stability)");
                Assert.AreEqual(2, creds.SourceCalls, "the refresh contacted the source exactly once");
                Assert.IsTrue(log.Entries.Any(e => e.Message.Contains("returned the credentials that the service rejected")),
                    "the failed refresh is reported as returning the rejected credentials");

                // The backoff is armed, so a call one second later does not contact the source again. Had the
                // refresh been accepted as a success it would have cleared the backoff and published credentials
                // valid for another hour.
                clock.Now = T0 + TimeSpan.FromSeconds(1);
                await Get(creds, useAsync);
                Assert.AreEqual(2, creds.SourceCalls, "the refresh backoff suppresses a second source call");

                // Past the backoff the SDK tries again, which is only reachable if the earlier refresh was recorded
                // as a failure: a success would have left credentials valid until T0 + 60 minutes.
                clock.Now = T0 + TimeSpan.FromSeconds(91);
                await Get(creds, useAsync);
                Assert.AreEqual(3, creds.SourceCalls,
                    "once the backoff elapses the SDK refreshes again, because the earlier refresh failed");
            }
        }

        /// <summary>
        /// Control: once the source rotates the credentials, the refresh succeeds normally and the recorded
        /// rejection is retired. Without this, a recorded key would keep failing refreshes forever.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RefreshReturningANewKey_AfterAnInvalidate_Succeeds_AndRetiresTheRejection(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new StickyKeyCredentials(clock);
            var initial = await Get(creds, useAsync);

            creds.Invalidate(initial);
            creds.RotateKeyOnNextCall = true;

            var refreshed = await Get(creds, useAsync);
            Assert.AreNotEqual(initial.AccessKey, refreshed.AccessKey, "the source rotated the credentials");
            Assert.AreEqual(2, creds.SourceCalls);

            // The successful refresh cleared the recorded key and the backoff, so these credentials are simply
            // valid: a call inside their lifetime is served from the cache with no further source call.
            clock.Now = T0 + TimeSpan.FromMinutes(1);
            Assert.AreEqual(refreshed.AccessKey, (await Get(creds, useAsync)).AccessKey);
            Assert.AreEqual(2, creds.SourceCalls, "a successful refresh leaves no backoff and no recorded rejection");
        }

        private static Task<ImmutableCredentials> GetWithMinimumLifetime(RefreshingAWSCredentials creds, TimeSpan minimumLifetime, bool useAsync)
            => useAsync ? creds.GetCredentialsAsync(minimumLifetime) : Task.Run(() => creds.GetCredentials(minimumLifetime));

        /// <summary>
        /// GetCredentials(TimeSpan), which the RDS and DSQL auth token generators use, refreshes the same cached
        /// credentials. After an Invalidate(), a response that carries the rejected key is a failed refresh there
        /// too: the cached credentials stay expired and the refresh backoff is applied, so the rejection is not undone.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task MinimumLifetimeRefreshReturningTheRejectedKey_IsAFailedRefresh(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new StickyKeyCredentials(clock);
            var initial = await Get(creds, useAsync);
            creds.Invalidate(initial);

            var e = await Assert.ThrowsExactlyAsync<AmazonClientException>(
                () => GetWithMinimumLifetime(creds, TimeSpan.FromMinutes(15), useAsync));
            StringAssert.Contains(e.Message, "returned the credentials that the service rejected");
            Assert.AreEqual(2, creds.SourceCalls);
            Assert.IsTrue(creds.Expiration.Value.ToUniversalTime() <= T0, "the rejected credentials stay expired");

            // The backoff is armed, so the next call is served from the cache without contacting the source.
            clock.Now = T0 + TimeSpan.FromSeconds(1);
            Assert.AreEqual(initial.AccessKey, (await Get(creds, useAsync)).AccessKey);
            Assert.AreEqual(2, creds.SourceCalls, "the refresh backoff suppresses another source call");
        }

        /// <summary>
        /// A GetCredentials(TimeSpan) refresh holds the lock when a service rejects the cached credentials, so
        /// Invalidate() can only record the key. When that refresh then fails, the cached credentials are expired,
        /// as on every other refresh path, so the next call refreshes instead of signing with the rejected key.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task MinimumLifetimeRefreshFailing_ExpiresCredentialsRejectedWhileItHeldTheLock(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new StickyKeyCredentials(clock);
            var initial = await Get(creds, useAsync);

            creds.CloseGate();
            creds.FailNextRefresh = true;
            // A minimum lifetime longer than the cached 60 minutes forces the refresh.
            var refresh = Task.Run(() => GetWithMinimumLifetime(creds, TimeSpan.FromMinutes(61), useAsync));
            Assert.IsTrue(SpinWait.SpinUntil(() => creds.SourceCalls == 2, WaitTimeout), "the refresh did not start");

            creds.Invalidate(initial); // the lock is held, so the key is only recorded
            creds.OpenGate();
            await Assert.ThrowsExactlyAsync<AmazonClientException>(() => refresh);

            Assert.IsTrue(creds.Expiration.Value.ToUniversalTime() <= T0, "the credentials rejected during the refresh are expired");

            // The next call refreshes. The source still returns the rejected key, which is a failed refresh, so the
            // cached credentials are served.
            Assert.AreEqual(initial.AccessKey, (await Get(creds, useAsync)).AccessKey);
            Assert.AreEqual(3, creds.SourceCalls, "the next call refreshed instead of using the rejected credentials");
        }

        // --------------------------------------------- Invalidate() while the refresh lock is held

        /// <summary>
        /// <c>Invalidate()</c> does not wait for the refresh lock. The lock holder does not necessarily produce newer
        /// credentials: a proactive refresh can hold the lock across its whole source call and then return the same
        /// ones. So the rejected key is recorded, and the refresh holding the lock checks it before publishing its
        /// result.
        /// </summary>
        [TestMethod]
        public void InvalidateWhileTheRefreshHoldsTheLock_RecordsTheKey_AndThatRefreshFails()
        {
            var clock = new TestClock(T0);
            var creds = new StickyKeyCredentials(clock);
            var initial = creds.GetCredentials();

            // Hold the lock inside the source call of a refresh, as a slow proactive refresh does.
            clock.Now = T0 + Lifetime; // expired: the next call takes the lock and refreshes
            creds.CloseGate();
            var refreshTask = Task.Run(() => creds.GetCredentials());
            Assert.IsTrue(SpinWait.SpinUntil(() => creds.SourceCalls == 2, WaitTimeout),
                "the refresh did not reach the credential source");

            // The service rejects the cached credentials while that refresh is in its source call.
            creds.Invalidate(initial);

            creds.OpenGate();
            var served = refreshTask.GetAwaiter().GetResult();

            Assert.AreEqual(initial.AccessKey, served.AccessKey,
                "the refresh returned the rejected key, so the cached credentials are kept");

            // The refresh was recorded as a failure, so the backoff suppresses the next call's source call.
            clock.Now = T0 + Lifetime + TimeSpan.FromSeconds(1);
            creds.GetCredentials();
            Assert.AreEqual(2, creds.SourceCalls, "the refresh backoff suppresses a second source call");

            // Past the backoff the SDK refreshes again. Had the rejection been dropped, that refresh would have been
            // accepted as a success and published credentials valid for another hour, so nothing would happen here.
            clock.Now = T0 + Lifetime + TimeSpan.FromSeconds(91);
            creds.GetCredentials();
            Assert.AreEqual(3, creds.SourceCalls,
                "a rejection that arrived while the refresh held the lock must still make that refresh a failure");
        }

        /// <summary>
        /// When the refresh that held the lock fails for an unrelated reason, the rejection recorded while it held
        /// the lock could not move <c>Expiration</c>. It is applied before the backoff is drawn, so the
        /// backoff is the 60 to 90 seconds for credentials with no remaining lifetime rather than the up-to-10
        /// minutes drawn from the lifetime they had before the service rejected them.
        /// </summary>
        [TestMethod]
        public void InvalidateWhileTheRefreshHoldsTheLock_FailedRefresh_ExpiresTheCachedCredentialsFirst()
        {
            var clock = new TestClock(T0);
            var creds = new StickyKeyCredentials(clock);
            var initial = creds.GetCredentials();

            // An advisory refresh of credentials that still have 45 minutes left: a backoff drawn from that
            // lifetime is the full 600 seconds.
            clock.Now = T0 + TimeSpan.FromMinutes(15);
            creds.CloseGate();
            creds.FailNextRefresh = true;
            var refreshTask = Task.Run(() => creds.ForceRefreshForTest());
            Assert.IsTrue(SpinWait.SpinUntil(() => creds.SourceCalls == 2, WaitTimeout),
                "the refresh did not reach the credential source");

            creds.Invalidate(initial);

            creds.OpenGate();
            refreshTask.GetAwaiter().GetResult();

            // Inside the 60-second floor: no refresh is attempted, so the backoff was not bypassed.
            clock.Now = T0 + TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(59);
            creds.GetCredentials();
            Assert.AreEqual(2, creds.SourceCalls, "the refresh backoff still applies");

            // Past the 90-second ceiling for expired credentials. Without the fix the backoff would have been drawn
            // from the 45 minutes of lifetime the credentials had, giving 600 seconds, and nothing would happen here.
            clock.Now = T0 + TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(91);
            creds.GetCredentials();
            Assert.AreEqual(3, creds.SourceCalls,
                "a rejection recorded under the lock must expire the credentials, capping the backoff at 90 seconds");
        }

        /// <summary>
        /// A rejection recorded after the refresh checked its response for a rejected key, and before it published
        /// the response, must not be lost: the credentials are published expired, as <c>Invalidate()</c> does when it
        /// gets the lock, so the next call refreshes and a response with the same key is a failed refresh.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task InvalidateAfterTheRefreshCheckedForARejectedKey_PublishesTheCredentialsExpired(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock) { FixedAccessKey = "AKIA_UNROTATED" };
            var initial = creds.GetCredentials();

            clock.Now = T0 + Lifetime - TimeSpan.FromSeconds(30); // inside the expiration buffer: a mandatory refresh
            creds.WhileValidatingResponse = () =>
            {
                creds.WhileValidatingResponse = null;
                creds.Invalidate(initial);
            };
            await Get(creds, useAsync);
            Assert.AreEqual(2, creds.SourceCalls);
            Assert.IsTrue(creds.Expiration <= clock.Now, "the rejected credentials must not be cached as valid");

            await Get(creds, useAsync);
            await Get(creds, useAsync);
            Assert.AreEqual(3, creds.SourceCalls,
                "the next call refreshes, and the same key again is a failed refresh whose backoff holds off the third call");
        }

        // --------------------------------------------- Invalidate() shortens an over-long backoff

        /// <summary>
        /// A backoff is drawn from the remaining lifetime at the moment it is armed, so one armed while the
        /// credentials had an hour left can run for 10 minutes. <c>Invalidate()</c> expires the credentials, and
        /// leaving that backoff running would keep the SDK signing with rejected credentials for all of it, so it is
        /// shortened to the 60 to 90 seconds expired credentials get, without being cleared.
        /// </summary>
        [TestMethod]
        public void Invalidate_ShortensABackoffDrawnWhileTheCredentialsHadLifetimeLeft()
        {
            var clock = new TestClock(T0);
            var creds = new StickyKeyCredentials(clock);
            var initial = creds.GetCredentials();

            // Arm the backoff with a failed advisory refresh while 45 minutes of lifetime remain: 600 seconds.
            clock.Now = T0 + TimeSpan.FromMinutes(15);
            creds.FailNextRefresh = true;
            creds.ForceRefreshForTest();
            Assert.AreEqual(2, creds.SourceCalls);

            creds.Invalidate(initial);

            // Still a backoff: Invalidate() must not clear or bypass it.
            creds.GetCredentials();
            Assert.AreEqual(2, creds.SourceCalls, "Invalidate() must not clear the refresh backoff");

            clock.Now = T0 + TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(59);
            creds.GetCredentials();
            Assert.AreEqual(2, creds.SourceCalls, "the shortened backoff still honors the 60-second floor");

            // With the original 600-second backoff nothing would happen until T0 + 25 minutes.
            clock.Now = T0 + TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(91);
            creds.GetCredentials();
            Assert.AreEqual(3, creds.SourceCalls,
                "Invalidate() must shorten a backoff longer than 90 seconds once it expires the credentials");
        }

        // --------------------------------------------- expired SSO token whose refresh failed

        /// <summary>
        /// The real <see cref="SSOTokenManager"/> must mark the failure to refresh an expired SSO token as
        /// non-recoverable only in the absence of valid cached credentials. The exception type and message are
        /// unchanged, so callers that are not on the refresh lifecycle, such as the SSO bearer-token providers,
        /// behave exactly as before.
        /// </summary>
        [TestMethod]
        public async Task SsoTokenManager_ExpiredTokenWhoseRefreshFails_CarriesTheConditionalClassification()
        {
            var manager = ExpiredRefreshableSsoTokenManager(new AmazonServiceException("SSO OIDC is unavailable."));

            var raised = await Assert.ThrowsExactlyAsync<AmazonNonRecoverableCredentialsException>(
                () => manager.GetTokenAsync(SsoOptions()));

            Assert.AreEqual("SSO Token has expired and failed to refresh. Please reauthenticate.", raised.Message);
            Assert.IsTrue(CredentialRefreshPolicy.IsNonRecoverableWithoutValidCachedCredentials(raised),
                "an expired SSO token whose refresh failed is non-recoverable only while no valid credentials are cached");
            Assert.IsTrue(CredentialRefreshPolicy.IsNonRecoverableError(raised),
                "the unconditional classification is unchanged for every caller that does not hold cached credentials");
        }

        /// <summary>
        /// The SSO token and the role credentials it minted expire on different clocks. While those role credentials
        /// are still valid they still authorize requests, so a transient failure to refresh the expired token --
        /// a throttle or a 5xx from SSO OIDC -- is recoverable: the SDK keeps serving the cached credentials and
        /// applies the refresh backoff, rather than raising "Please reauthenticate" over credentials good for
        /// another 45 minutes.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task ExpiredSsoTokenRefreshFailure_WhileCachedCredentialsAreValid_IsRecoverable(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new SsoTokenFailureCredentials(clock, await RealExpiredSsoTokenRefreshFailure());
            var initial = await Get(creds, useAsync);

            // The mandatory refresh window: the caller waits for the refresh, so the classification decides what it
            // gets. The role credentials have not reached the expiration SSO reported, so they still authorize
            // requests.
            clock.Now = T0 + TimeSpan.FromMinutes(59) + TimeSpan.FromSeconds(30);
            creds.FailWithTheSsoTokenError = true;

            var served = await Get(creds, useAsync);
            Assert.AreEqual(initial.AccessKey, served.AccessKey,
                "role credentials that are still valid keep being used when the SSO token cannot be refreshed");
            Assert.AreEqual(2, creds.SourceCalls);

            clock.Now = clock.Now + TimeSpan.FromSeconds(1);
            Assert.AreEqual(initial.AccessKey, (await Get(creds, useAsync)).AccessKey,
                "the failure is recoverable, so it arms the refresh backoff rather than being raised");
            Assert.AreEqual(2, creds.SourceCalls,
                "a recoverable failure arms the refresh backoff; a non-recoverable one would not have");
        }

        /// <summary>
        /// Control: once the role credentials have expired they no longer authorize anything, so the same failure is
        /// non-recoverable and is raised to the caller, who needs to reauthenticate.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task ExpiredSsoTokenRefreshFailure_WhenCachedCredentialsHaveExpired_IsNonRecoverable(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new SsoTokenFailureCredentials(clock, await RealExpiredSsoTokenRefreshFailure());
            await Get(creds, useAsync);

            clock.Now = T0 + Lifetime + TimeSpan.FromMinutes(1); // past the reported expiration
            creds.FailWithTheSsoTokenError = true;

            var raised = await Assert.ThrowsExactlyAsync<AmazonNonRecoverableCredentialsException>(
                () => Get(creds, useAsync));
            Assert.AreEqual("SSO Token has expired and failed to refresh. Please reauthenticate.", raised.Message);
            Assert.AreEqual(2, creds.SourceCalls);
        }

        // --------------------------------------------- a response with no expiration

        /// <summary>
        /// Some in-scope sources do not guarantee an expiration: a container endpoint can be any local process, and
        /// the SSO and Cognito service models mark the field optional. Caching such a response would leave a state
        /// no refresh decision can be made from, so the SDK raises an error that names the missing field instead.
        /// </summary>
        [TestMethod]
        [DataRow(false, ExpirationShape.Omitted)]
        [DataRow(true, ExpirationShape.Omitted)]
        [DataRow(false, ExpirationShape.UnixEpoch)]
        [DataRow(true, ExpirationShape.UnixEpoch)]
        public async Task InitialFetch_ResponseWithoutAnExpiration_RaisesAnErrorNamingTheField(
            bool useAsync, ExpirationShape shape)
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock) { Shape = shape };

            var raised = await Assert.ThrowsExactlyAsync<AmazonClientException>(() => Get(creds, useAsync));
            StringAssert.Contains(raised.Message, "did not return an expiration");
            StringAssert.Contains(raised.Message, "Expiration");

            // Nothing was cached, so the next call contacts the source again rather than serving a state no refresh
            // decision can be made from -- which is what reached an unguarded date subtraction before.
            await Assert.ThrowsExactlyAsync<AmazonClientException>(() => Get(creds, useAsync));
            Assert.AreEqual(2, creds.SourceCalls, "a response with no expiration must not be cached");
        }

        /// <summary>
        /// A refresh response with no expiration is a failed refresh: the cached credentials are retained and the
        /// backoff is applied, as for any other recoverable failure.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task Refresh_ResponseWithoutAnExpiration_IsAFailedRefresh(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock);
            var initial = await Get(creds, useAsync);

            clock.Now = T0 + Lifetime; // expired: the next call refreshes
            creds.Shape = ExpirationShape.Omitted;

            var served = await Get(creds, useAsync);
            Assert.AreEqual(initial.AccessKey, served.AccessKey,
                "the cached credentials are retained when the refresh response has no expiration");
            Assert.AreEqual(2, creds.SourceCalls);
        }

        /// <summary>
        /// The minimum-lifetime overloads -- the API behind the RDS and DSQL auth-token generators and presigning --
        /// subtract the requested lifetime from the cached expiration. A cached state whose expiration is the
        /// <see cref="DateTime"/> default made that subtraction throw <see cref="ArgumentOutOfRangeException"/>, for
        /// good. A subclass can still assign such a state directly, so the subtraction itself has to be safe. Both
        /// kinds are covered because <c>Unspecified</c> is read as local time: west of UTC the conversion to UTC
        /// moves the value far enough above <see cref="DateTime.MinValue"/> for the subtraction to survive, which is
        /// why this was only ever seen on hosts at or east of UTC.
        /// </summary>
        [TestMethod]
        [DataRow(false, DateTimeKind.Utc)]
        [DataRow(true, DateTimeKind.Utc)]
        [DataRow(false, DateTimeKind.Unspecified)]
        [DataRow(true, DateTimeKind.Unspecified)]
        public async Task MinimumLifetimeCall_WithADirectlyAssignedDefaultExpiration_RefreshesInsteadOfThrowing(
            bool useAsync, DateTimeKind kind)
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock);
            creds.AssignStateWithExpirationForTest(DateTime.SpecifyKind(default(DateTime), kind));

            var resolved = useAsync
                ? await creds.GetCredentialsAsync(TimeSpan.FromMinutes(15))
                : creds.GetCredentials(TimeSpan.FromMinutes(15));

            Assert.AreEqual(1, creds.SourceCalls,
                "the unusable cached state is refreshed rather than reaching a date subtraction that throws");
            Assert.IsNotNull(resolved);
        }

        /// <summary>
        /// Each provider keeps its existing behavior for a response without an expiration, for the whole
        /// lifetime of those credentials. The EC2 instance metadata providers returned such credentials and resolved
        /// again on the next call, because the missing expiration reads as expired, so they accept them instead of
        /// raising the missing-field error -- and they keep resolving on every call rather than freezing the first
        /// such response in the cache.
        /// </summary>
        [TestMethod]
        [DataRow(false, ExpirationShape.Omitted)]
        [DataRow(true, ExpirationShape.Omitted)]
        [DataRow(false, ExpirationShape.UnixEpoch)]
        [DataRow(true, ExpirationShape.UnixEpoch)]
        public async Task ResponseWithoutAnExpiration_FromAProviderThatKeepsItsOwnBehavior_IsUsedAndResolvedAgain(
            bool useAsync, ExpirationShape shape)
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock)
            {
                Shape = shape,
                AcceptsResponsesWithoutAnExpiration = true
            };

            var first = await Get(creds, useAsync);
            Assert.AreEqual("AKIA_SHAPE_1", first.AccessKey, "the credentials are used rather than rejected");
            Assert.AreEqual(1, creds.SourceCalls);

            // No clock movement: the state carries no expiration, so it reads as expired and the next call resolves
            // again, which is what this provider did before the refresh lifecycle owned it.
            var second = await Get(creds, useAsync);
            Assert.AreEqual("AKIA_SHAPE_2", second.AccessKey,
                "credentials without an expiration are not served from the cache");
            Assert.AreEqual(2, creds.SourceCalls);
        }

        /// <summary>
        /// The other half of the rule: "a refresh response without an expiration is a failed refresh only when the
        /// cached credentials have one". Once credentials that do have an expiration are cached, a response without
        /// one is a failed refresh even for a provider that accepts such a response on the initial fetch -- the
        /// cached credentials are retained and the refresh backoff applies.
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RefreshWithoutAnExpiration_OverCredentialsThatHaveOne_IsAFailedRefresh(bool useAsync)
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock) { AcceptsResponsesWithoutAnExpiration = true };
            var initial = await Get(creds, useAsync);

            clock.Now = T0 + Lifetime; // expired: the next call refreshes
            creds.Shape = ExpirationShape.Omitted;

            var served = await Get(creds, useAsync);
            Assert.AreEqual(initial.AccessKey, served.AccessKey,
                "the cached credentials are retained when the refresh response has no expiration");
            Assert.AreEqual(2, creds.SourceCalls);

            // The refresh backoff is in effect, so the next call does not contact the source again.
            await Get(creds, useAsync);
            Assert.AreEqual(2, creds.SourceCalls, "a failed refresh applies the refresh backoff");
        }

        /// <summary>
        /// Control: a reported expiration is never moved, including one already in the past. The handling of a
        /// missing expiration must not reinstate extending a reported expiry, which this change set deliberately
        /// stopped doing.
        /// </summary>
        [TestMethod]
        [DataRow(60)]
        [DataRow(1)]
        public async Task ReportedExpiration_FromAProviderThatAcceptsMissingOnes_IsNotMoved(int minutesOfLifetime)
        {
            var clock = new TestClock(T0);
            var lifetime = TimeSpan.FromMinutes(minutesOfLifetime);
            var creds = new ConfigurableExpirationCredentials(clock)
            {
                AcceptsResponsesWithoutAnExpiration = true,
                SourceLifetime = lifetime
            };

            await Get(creds, useAsync: true);

            Assert.AreEqual(T0 + lifetime, creds.RawExpirationForTest,
                "the expiration the source reported is cached as reported");
        }

        /// <summary>
        /// An SDK that keeps credentials without an expiration after a failed refresh and applies the
        /// refresh backoff treats their remaining lifetime as unlimited, so the backoff is drawn from 60 to 600 seconds.
        /// Measuring it as a remaining lifetime of zero, which is what a missing expiration reads as, would give 60 to 90.
        /// </summary>
        [TestMethod]
        public async Task Backoff_ForCredentialsWithoutAnExpiration_IsDrawnFrom60To600Seconds()
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock)
            {
                Shape = ExpirationShape.Omitted,
                AcceptsResponsesWithoutAnExpiration = true
            };
            await Get(creds, useAsync: true); // cached without an expiration

            var draws = Enumerable.Range(0, 200).Select(_ => creds.RefreshBackoffGenerator()).ToList();

            Assert.IsTrue(draws.All(d => d >= TimeSpan.FromSeconds(60) && d <= TimeSpan.FromSeconds(600)),
                "every draw lies in 60-600 s");
            Assert.IsTrue(draws.Any(d => d > TimeSpan.FromSeconds(90)),
                "draws are not capped at the 90 s bound for credentials with no remaining lifetime");
        }

        /// <summary>
        /// Control: credentials that have an expiration and have reached it keep the 60 to 90 second backoff.
        /// </summary>
        [TestMethod]
        public async Task Backoff_ForExpiredCredentialsWithAnExpiration_StaysAt60To90Seconds()
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock) { AcceptsResponsesWithoutAnExpiration = true };
            await Get(creds, useAsync: true);
            clock.Now = T0 + Lifetime; // expired

            var draws = Enumerable.Range(0, 200).Select(_ => creds.RefreshBackoffGenerator()).ToList();

            Assert.IsTrue(draws.All(d => d >= TimeSpan.FromSeconds(60) && d <= TimeSpan.FromSeconds(90)));
        }

        // --------------------------------------------- invalidating credentials without an expiration

        // Caches credentials obtained without an expiration, as the EC2 instance metadata providers accept them, and
        // returns the key the last request was signed with.
        private static async Task<(ConfigurableExpirationCredentials creds, TestClock clock, ImmutableCredentials signed)>
            UndatedCredentials()
        {
            var clock = new TestClock(T0);
            var creds = new ConfigurableExpirationCredentials(clock)
            {
                Shape = ExpirationShape.Omitted,
                AcceptsResponsesWithoutAnExpiration = true
            };
            await Get(creds, useAsync: true);
            var signed = await Get(creds, useAsync: true);
            return (creds, clock, signed);
        }

        /// <summary>
        /// Invalidation applies to credentials obtained without an expiration, and a refresh response
        /// without an expiration and with a new access key ID replaces them. Whether a missing expiration fails the
        /// refresh is decided from what the source returned, not from the expiration invalidation set. Deciding it
        /// from that expiration would make every later response without one a failed refresh, so the SDK would keep
        /// signing with the rejected credentials for as long as the process ran.
        /// </summary>
        [TestMethod]
        public async Task UndatedCredentials_Invalidated_ReplacedByANewKeyWithoutAnExpiration()
        {
            var (creds, clock, signed) = await UndatedCredentials();

            creds.Invalidate(signed);
            var served = await Get(creds, useAsync: true);

            Assert.AreNotEqual(signed.AccessKey, served.AccessKey, "the rejected credentials are replaced");

            // Back on the existing behavior for credentials without an expiration: resolved again on the next call.
            var callsBefore = creds.SourceCalls;
            await Get(creds, useAsync: true);
            Assert.AreEqual(callsBefore + 1, creds.SourceCalls);
        }

        /// <summary>
        /// Once invalidated, credentials obtained without an expiration follow the refresh failure handling until
        /// replaced: a response that returns the rejected key again is a failed refresh that keeps the cached
        /// credentials and applies the 60 to 90 second backoff for credentials with no remaining lifetime.
        /// </summary>
        [TestMethod]
        public async Task UndatedCredentials_Invalidated_SameKeyReturned_IsAFailedRefreshWith60To90sBackoff()
        {
            var (creds, clock, signed) = await UndatedCredentials();
            creds.FixedAccessKey = signed.AccessKey; // the source has not rotated

            creds.Invalidate(signed);
            var served = await Get(creds, useAsync: true);
            var callsAfterFailure = creds.SourceCalls;

            Assert.AreEqual(signed.AccessKey, served.AccessKey, "the cached credentials are kept");
            await Get(creds, useAsync: true);
            Assert.AreEqual(callsAfterFailure, creds.SourceCalls, "the refresh backoff is in effect");
            AssertBackoffIs60To90Seconds(creds);
        }

        /// <summary>
        /// The same when the source fails outright after the rejection.
        /// </summary>
        [TestMethod]
        public async Task UndatedCredentials_Invalidated_SourceFails_KeepsTheCachedCredentialsWith60To90sBackoff()
        {
            var (creds, clock, signed) = await UndatedCredentials();
            creds.FailSource = true;

            creds.Invalidate(signed);
            var served = await Get(creds, useAsync: true);

            Assert.AreEqual(signed.AccessKey, served.AccessKey, "the cached credentials are kept");
            AssertBackoffIs60To90Seconds(creds);
        }

        /// <summary>
        /// A rejection recorded while a refresh holds the refresh lock expires the cached credentials when that
        /// refresh fails, so the backoff is the 60 to 90 seconds for rejected credentials. Credentials obtained without
        /// an expiration already read as expired, which used to skip that step and leave the 60 to 600 second backoff
        /// they get before any rejection.
        /// </summary>
        [TestMethod]
        public async Task UndatedCredentials_RejectedWhileARefreshHoldsTheLock_GetThe60To90sBackoff()
        {
            var (creds, clock, signed) = await UndatedCredentials();
            creds.FailSource = true;
            creds.DuringSourceCall = () =>
            {
                creds.DuringSourceCall = null;
                creds.Invalidate(signed); // the lock is held, so this only records the rejected key
            };

            var served = await Get(creds, useAsync: true);

            Assert.AreEqual(signed.AccessKey, served.AccessKey, "the cached credentials are kept");
            AssertBackoffIs60To90Seconds(creds);
        }

        private static void AssertBackoffIs60To90Seconds(ConfigurableExpirationCredentials creds)
        {
            var draws = Enumerable.Range(0, 200).Select(_ => creds.RefreshBackoffGenerator()).ToList();
            Assert.IsTrue(draws.All(d => d >= TimeSpan.FromSeconds(60) && d <= TimeSpan.FromSeconds(90)),
                "rejected credentials get the 60-90 s backoff, not the 60-600 s one for credentials without an expiration");
        }

        // --------------------------------------------- SSO fixtures

        private const string SsoStartUrl = "https://d-abc123.awsapps.com/start";
        private const string SsoCacheFolder = "credential-refresh-test";
        private const string SsoCacheFile = "40a89917e3175433e361b710a9d43528d7f1890a.json";

        private static SSOTokenManagerGetTokenOptions SsoOptions() => new SSOTokenManagerGetTokenOptions
        {
            StartUrl = SsoStartUrl,
            CacheFolderLocation = SsoCacheFolder,
            SupportsGettingNewToken = false
        };

        // An SSO token manager over a cached token that has expired but can be refreshed, whose refresh fails.
        private static SSOTokenManager ExpiredRefreshableSsoTokenManager(Exception refreshFailure)
        {
            var oidc = new Mock<ICoreAmazonSSOOIDC>();
            oidc.Setup(c => c.RefreshTokenAsync(It.IsAny<GetSsoTokenResponse>())).ThrowsAsync(refreshFailure);
            var fileSystem = new MockFileSystem();
            fileSystem.WriteAllText(Path.Combine(SsoCacheFolder, SsoCacheFile),
                "{ \"accessToken\": \"cachedToken\", \"expiresAt\": \"2000-01-01T00:00:00Z\", " +
                "\"clientId\": \"clientid\", \"clientSecret\": \"YSBzZWNyZXQ=\", " +
                "\"registrationExpiresAt\": \"3000-12-25T21:30:00Z\", \"refreshToken\": \"cachedrefreshtoken\", " +
                "\"region\": \"us-west-2\", \"startUrl\": \"" + SsoStartUrl + "\" }");
            return new SSOTokenManager(oidc.Object,
                new SSOTokenFileCache(CryptoUtilFactory.CryptoInstance, fileSystem, fileSystem));
        }

        /// <summary>
        /// The exception the production <see cref="SSOTokenManager"/> raises for an expired token whose refresh
        /// failed transiently, so the tests above classify the real thing rather than a hand-written stand-in.
        /// </summary>
        private static async Task<Exception> RealExpiredSsoTokenRefreshFailure()
        {
            var manager = ExpiredRefreshableSsoTokenManager(new AmazonServiceException("SSO OIDC is unavailable."));
            try
            {
                await manager.GetTokenAsync(SsoOptions());
            }
            catch (AmazonNonRecoverableCredentialsException e)
            {
                return e;
            }
            throw new InvalidOperationException("The SSO token manager did not fail as this fixture requires.");
        }

        // --------------------------------------------- doubles

        public enum ExpirationShape
        {
            /// <summary>A normal expiration, one <see cref="Lifetime"/> from now.</summary>
            Normal,
            /// <summary>No expiration at all: the DateTime default, as a source that omitted the field leaves it.</summary>
            Omitted,
            /// <summary>An expiration of 0, which the SSO and Cognito service model defaults yield as 1970-01-01.</summary>
            UnixEpoch,
        }

        /// <summary>
        /// Stands in for a provider whose source keeps returning the same credentials until it rotates them: IMDS, a
        /// container endpoint, the credential daemon. The gate lets a test hold the refresh lock inside the source
        /// call, which is the window <c>Invalidate()</c> cannot take the lock in.
        /// </summary>
        private sealed class StickyKeyCredentials : RefreshingAWSCredentials
        {
            private readonly ITimeProvider _clock;
            private readonly ManualResetEventSlim _gate = new ManualResetEventSlim(initialState: true);
            private int _sourceCalls;
            private int _generation = 1;

            public StickyKeyCredentials(ITimeProvider clock) : base(clock)
            {
                _clock = clock;
                // A deterministic stand-in for the jittered backoff: the upper bound of the range the specification
                // defines for the remaining lifetime at the moment the backoff is armed. That makes the armed
                // backoff observable without a test seam, and it is exactly what these fixes change -- 600 seconds
                // while the credentials still have lifetime left, 90 seconds once a rejection has expired them.
                RefreshBackoffGenerator = () =>
                {
                    var state = currentState;
                    var remaining = state == null ? TimeSpan.Zero : state.Expiration.ToUniversalTime() - _clock.CorrectedUtcNow;
                    var seconds = Math.Max(90.0, Math.Min(Math.Max(remaining.TotalSeconds, 0.0) / 2.0, 600.0));
                    return TimeSpan.FromSeconds(seconds);
                };
            }

            public int SourceCalls => Volatile.Read(ref _sourceCalls);
            public bool RotateKeyOnNextCall { get; set; }
            public bool FailNextRefresh { get; set; }

            public void CloseGate() => _gate.Reset();
            public void OpenGate() => _gate.Set();

            // Runs the advisory refresh for the caller, which is the path a proactive fetcher takes: it holds the
            // refresh lock across the whole source call while the cached credentials are still valid.
            public void ForceRefreshForTest()
            {
                StartProactiveRefresh();
                Assert.IsTrue(SpinWait.SpinUntil(() => RefreshingCredentialsTestProbes.IsIdle(this), WaitTimeout),
                    "the proactive refresh did not finish");
            }

            protected override bool UsesManagedRefreshLifecycle => true;

            protected override CredentialsRefreshState GenerateNewCredentials()
            {
                Interlocked.Increment(ref _sourceCalls);
                Assert.IsTrue(_gate.Wait(WaitTimeout), "the test gate was never opened");

                if (FailNextRefresh)
                {
                    FailNextRefresh = false;
                    throw new AmazonClientException("The credential source is unreachable.");
                }

                if (RotateKeyOnNextCall)
                {
                    RotateKeyOnNextCall = false;
                    _generation++;
                }

                return new CredentialsRefreshState(
                    new ImmutableCredentials("AKIA_STICKY_" + _generation, "secret", "token_" + _generation),
                    _clock.CorrectedUtcNow + Lifetime, _clock);
            }

            protected override Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
                => Task.FromResult(GenerateNewCredentials());
        }

        /// <summary>
        /// Stands in for a provider whose credentials come from an SSO token, so that the real exception the
        /// production <see cref="SSOTokenManager"/> raises is classified by the real refresh lifecycle.
        /// </summary>
        private sealed class SsoTokenFailureCredentials : RefreshingAWSCredentials
        {
            private readonly ITimeProvider _clock;
            private readonly Exception _tokenFailure;
            private int _generation;
            private int _sourceCalls;

            public SsoTokenFailureCredentials(ITimeProvider clock, Exception tokenFailure) : base(clock)
            {
                _clock = clock;
                _tokenFailure = tokenFailure;
            }

            public bool FailWithTheSsoTokenError { get; set; }
            public int SourceCalls => Volatile.Read(ref _sourceCalls);

            protected override bool UsesManagedRefreshLifecycle => true;

            protected override CredentialsRefreshState GenerateNewCredentials()
            {
                Interlocked.Increment(ref _sourceCalls);
                if (FailWithTheSsoTokenError)
                    throw _tokenFailure;

                var n = ++_generation;
                return new CredentialsRefreshState(
                    new ImmutableCredentials("AKIA_SSO_" + n, "secret", "token_" + n),
                    _clock.CorrectedUtcNow + Lifetime, _clock);
            }

            protected override Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
                => Task.FromResult(GenerateNewCredentials());
        }

        /// <summary>
        /// A provider whose source can be made to answer without an expiration, as a container endpoint or the SSO
        /// and Cognito service models allow.
        /// </summary>
        private sealed class ConfigurableExpirationCredentials : RefreshingAWSCredentials
        {
            private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            private readonly ITimeProvider _clock;
            private int _sourceCalls;

            public ConfigurableExpirationCredentials(ITimeProvider clock) : base(clock) => _clock = clock;

            public int SourceCalls => Volatile.Read(ref _sourceCalls);
            public ExpirationShape Shape { get; set; } = ExpirationShape.Normal;

            /// <summary>
            /// Stands in for the EC2 instance metadata providers, the only ones that keep their own behavior for a
            /// response without an expiration.
            /// </summary>
            public bool AcceptsResponsesWithoutAnExpiration { get; set; }

            /// <summary>The lifetime of a <see cref="ExpirationShape.Normal"/> response.</summary>
            public TimeSpan SourceLifetime { get; set; } = Lifetime;

            /// <summary>The expiration of the cached state, as the source reported it.</summary>
            public DateTime RawExpirationForTest => currentState.RawExpiration;

            protected override bool AcceptsCredentialsWithoutExpiration
            {
                get
                {
                    WhileValidatingResponse?.Invoke();
                    return AcceptsResponsesWithoutAnExpiration;
                }
            }

            /// <summary>
            /// Runs when the lifecycle reads <see cref="AcceptsCredentialsWithoutExpiration"/>, which it does while
            /// validating a response: after checking it for a rejected key and before publishing it.
            /// </summary>
            public Action WhileValidatingResponse { get; set; }

            /// <summary>When set, every response carries this access key ID, as a source that has not rotated does.</summary>
            public string FixedAccessKey { get; set; }

            /// <summary>When set, the source call fails with a transient error.</summary>
            public bool FailSource { get; set; }

            /// <summary>Runs inside the source call, while the refresh holds the refresh lock.</summary>
            public Action DuringSourceCall { get; set; }

            // A subclass may assign currentState itself, so the lifecycle has to tolerate an expiration it never
            // validated.
            public void AssignStateWithExpirationForTest(DateTime expiration) =>
                currentState = new CredentialsRefreshState(
                    new ImmutableCredentials("AKIA_ASSIGNED", "secret", "token"), expiration, _clock);

            protected override bool UsesManagedRefreshLifecycle => true;

            protected override CredentialsRefreshState GenerateNewCredentials()
            {
                var n = Interlocked.Increment(ref _sourceCalls);
                DuringSourceCall?.Invoke();
                if (FailSource)
                    throw new AmazonServiceException("stub source outage");
                DateTime expiration;
                switch (Shape)
                {
                    case ExpirationShape.Omitted:
                        expiration = default(DateTime);
                        break;
                    case ExpirationShape.UnixEpoch:
                        expiration = UnixEpoch;
                        break;
                    default:
                        expiration = _clock.CorrectedUtcNow + SourceLifetime;
                        break;
                }
                return new CredentialsRefreshState(
                    new ImmutableCredentials(FixedAccessKey ?? "AKIA_SHAPE_" + n, "secret", "token_" + n), expiration, _clock);
            }

            protected override Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
                => Task.FromResult(GenerateNewCredentials());
        }

        private sealed class TestClock : ITimeProvider
        {
            private long _nowTicks;

            public TestClock(DateTime now) => Now = now;

            public DateTime Now
            {
                get => new DateTime(Interlocked.Read(ref _nowTicks), DateTimeKind.Utc);
                set => Interlocked.Exchange(ref _nowTicks, value.ToUniversalTime().Ticks);
            }

            public DateTime CorrectedUtcNow => Now;
        }

        private sealed class LogCapture : IDisposable
        {
            public sealed class Entry
            {
                public SdkLogLevel Level { get; set; }
                public string Message { get; set; }
            }

            private readonly string _factoryName = "credential-refresh-capture-" + Guid.NewGuid().ToString("N");
            private readonly List<Entry> _entries = new List<Entry>();
            private readonly object _sync = new object();

            public LogCapture() => Logger.RegisterAdaptorLoggerFactory(new Factory(_factoryName, this));

            public IReadOnlyList<Entry> Entries
            {
                get { lock (_sync) { return _entries.ToList(); } }
            }

            public void Dispose()
            {
                Logger.DeregisterAdaptorLoggerFactory(_factoryName);
                Logger.ClearLoggerCache();
            }

            private void Add(SdkLogLevel level, string message)
            {
                lock (_sync) { _entries.Add(new Entry { Level = level, Message = message }); }
            }

            private sealed class Factory : IAdaptorLoggerFactory
            {
                private readonly LogCapture _owner;
                public Factory(string name, LogCapture owner) { Name = name; _owner = owner; }
                public string Name { get; }
                public IAdaptorLogger CreateAdaptorLogger(Type type) => new Adaptor(_owner);
            }

            private sealed class Adaptor : IAdaptorLogger
            {
                private readonly LogCapture _owner;
                public Adaptor(LogCapture owner) { _owner = owner; }
                public bool IsEnabled(SdkLogLevel level) => true;
                public void Log(SdkLogLevel level, string message, Exception ex, params object[] parameters)
                    => _owner.Add(level, parameters == null || parameters.Length == 0
                        ? message
                        : string.Format(CultureInfo.InvariantCulture, message, parameters));
            }
        }
    }
}
