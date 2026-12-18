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

using Amazon.Runtime.Internal.Util;
using Amazon.Util.Internal;
using System;
using System.Globalization;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime.Internal;

namespace Amazon.Runtime
{
    /// <summary>
    /// Abstract class for automatically refreshing AWS credentials
    /// </summary>
    public abstract class RefreshingAWSCredentials : AWSCredentials, IDisposable
    {
        private readonly Logger _logger = Logger.GetLogger(typeof(RefreshingAWSCredentials));
        protected readonly ITimeProvider _timeProvider;

        protected RefreshingAWSCredentials() : this(DefaultTimeProvider.Instance) { }

        protected RefreshingAWSCredentials(ITimeProvider timeProvider)
        {
            _timeProvider = timeProvider ?? DefaultTimeProvider.Instance;
            RefreshBackoffGenerator = () => CredentialRefreshPolicy.NextRefreshBackoff(RemainingLifetime());
        }

        /// <inheritdoc/>
        public override DateTime? Expiration
        {
            get
            {
                // Read the field once: ClearCredentials can set it to null at any time.
                var state = currentState;
                if (state == null)
                {
                    return null;
                }
                return state.ExpirationUtc;
            }
        }

        #region Refresh data

        /// <summary>
        /// Refresh state container consisting of credentials
        /// and the date of the their expiration
        /// </summary>
        public class CredentialsRefreshState
        {
            private readonly ITimeProvider _timeProvider;
            private DateTime _expiration;
            private DateTime _expirationUtc;

            public ImmutableCredentials Credentials { get; set; }

            public DateTime Expiration
            {
                get { return _expiration; }
                set
                {
                    _expiration = value;
                    _expirationUtc = value.ToUniversalTime();
                }
            }

            /// <summary>
            /// The provider-reported expiration (UTC), before <see cref="ExpirationBuffer"/> is subtracted. Separates the
            /// mandatory phase (inside the buffer) from the expired phase. Equals <see cref="ExpirationUtc"/> until
            /// <see cref="CaptureRawExpiration"/> runs.
            /// </summary>
            internal DateTime RawExpiration { get; private set; }

            /// <summary>
            /// <see cref="RawExpiration"/> minus the time the windows were finalized -- the input to the
            /// advisory-window lifetime table. Zero when unknown.
            /// </summary>
            internal TimeSpan Lifetime { get; private set; }

            /// <summary>
            /// Instant at or after which a non-blocking advisory (background) refresh becomes due.
            /// </summary>
            internal DateTime AdvisoryRefreshAt { get; private set; }

            /// <summary>
            /// True when the credential source returned these credentials without an expiration. Preserved by
            /// <see cref="WithExpiredAt"/>: under the credential refresh specification, whether a later response without
            /// an expiration can replace them depends on what the source returned, not on the expiration invalidation set.
            /// </summary>
            internal bool ObtainedWithoutExpiration { get; private set; }

            internal void MarkObtainedWithoutExpiration() => ObtainedWithoutExpiration = true;


            public CredentialsRefreshState() : this(null, default) { }

            public CredentialsRefreshState(ImmutableCredentials credentials, DateTime expiration) 
                : this (credentials, expiration, DefaultTimeProvider.Instance) { }

            public CredentialsRefreshState(ImmutableCredentials credentials, DateTime expiration, ITimeProvider timeProvider)
            {
                Credentials = credentials;
                Expiration = expiration;
                RawExpiration = ExpirationUtc;
                AdvisoryRefreshAt = ExpirationUtc;
                _timeProvider = timeProvider ?? DefaultTimeProvider.Instance;
            }

            /// <summary>
            /// <see cref="Expiration"/> as a UTC instant; every refresh decision compares UTC instants. As in earlier
            /// versions of the SDK, <see cref="DateTimeKind.Unspecified"/> is treated as local time.
            /// <see cref="Expiration"/> keeps the kind the caller used.
            /// </summary>
            internal DateTime ExpirationUtc => _expirationUtc;

            /// <summary>
            /// Subtracts <paramref name="buffer"/>. <see cref="ExpirationUtc"/> is reduced as a UTC instant, so it stays
            /// exact across a daylight saving time change; <see cref="Expiration"/> is reduced as in earlier SDK versions.
            /// </summary>
            internal void ApplyExpirationBuffer(TimeSpan buffer)
            {
                _expirationUtc -= buffer;
                _expiration -= buffer;
            }

            internal bool IsExpiredWithin(TimeSpan preemptExpiryTime)
            {
                var now = _timeProvider.CorrectedUtcNow;
                var expiration = ExpirationUtc;
                // Saturate instead of letting the subtraction throw ArgumentOutOfRangeException for an expiration
                // near DateTime.MinValue (an omitted field, or a subclass assigning currentState). Such credentials
                // are expired.
                if (expiration - DateTime.MinValue <= preemptExpiryTime)
                    return true;
                return now > expiration - preemptExpiryTime;
            }

            /// <summary>
            /// True when the expiration is at or before now. Unlike <see cref="IsExpiredWithin"/>,
            /// <c>Expiration == now</c> counts as stale: a source response that expires exactly now cannot be safely used.
            /// </summary>
            internal bool IsStaleAsOfNow()
            {
                return _timeProvider.CorrectedUtcNow >= ExpirationUtc;
            }

            /// <summary>
            /// Records the provider-reported expiration as <see cref="RawExpiration"/>. Must be called before
            /// <see cref="ExpirationBuffer"/> is subtracted.
            /// </summary>
            internal void CaptureRawExpiration()
            {
                RawExpiration = ExpirationUtc;
            }

            /// <summary>
            /// Freezes the derived refresh instants for this credentials generation, after
            /// <see cref="CaptureRawExpiration"/> and any <see cref="ExpirationBuffer"/> subtraction. Freezing rather than
            /// recomputing per read gives every reader the same windows, which prevents duplicate refreshes.
            /// </summary>
            internal void FinalizeWindows(TimeSpan advisoryWindow, ITimeProvider timeProvider)
            {
                var provider = timeProvider ?? _timeProvider;
                var now = provider.CorrectedUtcNow;
                Lifetime = RawExpiration - now;

                var advisoryRefreshAt = ExpirationUtc - advisoryWindow;
                // Credentials whose lifetime is within their advisory window are born inside it; clamp to now so the
                // advisory refresh is due immediately, as the credential refresh specification requires.
                AdvisoryRefreshAt = advisoryRefreshAt < now ? now : advisoryRefreshAt;
            }

            /// <summary>
            /// Returns a new state with the same credentials, expired as of <paramref name="now"/>, so the next call
            /// performs a mandatory refresh while these credentials remain the static-stability fallback. Callers swap
            /// the reference atomically. The published instance is never mutated: other threads read its DateTime
            /// fields lock-free, and a DateTime write is not atomic on 32-bit runtimes, so it could be read torn.
            /// </summary>
            internal CredentialsRefreshState WithExpiredAt(DateTime now)
            {
                // The constructor sets Expiration, RawExpiration and AdvisoryRefreshAt to now and leaves Lifetime zero.
                return new CredentialsRefreshState(Credentials, now, _timeProvider)
                {
                    ObtainedWithoutExpiration = ObtainedWithoutExpiration
                };
            }
        }

        /// <summary>
        /// Represents the current state of the Credentials.
        /// </summary>
        /// <remarks>This can be cleared without synchronization.</remarks>
        protected volatile CredentialsRefreshState currentState;

        #region Private members

        private TimeSpan _expirationBuffer = TimeSpan.FromMinutes(1);

        // The message earlier versions of the SDK logged for a failed background refresh.
        private const string BackgroundRefreshFailedMessage = "Exception occurred performing background credentials refresh.";

        // The PreemptExpiryTime that was set, or null if none (see PreemptExpiryTime). One reference published with
        // Volatile, so "is set" and the value are read together and the TimeSpan is never read torn on 32-bit runtimes.
        private ConfiguredTimeSpan _configuredPreemptExpiryTime;

        // End of the refresh backoff as UTC ticks; 0 when none is in effect. A long accessed through Interlocked
        // because a DateTime is not written atomically on 32-bit runtimes and the reads here are lock-free.
        private long _nextRefreshAllowedAtTicks;

        // Non-recoverable error cache: one reference holding the error and its expiry, so a lock-free read sees both.
        // Every access goes through Volatile or Interlocked (see GetLiveCachedError for the lock-free expiry clear).
        private CachedCredentialError _cachedError;

        // True when the most recent refresh failed non-recoverably; cleared by a success, a recoverable failure or
        // ClearCredentials. Unlike the cached error it does not lapse after 1-5 seconds: while set, an advisory-window
        // call refreshes while the caller waits, so the caller sees the error if it recurs. Accessed through Volatile.
        private bool _lastRefreshFailedNonRecoverably;

        // Number of ClearCredentials calls, which do not take the lock. An attempt that sees the count change before it
        // fails records no cached error or backoff: the failure belongs to the discarded state. A success is still
        // published, because a provider can clear from inside its own fetch. Accessed through Interlocked and Volatile.
        private int _clearCount;

        // 1 while a background refresh is dispatched and not finished, toggled with Interlocked so at most one is in
        // flight. Does not gate the mandatory path; the semaphore serializes the source calls.
        private int _backgroundRefreshInFlight;

        // The background-refresh scope of the current flow, or null (see IsBackgroundRefresh). Static, so every provider
        // the source call reaches sees it. An AsyncLocal set inside an async method, so it flows into the awaited source
        // call but not back to the caller or into other flows (other threads, or waiters on a lock this flow holds).
        // Work started during the call inherits it and can outlive the call (for example, the long-lived thread
        // AWSSDKUtils.InvokeInBackground creates on first use), so the scope is deactivated when the call ends.
        private static readonly AsyncLocal<BackgroundRefreshScope> _backgroundRefreshScope = new AsyncLocal<BackgroundRefreshScope>();

        // Advances on each reset from outside a fetch of this provider (ClearCredentials, including through
        // CognitoAWSCredentials.Clear or RemoveLogin); a fetch compares it with the value it started from. A generation
        // rather than a flag: clearing a flag when a fetch starts races a reset in that window, and clearing it when
        // the fetch ends merges overlapping resets. It covers state a provider keeps outside currentState, whose object
        // identity already covers the cached credentials. Accessed through Interlocked and Volatile.
        private int _resetGeneration;

        // The reset generation the current flow's fetch of this provider started from; null outside a fetch.
        // Flow-scoped, so a reset from another thread can be told from a clear the fetch makes itself.
        private readonly AsyncLocal<int?> _fetchResetGeneration = new AsyncLocal<int?>();

        // Access key IDs Invalidate() recorded as rejected (invalidated_access_key_ids in the credential refresh
        // specification; see ThrowIfRefreshReturnedRejectedCredentials). Cleared by a success (see PublishRefreshSuccess)
        // and by ClearCredentials.
        // An immutable array swapped through Interlocked: Invalidate() records keys without the lock.
        private string[] _invalidatedAccessKeyIds = EmptyAccessKeyIds;

        private static readonly string[] EmptyAccessKeyIds = new string[0];

        // Bounds the keys recorded for a provider rejected repeatedly without a successful refresh; the oldest is
        // dropped. In practice there is one: only a successful refresh caches a new key, and it clears the set.
        private const int MaxInvalidatedAccessKeyIds = 8;

        // The cached state whose background refresh needs the caller (see CredentialRefreshDeferredException), or null.
        // While currentState is this state no further background refresh starts; a call refreshes it at Expiration.
        // Cleared when new credentials are cached and by ClearCredentials. Accessed through Volatile.
        private CredentialsRefreshState _backgroundRefreshDeferredState;

        // Test seam; see its use in BackgroundCredentialsRefreshAsync. Never set in production.
        internal Action _backgroundRefreshStartingHookForTests;

        // Times the refresh backoff was applied, and the count last logged by ServeCachedDuringRefreshBackoff, so it
        // logs once per backoff. Accessed through Interlocked and Volatile.
        private int _refreshBackoffCount;
        private int _refreshBackoffCountLogged;

        // Set by Dispose(bool) before it disposes the semaphore, and read without the lock by Invalidate.
        private volatile bool _disposed;

        // The timer started by StartScheduledRefresh, or null. Disposed by Dispose(bool).
        private Timer _scheduledRefreshTimer;

        private readonly SemaphoreSlim _updateGeneratedCredentialsSemaphore = new SemaphoreSlim(1, 1);

        /// <summary>
        /// The credential lifecycle phase, derived from the cached state and the current time.
        /// </summary>
        private enum RefreshPhase
        {
            /// <summary>No cached credentials -- a blocking initial fetch is required.</summary>
            NoCredentials,
            /// <summary>Cached credentials are valid and well before the advisory window.</summary>
            Valid,
            /// <summary>Inside the advisory window: serve cached, refresh in the background.</summary>
            Advisory,
            /// <summary>Past Expiration but before RawExpiration: inside our safety buffer, refresh blocking.</summary>
            Mandatory,
            /// <summary>Past RawExpiration: the service will reject these, refresh blocking.</summary>
            Expired,
        }

        /// <summary>
        /// An immutable holder for a <see cref="TimeSpan"/> setting, so that the setting is published as one reference.
        /// </summary>
        private sealed class ConfiguredTimeSpan
        {
            public ConfiguredTimeSpan(TimeSpan value)
            {
                Value = value;
            }

            public TimeSpan Value { get; }
        }

        /// <summary>
        /// A non-recoverable error and the instant it stops being cached. Captured once and rethrown from that capture:
        /// capturing on each rethrow would append a stack-trace segment to the shared exception every time.
        /// </summary>
        private sealed class CachedCredentialError
        {
            public ExceptionDispatchInfo Error { get; }
            public DateTime CachedUntil { get; }

            public CachedCredentialError(Exception exception, DateTime cachedUntil)
            {
                Error = ExceptionDispatchInfo.Capture(exception);
                CachedUntil = cachedUntil;
            }
        }

        /// <summary>
        /// Marks one call of a background refresh to its credential source (see IsBackgroundRefresh). The call's flow,
        /// and work that the call starts, carry the scope; the refresh clears <see cref="Active"/> when the call ends.
        /// </summary>
        private sealed class BackgroundRefreshScope
        {
            // Read on every thread that carries the scope, hence volatile.
            internal volatile bool Active = true;
        }

        #endregion

        #endregion

        #region Properties

        /// <summary>
        /// If credentials are still valid but the expiration is within the Expiration minus PreemptExpiryTime a
        /// background refresh of the credentials will be triggered.
        /// <para />
        /// For providers that use the credential refresh lifecycle (see <see cref="UsesManagedRefreshLifecycle"/>),
        /// when this is not set the window is chosen from each set of credentials' lifetime when fetched, measured to
        /// the expiration the source reported (20 minutes or less: 5 minutes; more than 20 and less than 90 minutes:
        /// 15 minutes; 90 minutes or more: 60 minutes). Reading the property then returns the current credentials'
        /// window, or 5 minutes when no lifetime is known (for example, before the first fetch). Credentials whose
        /// lifetime is no longer than their window are inside it when fetched, so each call starts a background
        /// refresh unless one is already running or the refresh backoff applies.
        /// <para />
        /// For these providers a value that is set replaces the lifetime table for credentials fetched afterwards;
        /// cached credentials keep their window. It is measured from <see cref="Expiration"/>, which has
        /// <see cref="ExpirationBuffer"/> subtracted, as in earlier versions of the SDK, so
        /// <c>PreemptExpiryTime = PreemptExpiryTime</c> is not a no-op: later credentials no longer get a lifetime-based
        /// window, and their background refresh starts <see cref="ExpirationBuffer"/> (1 minute by default) earlier
        /// than the window that was read.
        /// <para />
        /// For other providers, such as <see cref="ProcessAWSCredentials"/>, <see cref="FederatedAWSCredentials"/> and
        /// classes that derive directly from <see cref="RefreshingAWSCredentials"/> or
        /// <see cref="URIBasedRefreshingCredentialHelper"/>, the property keeps its earlier behavior: it returns the value
        /// set (zero, meaning no background refresh, unless set), and a value takes effect immediately, including for
        /// cached credentials.
        /// </summary>
        public TimeSpan PreemptExpiryTime
        {
            get
            {
                var configured = Volatile.Read(ref _configuredPreemptExpiryTime);
                if (configured != null)
                    return configured.Value;
                if (!UsesManagedRefreshLifecycle)
                    return TimeSpan.Zero;

                var state = currentState;
                return CredentialRefreshPolicy.AdvisoryWindowForLifetime(state?.Lifetime ?? TimeSpan.Zero);
            }
            set
            {
                if (value < TimeSpan.Zero)
                    throw new ArgumentOutOfRangeException("value", "PreemptExpiryTime cannot be negative");
                Volatile.Write(ref _configuredPreemptExpiryTime, new ConfiguredTimeSpan(value));
            }
        }

        /// <summary>
        /// Whether the SDK manages when this provider's credentials are refreshed, how a failed refresh is handled, and
        /// what happens when a service rejects them. Override to return <c>true</c> to opt in; the default is
        /// <c>false</c>. The value is read on every call, so return the same value for the life of the instance.
        /// <para />
        /// A provider that opts in gets this behavior:
        /// <list type="bullet">
        /// <item><description>Refresh timing: unless <see cref="PreemptExpiryTime"/> is set, the background refresh
        /// window is chosen from the lifetime of each set of credentials (see
        /// <see cref="PreemptExpiryTime"/>).</description></item>
        /// <item><description>Failed refreshes: the cached credentials are returned, even if expired, and
        /// <see cref="GetCredentials()"/> does not contact the credential source again until the refresh backoff has
        /// elapsed. The backoff is random, between 1 minute and half the time the cached credentials have left, at most
        /// 10 minutes and at least 1.5 minutes.</description></item>
        /// <item><description>Non-recoverable errors: an error for which <see cref="IsNonRecoverableError"/> returns
        /// <c>true</c> is raised immediately, never replaced by the cached credentials, and raised again by
        /// <see cref="GetCredentials()"/> for the next 1 to 5 seconds without contacting the credential
        /// source.</description></item>
        /// <item><description>Rejected credentials: when a service rejects a request signed with these credentials with
        /// <c>ExpiredToken</c> or <c>ExpiredTokenException</c>, the SDK calls <see cref="Invalidate"/> and retries the
        /// request under the client's retry policy with credentials resolved again. The retry counts toward the maximum
        /// number of attempts and uses retry quota.</description></item>
        /// </list>
        /// A provider that does not opt in keeps the behavior of earlier versions of the SDK: a failed refresh of expired
        /// credentials throws, with no refresh backoff or fallback to the cached credentials; a background refresh starts
        /// within <see cref="PreemptExpiryTime"/> (zero unless set) of <see cref="Expiration"/>, and the next such call
        /// tries again if it fails; and a rejected request is neither invalidated nor retried. For
        /// <see cref="GetCredentials(TimeSpan)"/>, see that method.
        /// <para />
        /// The SDK's EC2 instance metadata (<see cref="InstanceProfileAWSCredentials"/> and the default credential
        /// chain's provider), container (<see cref="GenericContainerCredentials"/>),
        /// <see cref="AssumeRoleAWSCredentials"/>, <see cref="AssumeRoleWithWebIdentityCredentials"/>,
        /// <see cref="SSOAWSCredentials"/>, <see cref="LoginAWSCredentials"/> and <c>CognitoAWSCredentials</c> providers
        /// opt in; derived classes inherit that and cannot override it. <see cref="ProcessAWSCredentials"/>,
        /// <see cref="FederatedAWSCredentials"/>, and classes that derive directly from
        /// <see cref="RefreshingAWSCredentials"/> or <see cref="URIBasedRefreshingCredentialHelper"/> (the base class of
        /// the instance metadata and container providers) do not.
        /// </summary>
        protected virtual bool UsesManagedRefreshLifecycle => false;

        /// <summary>
        /// When true, a credential source response without an expiration is cached as it arrived instead of raising an
        /// error that names the missing field. It reads as expired, so the next request for credentials fetches again:
        /// the existing behavior of the EC2 instance metadata providers, which the credential refresh specification
        /// keeps for the lifetime of those credentials. Only those two providers override this.
        /// <para />
        /// Once credentials that have an expiration are cached, a response without one is a failed refresh for every
        /// provider, including these two.
        /// </summary>
        protected virtual bool AcceptsCredentialsWithoutExpiration => false;

        /// <summary>
        /// Produces the refresh backoff duration: <see cref="CredentialRefreshPolicy.NextRefreshBackoff(TimeSpan)"/> of
        /// the cached credentials' remaining lifetime. Replaced in unit tests to make the backoff deterministic.
        /// </summary>
        internal Func<TimeSpan> RefreshBackoffGenerator { get; set; }

        // Time left until the source-reported expiration (zero if none is cached or it has passed); the backoff scales
        // with it. Credentials cached without an expiration count as unlimited, as the credential refresh specification
        // requires (a 60 to 600 second backoff), until invalidation sets their expiration to now.
        private TimeSpan RemainingLifetime()
        {
            var state = currentState;
            if (state == null)
                return TimeSpan.Zero;
            if (HasMissingExpiration(state))
                return TimeSpan.MaxValue;
            var remaining = state.RawExpiration - _timeProvider.CorrectedUtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        /// <summary>
        /// Test-only seam producing the non-recoverable error cache duration. Defaults to a uniform random
        /// value in [1s, 5s]. Overridden in unit tests to make the cache window deterministic.
        /// </summary>
        internal Func<TimeSpan> NonRecoverableErrorCacheGenerator { get; set; } = CredentialRefreshPolicy.NextNonRecoverableErrorCacheDuration;


        /// <summary>
        /// The time subtracted from the expiration provided by the credentials provider and then used for determining 
        /// if the credentials are expired. This provides a buffer to avoid corner case issues of processing time
        /// on the client side before the credentials are actually used for signing and validation on the server side.
        /// </summary>
        public TimeSpan ExpirationBuffer
        {
            get { return _expirationBuffer; }
            set
            {
                if (value < TimeSpan.Zero)
                    throw new ArgumentOutOfRangeException("value", "ExpirationBuffer cannot be negative");
                _expirationBuffer = value;
            }
        }

        #endregion

        #region Override methods

        /// <summary>
        /// Returns the cached credentials, refreshing them first when needed. Before the background refresh window (see
        /// <see cref="PreemptExpiryTime"/>) they are returned without taking a lock; inside it they are returned
        /// immediately and a background refresh may start. From <see cref="Expiration"/> on, the call waits for a
        /// refresh, unless the refresh backoff is in effect, in which case the cached credentials are returned. The
        /// first call, when nothing is cached, waits for the initial fetch and throws if it fails. Do not rely on
        /// <see cref="Expiration"/> before calling <see cref="GetCredentials()"/>, because the call can update it.
        /// <para />
        /// For providers that use the credential refresh lifecycle (see <see cref="UsesManagedRefreshLifecycle"/>), a
        /// failed refresh returns the cached credentials instead of throwing, so they may have expired; a
        /// non-recoverable error is thrown. After a non-recoverable failure, a call inside the background refresh
        /// window refreshes while the caller waits, unless another caller is already refreshing, so the error is raised
        /// if it recurs. Other providers throw when a refresh of expired credentials fails, as in earlier versions of
        /// the SDK.
        /// </summary>
        /// <returns>An instance of ImmutableCredentials</returns>
        public override sealed ImmutableCredentials GetCredentials()
        {
            // The sync and async entry points share this lifecycle:
            //   NoCredentials -> blocking initial fetch; throws on failure (nothing to fall back on).
            //   Valid         -> return cached, no lock.
            //   Advisory      -> return cached; dispatch one background refresh, or after a non-recoverable
            //                    failure refresh in-line if the lock is free.
            //   Mandatory     -> blocking refresh; on recoverable failure return cached (static stability).
            //   Expired       -> as Mandatory; the service may reject these credentials.
            // During the refresh backoff, Mandatory and Expired return cached without waiting for the lock.
            var tempState = currentState;
            var phase = ClassifyState(tempState);

            // Phase 1: lock-free fast path.
            if (phase == RefreshPhase.Valid)
                return tempState.Credentials;

            // Raise a non-recoverable error still within its 1-5s cache duration without contacting the source; this
            // is how a background refresh's error reaches the next caller. The Valid fast path deliberately skips this
            // check, so valid credentials are served without throwing.
            ThrowIfNonRecoverableErrorCached();

            if (phase == RefreshPhase.Advisory)
            {
                // After a non-recoverable failure whose cache duration has elapsed, refresh in-line so this caller sees
                // the outcome; a background attempt would fail again with nobody to report it to.
                if (!LastRefreshFailedNonRecoverably)
                {
                    TriggerBackgroundRefreshIfNeeded(tempState);
                    return tempState.Credentials;
                }

                // Only try the lock: the cached credentials are still valid, so don't wait for another refresh.
                if (!_updateGeneratedCredentialsSemaphore.Wait(TimeSpan.Zero))
                    return tempState.Credentials;
            }
            else
            {
                // During the backoff, return cached without waiting for another caller's refresh. Rechecked under the
                // lock, since a refresh that failed while this caller waited may have applied the backoff.
                if (phase != RefreshPhase.NoCredentials && IsRefreshRateLimited())
                    return ServeCachedDuringRefreshBackoff(tempState, phase);
                _updateGeneratedCredentialsSemaphore.Wait();
            }

            try
            {
                // Phase 2: recheck under the lock -- another thread may have refreshed while we waited.
                tempState = currentState;
                phase = ClassifyState(tempState);

                if (phase == RefreshPhase.NoCredentials)
                    return FetchInitialCredentials();

                if (phase == RefreshPhase.Mandatory || phase == RefreshPhase.Expired)
                    return AttemptMandatoryRefresh(tempState, phase);

                if (phase == RefreshPhase.Advisory && LastRefreshFailedNonRecoverably)
                    return AttemptAdvisoryRefresh(tempState);

                // Another thread refreshed while we waited. If still advisory, a later call dispatches the refresh.
                return tempState.Credentials;
            }
            finally
            {
                _updateGeneratedCredentialsSemaphore.Release();
            }
        }

        /// <summary>
        /// Asynchronous version of <see cref="GetCredentials()"/>, with the same refresh behavior. Do not rely on
        /// <see cref="Expiration"/> before calling <see cref="GetCredentialsAsync()"/>, because the call can update it.
        /// <para />
        /// For providers that use the credential refresh lifecycle (see <see cref="UsesManagedRefreshLifecycle"/>), a
        /// failed refresh returns the cached credentials instead of throwing, so they may have expired.
        /// </summary>
        /// <returns>A task whose result is an ImmutableCredentials instance.</returns>
        public override sealed async Task<ImmutableCredentials> GetCredentialsAsync()
        {
            var tempState = currentState;
            var phase = ClassifyState(tempState);

            if (phase == RefreshPhase.Valid)
                return tempState.Credentials;

            // Mirrors GetCredentials(); see the comments there.
            ThrowIfNonRecoverableErrorCached();

            if (phase == RefreshPhase.Advisory)
            {
                if (!LastRefreshFailedNonRecoverably)
                {
                    TriggerBackgroundRefreshIfNeeded(tempState);
                    return tempState.Credentials;
                }

                if (!await _updateGeneratedCredentialsSemaphore.WaitAsync(TimeSpan.Zero).ConfigureAwait(false))
                    return tempState.Credentials;
            }
            else
            {
                if (phase != RefreshPhase.NoCredentials && IsRefreshRateLimited())
                    return ServeCachedDuringRefreshBackoff(tempState, phase);
                await _updateGeneratedCredentialsSemaphore.WaitAsync().ConfigureAwait(false);
            }

            try
            {
                tempState = currentState;
                phase = ClassifyState(tempState);

                if (phase == RefreshPhase.NoCredentials)
                    return await FetchInitialCredentialsAsync().ConfigureAwait(false);

                if (phase == RefreshPhase.Mandatory || phase == RefreshPhase.Expired)
                    return await AttemptMandatoryRefreshAsync(tempState, phase).ConfigureAwait(false);

                if (phase == RefreshPhase.Advisory && LastRefreshFailedNonRecoverably)
                    return await AttemptAdvisoryRefreshAsync(tempState).ConfigureAwait(false);

                return tempState.Credentials;
            }
            finally
            {
                _updateGeneratedCredentialsSemaphore.Release();
            }
        }

        /// <summary>
        /// Classifies the lifecycle phase for <paramref name="state"/> against the current corrected time.
        /// </summary>
        private RefreshPhase ClassifyState(CredentialsRefreshState state)
        {
            if (state == null)
                return RefreshPhase.NoCredentials;

            // Compare UTC instants: Expiration keeps the DateTimeKind the source used.
            var now = _timeProvider.CorrectedUtcNow;
            if (!UsesManagedRefreshLifecycle)
            {
                // Providers that do not opt in keep the checks of earlier SDK versions, made on every call against the
                // current Expiration and PreemptExpiryTime.
                var expiration = state.ExpirationUtc;
                if (now > expiration)
                    return now < state.RawExpiration ? RefreshPhase.Mandatory : RefreshPhase.Expired;
                if (now > expiration - ConfiguredPreemptExpiryTimeOrZero)
                    return RefreshPhase.Advisory;
                return RefreshPhase.Valid;
            }

            // Expiration first, so a subclass that forces a refresh by moving currentState.Expiration earlier gets it on
            // the next call, as in earlier SDK versions. Otherwise the order does not matter: AdvisoryRefreshAt is later
            // than Expiration only for credentials fetched already inside ExpirationBuffer, which are past Expiration.
            if (now >= state.ExpirationUtc)
                return now < state.RawExpiration ? RefreshPhase.Mandatory : RefreshPhase.Expired;
            if (now < state.AdvisoryRefreshAt)
                return RefreshPhase.Valid;
            return RefreshPhase.Advisory;
        }

        // Caller holds the semaphore. Throws on failure: there are no cached credentials to fall back on.
        private ImmutableCredentials FetchInitialCredentials()
        {
            // Callers queued behind a non-recoverable failure get the cached error instead of calling the source.
            // Outside the try block, so the rethrow is not cached again.
            ThrowIfNonRecoverableErrorCached();
            var clearCount = Volatile.Read(ref _clearCount);
            try
            {
                var newState = GenerateNewCredentialsInFetchScope();
                if (TryPublishExpiredInitialCredentials(newState))
                    return newState.Credentials;
                ValidateGeneratedCredentials(newState);
                PublishRefreshSuccess(newState);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                // The background refresh of a provider using this one as its source needs the caller (see
                // CredentialRefreshDeferredException). Not a failure of this provider: pass it on unchanged, before any
                // classification, so nothing is cached, backed off, substituted or logged. Every source path does this.
                throw;
            }
            catch (Exception e) when (IsNonRecoverableError(e))
            {
                var replacement = OnNonRecoverableRefreshFailure(e, clearCount); // cached for 1-5s, no backoff
                if (replacement == null)
                    throw;
                throw replacement;
            }
            catch (Exception)
            {
                // No backoff on the initial fetch: with nothing to serve, it would turn a transient failure into an
                // outage.
                throw;
            }
        }

        private async Task<ImmutableCredentials> FetchInitialCredentialsAsync()
        {
            ThrowIfNonRecoverableErrorCached();
            var clearCount = Volatile.Read(ref _clearCount);
            try
            {
                var newState = await GenerateNewCredentialsInFetchScopeAsync().ConfigureAwait(false);
                if (TryPublishExpiredInitialCredentials(newState))
                    return newState.Credentials;
                ValidateGeneratedCredentials(newState);
                PublishRefreshSuccess(newState);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                throw;
            }
            catch (Exception e) when (IsNonRecoverableError(e))
            {
                var replacement = OnNonRecoverableRefreshFailure(e, clearCount);
                if (replacement == null)
                    throw;
                throw replacement;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Caller holds the semaphore. For providers that use the refresh lifecycle, caches and returns an already-expired
        // initial response instead of failing: a source can keep serving its last credentials while its own source is
        // down (IMDS does), and services may still accept them. No backoff, so the next call runs the mandatory refresh.
        private bool TryPublishExpiredInitialCredentials(CredentialsRefreshState newState)
        {
            if (!UsesManagedRefreshLifecycle || newState?.Credentials == null || !IsExpired(newState))
                return false;
            // A missing expiration is not an expired response; ValidateGeneratedCredentials handles it.
            if (HasMissingExpiration(newState))
                return false;

            // Rebuilt from the reported UTC expiration (no buffer), so it classifies as expired whatever DateTimeKind
            // the source used.
            var expiration = newState.ExpirationUtc;
            PublishRefreshSuccess(new CredentialsRefreshState(newState.Credentials, expiration, _timeProvider));

            _logger.WarnFormat(
                "The credential source returned credentials that have already expired. Expiration time: {0}, Current time: {1}. " +
                "No other credentials are cached, so the SDK will use these credentials and refresh them on the next request for credentials.",
                expiration.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture),
                _timeProvider.CorrectedUtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture));
            return true;
        }

        // Caller holds the semaphore. tempState is non-null. Blocking refresh with static stability on failure.
        private ImmutableCredentials AttemptMandatoryRefresh(CredentialsRefreshState tempState, RefreshPhase phase)
        {
            // As in FetchInitialCredentials.
            ThrowIfNonRecoverableErrorCached();

            if (IsRefreshRateLimited())
                return ServeCachedDuringRefreshBackoff(tempState, phase);

            LogCredentialsExpired(tempState);
            var clearCount = Volatile.Read(ref _clearCount);
            try
            {
                var newState = GenerateNewCredentialsInFetchScope();
                ThrowIfRefreshReturnedRejectedCredentials(newState);
                ValidateGeneratedCredentials(newState);
                PublishRefreshSuccess(newState, rejectionChecked: true);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                // Passed on unchanged; see FetchInitialCredentials.
                throw;
            }
            catch (Exception e) when (IsNonRecoverableError(e))
            {
                // Non-recoverable overrides static stability: serving credentials whose identity source is
                // gone only defers a guaranteed failure and hides its cause.
                var replacement = OnNonRecoverableRefreshFailure(e, clearCount);
                if (replacement == null)
                    throw;
                throw replacement;
            }
            catch (Exception e)
            {
                // Providers that do not opt in keep the earlier behavior: no backoff and no fallback.
                if (!UsesManagedRefreshLifecycle)
                    throw;
                // Before the backoff is drawn, so a rejection recorded while this refresh held the lock shortens it.
                ExpireCachedCredentialsRejectedWhileRefreshing();
                SetRefreshBackoff(clearCount);
                LogRefreshBackoffArmed(e);
                return tempState.Credentials;
            }
        }

        private async Task<ImmutableCredentials> AttemptMandatoryRefreshAsync(CredentialsRefreshState tempState, RefreshPhase phase)
        {
            ThrowIfNonRecoverableErrorCached();

            if (IsRefreshRateLimited())
                return ServeCachedDuringRefreshBackoff(tempState, phase);

            LogCredentialsExpired(tempState);
            var clearCount = Volatile.Read(ref _clearCount);
            try
            {
                var newState = await GenerateNewCredentialsInFetchScopeAsync().ConfigureAwait(false);
                ThrowIfRefreshReturnedRejectedCredentials(newState);
                ValidateGeneratedCredentials(newState);
                PublishRefreshSuccess(newState, rejectionChecked: true);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                throw;
            }
            catch (Exception e) when (IsNonRecoverableError(e))
            {
                var replacement = OnNonRecoverableRefreshFailure(e, clearCount);
                if (replacement == null)
                    throw;
                throw replacement;
            }
            catch (Exception e)
            {
                if (!UsesManagedRefreshLifecycle)
                    throw;
                ExpireCachedCredentialsRejectedWhileRefreshing();
                SetRefreshBackoff(clearCount);
                LogRefreshBackoffArmed(e);
                return tempState.Credentials;
            }
        }

        // Caller holds the semaphore; tempState is in the advisory window after a non-recoverable failure whose cache
        // duration has elapsed. Refreshes in-line so the caller sees a recurring non-recoverable error; any other
        // failure is handled as a failed background refresh and returns the still-valid cached credentials.
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failure other than a non-recoverable one is logged, the refresh backoff is applied, and the still-valid cached credentials are returned, as a background refresh does.")]
        private ImmutableCredentials AttemptAdvisoryRefresh(CredentialsRefreshState tempState)
        {
            ThrowIfNonRecoverableErrorCached();
            if (IsRefreshRateLimited())
                return tempState.Credentials;

            LogCredentialsPreemptExpiry(tempState);
            var clearCount = Volatile.Read(ref _clearCount);
            try
            {
                var newState = GenerateNewCredentialsInFetchScope();
                ThrowIfRefreshReturnedRejectedCredentials(newState);
                ValidateGeneratedCredentials(newState);
                PublishRefreshSuccess(newState, rejectionChecked: true);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                // Passed on unchanged; see FetchInitialCredentials. The earlier non-recoverable failure stays recorded,
                // so a call outside a background refresh still refreshes in-line.
                throw;
            }
            catch (Exception e) when (IsNonRecoverableError(e))
            {
                var replacement = OnNonRecoverableRefreshFailure(e, clearCount);
                if (replacement == null)
                    throw;
                throw replacement;
            }
            catch (Exception e)
            {
                HandleRecoverableFailureOfValidCredentials(e, clearCount);
                return tempState.Credentials;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failure other than a non-recoverable one is logged, the refresh backoff is applied, and the still-valid cached credentials are returned, as a background refresh does.")]
        private async Task<ImmutableCredentials> AttemptAdvisoryRefreshAsync(CredentialsRefreshState tempState)
        {
            ThrowIfNonRecoverableErrorCached();
            if (IsRefreshRateLimited())
                return tempState.Credentials;

            LogCredentialsPreemptExpiry(tempState);
            var clearCount = Volatile.Read(ref _clearCount);
            try
            {
                var newState = await GenerateNewCredentialsInFetchScopeAsync().ConfigureAwait(false);
                ThrowIfRefreshReturnedRejectedCredentials(newState);
                ValidateGeneratedCredentials(newState);
                PublishRefreshSuccess(newState, rejectionChecked: true);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                throw;
            }
            catch (Exception e) when (IsNonRecoverableError(e))
            {
                var replacement = OnNonRecoverableRefreshFailure(e, clearCount);
                if (replacement == null)
                    throw;
                throw replacement;
            }
            catch (Exception e)
            {
                HandleRecoverableFailureOfValidCredentials(e, clearCount);
                return tempState.Credentials;
            }
        }

        /// <summary>
        /// Dispatches at most one background refresh, on a fire-and-forget task that only tries the semaphore, so the
        /// caller never blocks. A no-op while one is in flight and, for providers that opt in to the refresh lifecycle,
        /// during the refresh backoff or after a background refresh of these credentials needed the caller (see
        /// <see cref="CredentialRefreshDeferredException"/>).
        /// </summary>
        private void TriggerBackgroundRefreshIfNeeded(CredentialsRefreshState state)
        {
            // After Dispose the semaphore is gone, so the task would only fail and log.
            if (_disposed)
                return;
            if (UsesManagedRefreshLifecycle)
            {
                if (IsRefreshRateLimited())
                    return;
                // A background refresh of these credentials needed the caller; a call refreshes them at Expiration.
                if (ReferenceEquals(state, Volatile.Read(ref _backgroundRefreshDeferredState)))
                    return;
            }
            // Providers that do not opt in skip both checks, keeping the background refresh of earlier SDK versions.
            if (Interlocked.CompareExchange(ref _backgroundRefreshInFlight, 1, 0) != 0)
                return;
            try
            {
                LogCredentialsPreemptExpiry(state);
                // Task.Run, not a direct call: WaitAsync(TimeSpan.Zero) usually completes synchronously, so the
                // overridable GenerateNewCredentialsAsync() would run on the caller's thread and block an advisory call.
                _ = Task.Run(() => BackgroundCredentialsRefreshAsync());
            }
            catch
            {
                // The refresh did not start (for example, an application's log adaptor threw), so clear the guard here.
                Interlocked.Exchange(ref _backgroundRefreshInFlight, 0);
                throw;
            }
        }

        /// <summary>
        /// Starts a background refresh even outside the refresh window, for a provider that refreshes on its own
        /// schedule to pick up newer credentials early. Never blocks, and follows the background refresh rules for when
        /// it is a no-op and how a failure is handled.
        /// </summary>
        internal void StartProactiveRefresh()
        {
            if (!UsesManagedRefreshLifecycle || _disposed)
                return;
            var state = currentState;
            if (state == null || GetLiveCachedError() != null || IsRefreshRateLimited())
                return;
            if (ReferenceEquals(state, Volatile.Read(ref _backgroundRefreshDeferredState)))
                return;
            if (Interlocked.CompareExchange(ref _backgroundRefreshInFlight, 1, 0) != 0)
                return;
            try
            {
                _logger.DebugFormat("Starting a scheduled background refresh of credentials that expire at {0}.",
                    state.ExpirationUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture));
                _ = Task.Run(() => BackgroundCredentialsRefreshAsync(proactive: true));
            }
            catch
            {
                Interlocked.Exchange(ref _backgroundRefreshInFlight, 0);
                throw;
            }
        }

        /// <summary>
        /// Calls <see cref="StartProactiveRefresh"/> every <paramref name="interval"/> until disposed. The timer holds the
        /// provider weakly, so an undisposed provider can still be collected, which stops the timer. Called once, from a
        /// constructor.
        /// </summary>
        internal void StartScheduledRefresh(TimeSpan interval)
        {
            _scheduledRefreshTimer = new Timer(OnScheduledRefresh, new WeakReference<RefreshingAWSCredentials>(this), interval, interval);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A timer callback must not throw: an exception would end the process. The refresh it starts handles and logs its own failures.")]
        private static void OnScheduledRefresh(object state)
        {
            try
            {
                if (((WeakReference<RefreshingAWSCredentials>)state).TryGetTarget(out var provider))
                {
                    provider.StartProactiveRefresh();
                }
            }
            catch (Exception e)
            {
                Logger.GetLogger(typeof(RefreshingAWSCredentials)).Debug(e, "The scheduled credential refresh could not start.");
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Fire-and-forget background refresh must not rethrow (nothing awaits it, so a rethrow becomes an unobserved task exception); the failure is logged and, for providers that opt in to the refresh lifecycle, recorded as a cached non-recoverable error or as the refresh backoff.")]
        private async Task BackgroundCredentialsRefreshAsync(bool proactive = false)
        {
            // Fire-and-forget: nothing awaits this, so it must never rethrow.
            try
            {
                // Test seam for the last-resort handler below. Never set in production.
                _backgroundRefreshStartingHookForTests?.Invoke();
                // Only try the semaphore, and hold it for the whole source call. If another caller holds it, skip: its
                // result is at least as fresh, and a concurrent fetch could duplicate source traffic, overwrite a fresh
                // result with a stale one, or re-arm the backoff after a success.
                if (!await _updateGeneratedCredentialsSemaphore.WaitAsync(TimeSpan.Zero).ConfigureAwait(false))
                    return;
                var clearCount = Volatile.Read(ref _clearCount);
                CredentialsRefreshState state = null;
                try
                {
                    // Recheck under the lock: the state may have changed while this task was scheduled. A cached error
                    // is left for the next on-demand caller.
                    state = currentState;
                    // Cleared meanwhile: do not contact the source with no caller waiting.
                    if (state == null)
                        return;
                    var phase = ClassifyState(state);
                    // Past the advisory phase, the refresh belongs to the blocking caller: a failure here would arm the
                    // backoff before the caller arrives, and the caller would make no refresh attempt at all.
                    if ((phase != RefreshPhase.Advisory && !proactive) || GetLiveCachedError() != null || IsRefreshRateLimited())
                        return;
                    // Repeat TriggerBackgroundRefreshIfNeeded's deferral check, which read the state lock-free.
                    if (UsesManagedRefreshLifecycle &&
                        ReferenceEquals(state, Volatile.Read(ref _backgroundRefreshDeferredState)))
                        return;

                    var newState = await GenerateNewCredentialsInBackgroundAsync().ConfigureAwait(false);
                    ThrowIfRefreshReturnedRejectedCredentials(newState);
                    ValidateGeneratedCredentials(newState);
                    if (!CachedStateSurvivedTheBackgroundRefresh(state))
                        return;
                    PublishRefreshSuccess(newState, rejectionChecked: true);
                }
                catch (Exception e) when (FindRefreshDeferral(e) != null)
                {
                    // The refresh needs the caller, for example an interactive SSO sign-in. Not a failure; a call
                    // refreshes the credentials at Expiration.
                    DeferRefreshToCaller(state, FindRefreshDeferral(e));
                }
                catch (Exception e)
                {
                    // Record the failure while still holding the semaphore, so a waiter that acquires it next sees the
                    // backoff or cached error instead of making its own refresh attempt.
                    if (!UsesManagedRefreshLifecycle)
                    {
                        // Log as earlier SDK versions did; the next call inside the window starts another refresh.
                        _logger.Error(e, BackgroundRefreshFailedMessage);
                    }
                    else if (IsNonRecoverableError(e))
                    {
                        // Surfaces on the next call, not on this fire-and-forget one.
                        var raised = CacheNonRecoverableFailure(e, clearCount);
                        _logger.Warn(raised,
                            "Credential refresh failed with an error that retrying cannot resolve: {0}. " +
                            "The next request for credentials will raise this error if it persists.",
                            raised.Message);
                    }
                    else
                    {
                        HandleRecoverableFailureOfValidCredentials(e, clearCount);
                    }
                }
                finally
                {
                    _updateGeneratedCredentialsSemaphore.Release();
                }
            }
            catch (Exception e)
            {
                // Last resort for failures outside the source call (for example, a dispose race on WaitAsync or
                // Release), so no backoff is armed. Logged at the level a failed background refresh uses.
                if (UsesManagedRefreshLifecycle)
                    _logger.Warn(e, BackgroundRefreshFailedMessage);
                else
                    _logger.Error(e, BackgroundRefreshFailedMessage);
            }
            finally
            {
                // Clear the single-flight guard last, so the next advisory call can dispatch a fresh attempt.
                Interlocked.Exchange(ref _backgroundRefreshInFlight, 0);
            }
        }

        /// <summary>
        /// True when the state a background refresh started from is still cached, so its result may be published.
        /// <see cref="ClearCredentials"/> and subclasses that assign <see cref="currentState"/> do not take the refresh
        /// lock, so the cache can be cleared or replaced during the source call, for example by an application logging
        /// a user out with Cognito's <c>Clear</c> or <c>RemoveLogin</c>. Publishing then would restore the discarded
        /// identity's credentials (and, for Cognito, its ID) or overwrite newer ones, so the result is dropped. Providers
        /// that do not opt in to the refresh lifecycle always publish, as in earlier versions of the SDK.
        /// </summary>
        private bool CachedStateSurvivedTheBackgroundRefresh(CredentialsRefreshState state)
        {
            if (!UsesManagedRefreshLifecycle || ReferenceEquals(currentState, state))
                return true;

            _logger.InfoFormat(
                "The cached credentials were cleared or replaced while the background refresh was contacting the " +
                "credential source, so its result was discarded. The next request for credentials will refresh them.");
            return false;
        }

        /// <summary>
        /// True while <see cref="GenerateNewCredentialsAsync"/> runs as any provider's background refresh, including in
        /// the providers it uses as its source, such as the source credentials of <see cref="AssumeRoleAWSCredentials"/>.
        /// False for a refresh an application's call runs while it waits, and for work that outlives the source call. A
        /// source that would need the caller, such as <see cref="SSOAWSCredentials"/> needing an interactive sign-in,
        /// throws <see cref="CredentialRefreshDeferredException"/> instead.
        /// </summary>
        internal static bool IsBackgroundRefresh => _backgroundRefreshScope.Value?.Active == true;

        // Calls the source with IsBackgroundRefresh true in this flow until the call ends (see _backgroundRefreshScope).
        private async Task<CredentialsRefreshState> GenerateNewCredentialsInBackgroundAsync()
        {
            var scope = new BackgroundRefreshScope();
            _backgroundRefreshScope.Value = scope;
            try
            {
                return await GenerateNewCredentialsInFetchScopeAsync().ConfigureAwait(false);
            }
            finally
            {
                scope.Active = false;
            }
        }

        /// <summary>
        /// Calls the credential source with its starting reset generation recorded for this flow (see
        /// <see cref="WasResetDuringFetch"/>). Every path that calls the source goes through this or its async twin.
        /// </summary>
        private CredentialsRefreshState GenerateNewCredentialsInFetchScope()
        {
            var enclosing = _fetchResetGeneration.Value;
            _fetchResetGeneration.Value = Volatile.Read(ref _resetGeneration);
            try
            {
                return GenerateNewCredentials();
            }
            finally
            {
                _fetchResetGeneration.Value = enclosing;
            }
        }

        /// <inheritdoc cref="GenerateNewCredentialsInFetchScope"/>
        private async Task<CredentialsRefreshState> GenerateNewCredentialsInFetchScopeAsync()
        {
            // Set inside this async method so it flows into the awaited call but not back to the caller. Restoring the
            // enclosing value keeps a nested fetch from losing its own.
            var enclosing = _fetchResetGeneration.Value;
            _fetchResetGeneration.Value = Volatile.Read(ref _resetGeneration);
            try
            {
                return await GenerateNewCredentialsAsync().ConfigureAwait(false);
            }
            finally
            {
                _fetchResetGeneration.Value = enclosing;
            }
        }

        /// <summary>
        /// True when the cached credentials were reset from outside this fetch while it ran: an application calling
        /// <see cref="ClearCredentials"/>, including through <c>CognitoAWSCredentials.Clear</c> or <c>RemoveLogin</c>
        /// logging a user out. A provider whose fetch resolves state kept outside <see cref="currentState"/>, such as
        /// Cognito's identity ID and identity cache, <b>must</b> check this before writing that state back; otherwise
        /// it would restore the discarded session and the logout would not take effect.
        /// <para />
        /// False outside a fetch, and for a clear the fetch itself performs, so a provider that clears the cache from
        /// inside its own fetch when its identity changes still applies its own write-backs.
        /// </summary>
        protected bool WasResetDuringFetch
        {
            get
            {
                var startedAt = _fetchResetGeneration.Value;
                return startedAt.HasValue && startedAt.Value != Volatile.Read(ref _resetGeneration);
            }
        }

        // The CredentialRefreshDeferredException in e's chain, or null. The chain is walked because it can arrive
        // wrapped, by the STS client of AssumeRoleAWSCredentials or by a derived provider.
        private static CredentialRefreshDeferredException FindRefreshDeferral(Exception e)
        {
            foreach (var current in CredentialRefreshPolicy.EnumerateExceptions(e))
            {
                if (current is CredentialRefreshDeferredException deferral)
                    return deferral;
            }
            return null;
        }

        // Caller holds the semaphore. Records that the background refresh of state needs the caller, so no further
        // background refresh starts for it. No error is cached and no backoff is applied.
        private void DeferRefreshToCaller(CredentialsRefreshState state, Exception e)
        {
            if (state == null)
                return;
            // Not recorded for providers that do not opt in: as in earlier SDK versions, their next call in the window
            // starts another background refresh.
            if (UsesManagedRefreshLifecycle)
                Volatile.Write(ref _backgroundRefreshDeferredState, state);
            _logger.InfoFormat(
                "The background credential refresh stopped without refreshing the credentials: {0} " +
                "The credentials will be refreshed when a request for credentials finds them expired, at {1}.",
                e.Message,
                state.ExpirationUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture));
        }

        #endregion

        #region Private/protected credential update methods

        private void ValidateGeneratedCredentials(CredentialsRefreshState state)
        {
            // Before the already-expired check below, which would otherwise reject a missing expiration.
            if (TryFinalizeCredentialsWithoutExpiration(state))
                return;

            ThrowIfExpirationIsMissing(state);

            // Providers that do not opt in keep the earlier check, which accepts credentials that expire exactly now.
            var alreadyExpired = UsesManagedRefreshLifecycle
                ? IsExpired(state)
                : state?.IsExpiredWithin(TimeSpan.Zero) ?? true;
            if (alreadyExpired)
            {
                string errorMessage;
                if (state == null)
                {
                    errorMessage = "Unable to generate temporary credentials";
                }
                else
                {
                    errorMessage = string.Format(CultureInfo.InvariantCulture,
                        "The retrieved credentials have already expired: Now = {0}, Credentials expiration = {1}",
                        _timeProvider.CorrectedUtcNow, state.Expiration);
                }

                throw new AmazonClientException(errorMessage);
            }

            // RawExpiration and the advisory window are taken before the buffer is subtracted.
            state.CaptureRawExpiration();
            var advisoryWindow = ResolveAdvisoryWindow(state);
            state.ApplyExpirationBuffer(ExpirationBuffer);
            state.FinalizeWindows(advisoryWindow, _timeProvider);
        }

        /// <summary>
        /// Accepts a response without an expiration when <see cref="AcceptsCredentialsWithoutExpiration"/> is true.
        /// Returns false otherwise, including when the cached credentials have an expiration: the specification makes
        /// that a failed refresh, which the caller's error path produces. The expiration is left as it arrived, so the
        /// state reads as expired and the next request fetches again. <see cref="ExpirationBuffer"/> is not subtracted,
        /// because an expiration at <see cref="DateTime.MinValue"/> cannot absorb it, and the advisory window is zero.
        /// </summary>
        private bool TryFinalizeCredentialsWithoutExpiration(CredentialsRefreshState state)
        {
            if (!AcceptsCredentialsWithoutExpiration || !HasMissingExpiration(state))
                return false;

            // Per the specification, a response without an expiration is a failed refresh only when the cached
            // credentials were obtained with one. Decided from ObtainedWithoutExpiration, not from the expiration
            // Invalidate() set, so credentials obtained without one are still replaced after a rejection instead of
            // staying in use. A response returning the rejected key is a failed refresh; that check runs earlier.
            var cached = currentState;
            if (cached?.Credentials != null && !cached.ObtainedWithoutExpiration && !HasMissingExpiration(cached))
                return false;

            state.CaptureRawExpiration();
            state.FinalizeWindows(TimeSpan.Zero, _timeProvider);
            state.MarkObtainedWithoutExpiration();

            _logger.InfoFormat(
                "The credential source returned credentials without an expiration. The SDK will use them and resolve " +
                "credentials again on the next request for credentials, as it did before the credential refresh " +
                "lifecycle owned this provider.");
            return true;
        }

        /// <summary>
        /// The advisory window for a newly generated state: <see cref="PreemptExpiryTime"/> if set, otherwise the
        /// lifetime table (zero for providers that do not opt in). <see cref="CredentialsRefreshState.AdvisoryRefreshAt"/>
        /// is derived from the buffered <see cref="CredentialsRefreshState.Expiration"/>, so the table value has
        /// <see cref="ExpirationBuffer"/> subtracted (floored at zero) to fire at <c>RawExpiration - window</c>. A set
        /// value is used as is.
        /// </summary>
        private TimeSpan ResolveAdvisoryWindow(CredentialsRefreshState state)
        {
            var configured = Volatile.Read(ref _configuredPreemptExpiryTime);
            if (configured != null)
                return configured.Value;
            if (!UsesManagedRefreshLifecycle)
                return TimeSpan.Zero;

            var rawLifetime = state.RawExpiration - _timeProvider.CorrectedUtcNow;
            var window = CredentialRefreshPolicy.AdvisoryWindowForLifetime(rawLifetime) - ExpirationBuffer;
            return window < TimeSpan.Zero ? TimeSpan.Zero : window;
        }

        /// <summary>
        /// This property has been marked as Obsolete because it is no longer used for determining
        /// if credentials should be updated. The boolean ShouldUpdate property did not provide 
        /// enough information on whether credentials are expired or in the preempt expiry window.
        /// </summary>
        [Obsolete("Property is no longer used for determining if credentials should be updated.")]
        protected bool ShouldUpdate
        {
            get
            {
                return IsExpired(currentState);
            }
        }

        // The PreemptExpiryTime that was set, or zero: the window for providers that do not opt in.
        private TimeSpan ConfiguredPreemptExpiryTimeOrZero => Volatile.Read(ref _configuredPreemptExpiryTime)?.Value ?? TimeSpan.Zero;

        /// <summary>
        /// True when <paramref name="state"/> is null or its expiration is at or before now.
        /// </summary>
        private static bool IsExpired(CredentialsRefreshState state)
        {
            var isExpired = state?.IsStaleAsOfNow();
            return isExpired ?? true;
        }

        /// <summary>
        /// An expiration at or before this means the source did not report one: the <see cref="DateTime"/> default
        /// covers an omitted field (a container endpoint can be any local process), and the Unix epoch covers a missing
        /// value read as 0 (the SSO and Cognito service models mark the field optional). No real credentials expire
        /// this early.
        /// </summary>
        private static readonly DateTime MissingExpirationThreshold = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// True when <paramref name="state"/> has credentials but no reported expiration.
        /// </summary>
        private static bool HasMissingExpiration(CredentialsRefreshState state)
            => state?.Credentials != null && state.ExpirationUtc <= MissingExpirationThreshold;

        /// <summary>
        /// Raises an error naming the missing field when the source returned credentials without an expiration. Such a
        /// state cannot be cached: the refresh windows and the refresh backoff are computed from the expiration.
        /// </summary>
        private static void ThrowIfExpirationIsMissing(CredentialsRefreshState state)
        {
            if (!HasMissingExpiration(state))
                return;

            throw new AmazonClientException(
                "The credential source did not return an expiration for the credentials it returned. The SDK requires " +
                "an expiration to refresh credentials, because the refresh windows and the refresh backoff are " +
                "computed from it. Check that the credential source sets the Expiration field.");
        }

        private void LogCredentialsExpired(CredentialsRefreshState state)
        {
            if (state == null)
            {
                return;
            }

            _logger.InfoFormat(
                "Determined refreshing credentials should update. Expiration time: {0}, Current time: {1}",
                state.ExpirationUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture),
                _timeProvider.CorrectedUtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture)
            );
        }

        private void LogCredentialsPreemptExpiry(CredentialsRefreshState state)
        {
            if (state == null)
            {
                return;
            }

            // Providers that do not opt in use the current PreemptExpiryTime (see ClassifyState).
            var refreshAt = UsesManagedRefreshLifecycle
                ? state.AdvisoryRefreshAt
                : state.ExpirationUtc - ConfiguredPreemptExpiryTimeOrZero;
            _logger.InfoFormat(
                "Determined refreshing credentials are in window for preempt expiration. Advisory refresh time: {0}, Current time: {1}",
                refreshAt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture),
                _timeProvider.CorrectedUtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture)
            );
        }

        /// <summary>
        /// Returns the cached credentials during the refresh backoff, logging that at most once per backoff: every call
        /// made during the backoff comes here, and logging each one would flood the log.
        /// </summary>
        private ImmutableCredentials ServeCachedDuringRefreshBackoff(CredentialsRefreshState state, RefreshPhase phase)
        {
            var backoffCount = Volatile.Read(ref _refreshBackoffCount);
            var loggedCount = Volatile.Read(ref _refreshBackoffCountLogged);
            if (backoffCount != loggedCount
                && Interlocked.CompareExchange(ref _refreshBackoffCountLogged, backoffCount, loggedCount) == loggedCount)
            {
                _logger.WarnFormat(
                    "The credential refresh backoff is in effect, so the SDK is using the cached credentials until the refresh backoff ends. " +
                    "Phase: {0}, Credentials expiration: {1}, Current time: {2}. The next refresh attempt is allowed in {3} seconds. " +
                    "This message is logged once per refresh backoff.",
                    phase,
                    state.RawExpiration.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture),
                    _timeProvider.CorrectedUtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture),
                    SecondsUntilNextRefresh().ToString("F0", CultureInfo.InvariantCulture));
            }
            return state.Credentials;
        }

        /// <summary>
        /// Logs a recoverable refresh failure and when the next attempt is allowed. Must be called after
        /// <see cref="SetRefreshBackoff(int)"/>, so <see cref="SecondsUntilNextRefresh"/> reflects the new backoff. The
        /// message contains the source error, so it is passed as an argument rather than as the format string.
        /// </summary>
        private void LogRefreshBackoffArmed(Exception e)
        {
            _logger.Warn(e, "{0}", FormatRefreshFailureMessage(e, SecondsUntilNextRefresh()));
        }

        // A recoverable failure of an advisory or background refresh while the cached credentials are still valid.
        private void HandleRecoverableFailureOfValidCredentials(Exception e, int clearCount)
        {
            // Before the backoff is drawn, so a rejection recorded while this refresh held the lock shortens it.
            ExpireCachedCredentialsRejectedWhileRefreshing();
            SetRefreshBackoff(clearCount);
            LogRefreshBackoffArmed(e);
        }

        /// <summary>
        /// Seconds until <see cref="_nextRefreshAllowedAtTicks"/>, or 0 when no backoff is in effect.
        /// </summary>
        private double SecondsUntilNextRefresh()
        {
            var ticks = Interlocked.Read(ref _nextRefreshAllowedAtTicks);
            if (ticks == 0)
                return 0;
            var remaining = new DateTime(ticks, DateTimeKind.Utc) - _timeProvider.CorrectedUtcNow;
            return remaining > TimeSpan.Zero ? remaining.TotalSeconds : 0;
        }

        /// <summary>
        /// Builds the failed-refresh log line in the wording the credential refresh specification recommends. Internal so
        /// tests can check the format without capturing log output.
        /// </summary>
        internal static string FormatRefreshFailureMessage(Exception error, double secondsUntilRetry)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "Credential refresh failed: {0}. The SDK will continue using cached credentials. " +
                "A refresh of these credentials will be attempted again after {1:F0} seconds.",
                DescribeRefreshFailure(error), secondsUntilRetry);
        }

        /// <summary>
        /// The source's error text for the failed-refresh log line, which the credential refresh specification requires.
        /// <paramref name="error"/> can be a wrapper: the STS client of <see cref="AssumeRoleAWSCredentials"/> raises
        /// "Error calling AssumeRole for role &lt;arn&gt;" with the STS error as an inner exception. Not every log sink
        /// records the exception object (the <c>System.Diagnostics</c> sink that <c>Add-AWSLoggingListener</c> uses in
        /// AWS Tools for PowerShell does not), so the message carries the source's error, appended to keep the wrapper's
        /// context, such as the role or profile.
        /// </summary>
        internal static string DescribeRefreshFailure(Exception error)
        {
            if (error == null)
                return null;

            var source = FindCredentialSourceError(error);
            if (source == null || ReferenceEquals(source, error))
                return error.Message;

            var code = (source as AmazonServiceException)?.ErrorCode;
            var detail = string.IsNullOrEmpty(code)
                ? source.Message
                : code + ": " + source.Message;

            if (string.IsNullOrEmpty(detail))
                return error.Message;
            // Nothing to add when the wrapper already quotes the source's error.
            if (error.Message != null && error.Message.IndexOf(detail, StringComparison.Ordinal) >= 0)
                return error.Message;

            return error.Message + " (" + detail + ")";
        }

        // The exception in error's chain that carries the source's answer: the first service exception with an error
        // code, as in CredentialRefreshPolicy.IsNonRecoverableError (its inner exceptions only describe the
        // transport), otherwise the innermost exception (the source failed before it got an answer).
        private static Exception FindCredentialSourceError(Exception error)
        {
            Exception innermost = null;
            foreach (var current in CredentialRefreshPolicy.EnumerateExceptions(error))
            {
                // A service exception without a code is an SDK wrapper, such as the instance metadata providers'
                // "Unable to reach credentials server" around an HTTP 503 that IMDS did answer, so keep walking.
                if (current is AmazonServiceException service && !string.IsNullOrEmpty(service.ErrorCode))
                    return current;
                innermost = current;
            }
            return innermost;
        }

        #region Refresh backoff

        /// <summary>
        /// True while the refresh backoff is in effect; clears it once it has elapsed.
        /// </summary>
        private bool IsRefreshRateLimited()
        {
            var ticks = Interlocked.Read(ref _nextRefreshAllowedAtTicks);
            if (ticks == 0)
                return false;
            if (_timeProvider.CorrectedUtcNow.Ticks < ticks)
                return true;
            // Compare-and-swap: this can run without the lock, and a backoff applied meanwhile must not be erased.
            Interlocked.CompareExchange(ref _nextRefreshAllowedAtTicks, 0L, ticks);
            return false;
        }

        // The recoverable failure is now the most recent outcome, so this also clears the non-recoverable record.
        private void SetRefreshBackoff()
        {
            var until = _timeProvider.CorrectedUtcNow + RefreshBackoffGenerator();
            Interlocked.Exchange(ref _nextRefreshAllowedAtTicks, until.Ticks);
            Interlocked.Increment(ref _refreshBackoffCount);
            Volatile.Write(ref _lastRefreshFailedNonRecoverably, false);
        }

        // Applies the backoff unless ClearCredentials ran since the attempt read clearCount. Written before the count
        // is checked, with a full fence between, so a ClearCredentials the check misses clears it after the write.
        private void SetRefreshBackoff(int clearCount)
        {
            SetRefreshBackoff();
            if (ClearedSince(clearCount))
                ClearRefreshBackoff();
        }

        // True when ClearCredentials has run since clearCount was read.
        private bool ClearedSince(int clearCount) => Volatile.Read(ref _clearCount) != clearCount;

        private void ClearRefreshBackoff()
        {
            Interlocked.Exchange(ref _nextRefreshAllowedAtTicks, 0L);
        }

        #endregion

        #region Non-recoverable error classification and cache

        /// <summary>
        /// When overridden in a derived class, returns true if <paramref name="exception"/> means retrying the
        /// credential fetch cannot succeed without external action (an expired SSO or Login token, an STS
        /// AccessDenied, a rejected claim). For providers that use the credential refresh lifecycle (see
        /// <see cref="UsesManagedRefreshLifecycle"/>), such an error is raised immediately and again for the next 1 to 5
        /// seconds without contacting the credential source, with no refresh backoff or fallback to cached credentials.
        /// If it reaches this class wrapped in a plain <see cref="AmazonClientException"/>, it is raised as an
        /// <see cref="AmazonNonRecoverableCredentialsException"/> with the same message and inner exception; any other
        /// exception is raised unchanged. Other providers raise the exception unchanged and do not cache it.
        /// <para />
        /// The default implementation also inspects inner exceptions, because the STS client wraps both STS rejections
        /// and an <see cref="AmazonNonRecoverableCredentialsException"/> from an assume-role provider's source
        /// credentials in an <see cref="AmazonClientException"/>. It returns true for an
        /// <see cref="AmazonNonRecoverableCredentialsException"/>, or for an <see cref="AmazonServiceException"/> with
        /// one of these error codes: the STS codes <c>AccessDenied</c>, <c>IDPRejectedClaim</c>,
        /// <c>InvalidIdentityToken</c>, <c>MalformedPolicyDocument</c>, <c>PackedPolicyTooLarge</c> and
        /// <c>RegionDisabledException</c>; the SSO <c>UnauthorizedException</c>; and the Sign-In errors
        /// <c>TOKEN_EXPIRED</c>, <c>USER_CREDENTIALS_CHANGED</c> and <c>INSUFFICIENT_PERMISSIONS</c>. The first service
        /// exception in the chain that has an error code decides. Network errors, throttling, and other service errors
        /// are recoverable.
        /// <para />
        /// A failure to refresh an expired SSO token is non-recoverable only while this provider holds no unexpired
        /// credentials. While the role credentials the token minted are still valid, the failure is recoverable: the
        /// cached credentials keep being used and the refresh backoff applies.
        /// </summary>
        /// <param name="exception">The exception raised while retrieving credentials.</param>
        /// <returns>True if retrying the credential refresh cannot succeed without external action.</returns>
        protected virtual bool IsNonRecoverableError(Exception exception)
        {
            // The conditional SSO token case (see the summary): without it, one SSO OIDC throttle or 5xx would demand
            // reauthentication over credentials still good for another half hour. See
            // CredentialRefreshPolicy.MarkNonRecoverableWithoutValidCachedCredentials.
            if (HasUnexpiredCachedCredentials() &&
                CredentialRefreshPolicy.IsNonRecoverableWithoutValidCachedCredentials(exception))
                return false;

            return CredentialRefreshPolicy.IsNonRecoverableError(exception);
        }

        /// <summary>
        /// True when cached credentials have not reached <see cref="CredentialsRefreshState.RawExpiration"/> (not the
        /// buffered expiration): a service accepts them until then.
        /// </summary>
        private bool HasUnexpiredCachedCredentials()
        {
            var state = currentState;
            return state?.Credentials != null && _timeProvider.CorrectedUtcNow < state.RawExpiration;
        }

        private bool LastRefreshFailedNonRecoverably => Volatile.Read(ref _lastRefreshFailedNonRecoverably);

        /// <summary>
        /// Returns the cached non-recoverable error if it is still within its cache duration, otherwise null. An
        /// expired entry is removed. Safe to call without holding the semaphore.
        /// </summary>
        private CachedCredentialError GetLiveCachedError()
        {
            var cached = Volatile.Read(ref _cachedError);
            if (cached == null)
                return null;
            if (_timeProvider.CorrectedUtcNow < cached.CachedUntil)
                return cached;

            // Test-only seam (see _cachedErrorExpiryClearHookForTest). Null in production.
            var expiryHook = _cachedErrorExpiryClearHookForTest;
            if (expiryHook != null)
            {
                _cachedErrorExpiryClearHookForTest = null;
                expiryHook();
            }

            // Compare-and-swap: a refresh can cache a fresh error between the read above and this clear, and an
            // unconditional write would erase it, so the next call would contact the source instead of raising it.
            Interlocked.CompareExchange(ref _cachedError, null, cached);
            return null;
        }

        private void ThrowIfNonRecoverableErrorCached()
        {
            // Rethrows the capture taken when the error was cached (see CachedCredentialError).
            GetLiveCachedError()?.Error.Throw();
        }

        // Caches e unless ClearCredentials ran since the attempt read clearCount, with the same write-then-check
        // ordering as SetRefreshBackoff(int).
        private void CacheNonRecoverableError(Exception e, int clearCount)
        {
            var entry = new CachedCredentialError(e, _timeProvider.CorrectedUtcNow + NonRecoverableErrorCacheGenerator());
            Volatile.Write(ref _lastRefreshFailedNonRecoverably, true);
            Interlocked.Exchange(ref _cachedError, entry);
            if (ClearedSince(clearCount))
            {
                Volatile.Write(ref _lastRefreshFailedNonRecoverably, false);
                Interlocked.CompareExchange(ref _cachedError, null, entry);
            }
        }

        // Caches and returns the exception to raise for non-recoverable e (see AsNonRecoverableException).
        private Exception CacheNonRecoverableFailure(Exception e, int clearCount)
        {
            var raised = AsNonRecoverableException(e);
            CacheNonRecoverableError(raised, clearCount);
            return raised;
        }

        // For an on-demand refresh that failed with non-recoverable e: returns the exception to throw instead, or null
        // to rethrow e with "throw;", keeping its stack trace. Only providers that opt in cache it.
        private Exception OnNonRecoverableRefreshFailure(Exception e, int clearCount)
        {
            if (!UsesManagedRefreshLifecycle)
                return null;
            var raised = CacheNonRecoverableFailure(e, clearCount);
            return ReferenceEquals(raised, e) ? null : raised;
        }

        /// <summary>
        /// The exception to raise for the non-recoverable <paramref name="e"/>. A plain
        /// <see cref="AmazonClientException"/> wrapper, as the STS client adds, becomes an
        /// <see cref="AmazonNonRecoverableCredentialsException"/> with the same message and inner exception; it derives
        /// from <see cref="AmazonClientException"/>, so existing handlers still catch it. Any other exception is
        /// returned unchanged, so handlers for its type keep working, and marked (see
        /// <see cref="CredentialRefreshPolicy.MarkNonRecoverable"/>) so that a provider using these credentials as its
        /// source sees the classification through its client's wrapper.
        /// </summary>
        private static Exception AsNonRecoverableException(Exception e)
        {
            if (e.GetType() != typeof(AmazonClientException) || e.InnerException == null)
            {
                CredentialRefreshPolicy.MarkNonRecoverable(e);
                return e;
            }
            return new AmazonNonRecoverableCredentialsException(e.Message, e.InnerException);
        }

        #endregion

        #region Invalidate

        /// <summary>
        /// Whether the request pipeline calls <see cref="Invalidate"/> and retries the request when a service rejects
        /// these credentials with <c>ExpiredToken</c> or <c>ExpiredTokenException</c>. True only for providers that opt
        /// in to the refresh lifecycle (<see cref="UsesManagedRefreshLifecycle"/>).
        /// </summary>
        internal bool SupportsInvalidationOnAuthFailure => UsesManagedRefreshLifecycle;

        /// <summary>
        /// Marks the cached credentials as expired if they are the ones a service rejected, so the next call performs
        /// a mandatory refresh instead of returning them. The SDK calls this for providers that use the credential
        /// refresh lifecycle (see <see cref="UsesManagedRefreshLifecycle"/>) when a service rejects a request with
        /// <c>ExpiredToken</c> or <c>ExpiredTokenException</c>. If you call it yourself, pass the credentials that signed
        /// the rejected request, not ones obtained afterwards, so that already-refreshed credentials are not invalidated.
        /// <para />
        /// This is best effort and does not wait. If the refresh lock is held, for example by a refresh in progress, it
        /// records the rejected access key ID instead, so that refresh treats a response carrying that key as a failed
        /// refresh rather than a success. It does nothing if no credentials are cached, if the cached credentials have a
        /// different access key ID (only the access key ID is compared), if they are cleared or replaced while this call
        /// runs, or if this instance has been disposed. It does not clear or bypass the refresh backoff, so during a
        /// backoff the next call returns the same cached credentials, but it shortens a backoff drawn while the
        /// credentials still had lifetime left to the 60 to 90 seconds that expired credentials get. This
        /// implementation never throws.
        /// </summary>
        /// <param name="rejectedCredentials">The credentials that were used to sign the rejected request. A
        /// <c>null</c> value is ignored.</param>
        public virtual void Invalidate(ImmutableCredentials rejectedCredentials)
        {
            if (rejectedCredentials == null || _disposed)
                return;

            // Only try the lock: this runs on a request's error path, where the caller never asked to wait.
            bool acquired;
            try
            {
                acquired = _updateGeneratedCredentialsSemaphore.Wait(TimeSpan.Zero);
            }
            catch (ObjectDisposedException)
            {
                return; // disposed after the check above
            }
            if (!acquired)
            {
                // The lock holder can fail or return the same rejected credentials, so record the key for the refresh
                // to check before it publishes. Skip it if the cached credentials already carry a different key.
                var inFlight = currentState?.Credentials;
                if (inFlight == null ||
                    string.Equals(inFlight.AccessKey, rejectedCredentials.AccessKey, StringComparison.Ordinal))
                {
                    RecordInvalidatedAccessKeyId(rejectedCredentials.AccessKey);
                    _logger.InfoFormat(
                        "Credentials with access key ending {0} were rejected by the service while a credential refresh " +
                        "was in progress; a refresh that returns them again will be treated as a failed refresh.",
                        Redact(rejectedCredentials.AccessKey));
                }
                return;
            }

            try
            {
                var state = currentState;
                if (state?.Credentials == null)
                    return;

                // Ordinal: access key IDs are case-sensitive.
                if (!string.Equals(state.Credentials.AccessKey, rejectedCredentials.AccessKey, StringComparison.Ordinal))
                    return; // already refreshed -- nothing to do

                // A new state rather than a mutation (see WithExpiredAt). Compare-and-swap, because ClearCredentials and
                // subclasses write currentState without the lock, and cleared or replaced credentials must not come back
                // as an expired copy.
                var expired = state.WithExpiredAt(_timeProvider.CorrectedUtcNow);
                if (!ReferenceEquals(Interlocked.CompareExchange(ref currentState, expired, state), state))
                    return;
                // Recorded here too, so a refresh that returns these same credentials is a failed refresh (see
                // ThrowIfRefreshReturnedRejectedCredentials).
                RecordInvalidatedAccessKeyId(rejectedCredentials.AccessKey);
                ShortenRefreshBackoffAfterInvalidation();
                _logger.InfoFormat(
                    "Credentials with access key ending {0} were rejected by the service; marking them expired so the next call refreshes.",
                    Redact(rejectedCredentials.AccessKey));
            }
            finally
            {
                try
                {
                    _updateGeneratedCredentialsSemaphore.Release();
                }
                catch (ObjectDisposedException)
                {
                    // Dispose ran while this call held the lock; there is nothing left to release.
                }
            }
        }

        private static string Redact(string accessKey)
        {
            if (string.IsNullOrEmpty(accessKey) || accessKey.Length <= 4)
                return "****";
            return "****" + accessKey.Substring(accessKey.Length - 4);
        }

        /// <summary>
        /// Records <paramref name="accessKeyId"/> as rejected, keeping keys other calls recorded. A compare-and-swap
        /// loop rather than a lock, because <see cref="Invalidate"/> records keys while a refresh holds the lock.
        /// Nothing is recorded for providers that do not opt in: an application can still call the public
        /// <see cref="Invalidate"/> on them, and their refresh behavior must not change.
        /// </summary>
        private void RecordInvalidatedAccessKeyId(string accessKeyId)
        {
            if (string.IsNullOrEmpty(accessKeyId) || !UsesManagedRefreshLifecycle)
                return;

            while (true)
            {
                var current = Volatile.Read(ref _invalidatedAccessKeyIds);
                if (Array.IndexOf(current, accessKeyId) >= 0)
                    return; // already recorded; string equality is ordinal
                // Drop the oldest key when the bound is reached, so the newest rejection is always honored.
                var keep = Math.Min(current.Length, MaxInvalidatedAccessKeyIds - 1);
                var updated = new string[keep + 1];
                Array.Copy(current, current.Length - keep, updated, 0, keep);
                updated[keep] = accessKeyId;
                if (ReferenceEquals(Interlocked.CompareExchange(ref _invalidatedAccessKeyIds, updated, current), current))
                    return;
            }
        }

        /// <summary>
        /// True when <paramref name="accessKeyId"/> is one of the keys a service rejected and
        /// <see cref="Invalidate"/> recorded.
        /// </summary>
        private bool IsInvalidatedAccessKeyId(string accessKeyId)
            => !string.IsNullOrEmpty(accessKeyId)
               && Array.IndexOf(Volatile.Read(ref _invalidatedAccessKeyIds), accessKeyId) >= 0;

        // For DiscardCachedState; a successful refresh clears the keys in PublishRefreshSuccess.
        private void ClearInvalidatedAccessKeyIds() => Volatile.Write(ref _invalidatedAccessKeyIds, EmptyAccessKeyIds);

        /// <summary>
        /// Shortens a running refresh backoff when <see cref="Invalidate"/> expires the cached credentials: one drawn
        /// while they had lifetime left can last up to 10 minutes of signing with rejected credentials. Called after the
        /// expired state is published, so the redraw gives 60 to 90 seconds. Never lengthens or clears the backoff.
        /// </summary>
        private void ShortenRefreshBackoffAfterInvalidation()
        {
            var now = _timeProvider.CorrectedUtcNow;
            while (true)
            {
                var ticks = Interlocked.Read(ref _nextRefreshAllowedAtTicks);
                if (ticks == 0)
                    return; // no backoff in effect
                var allowedAt = new DateTime(ticks, DateTimeKind.Utc);
                if (allowedAt <= now + MaxBackoffAfterInvalidation)
                    return;
                var shortened = now + RefreshBackoffGenerator();
                // Never lengthen the backoff, whatever the generator returns (a test can substitute it).
                if (shortened >= allowedAt)
                    return;
                if (Interlocked.CompareExchange(ref _nextRefreshAllowedAtTicks, shortened.Ticks, ticks) == ticks)
                {
                    _logger.InfoFormat(
                        "The credential refresh backoff was shortened to {0} seconds because the cached credentials were rejected and are now expired.",
                        (shortened - now).TotalSeconds.ToString("F0", CultureInfo.InvariantCulture));
                    return;
                }
            }
        }

        // The longest backoff expired credentials can draw (see CredentialRefreshPolicy.NextRefreshBackoff).
        private static readonly TimeSpan MaxBackoffAfterInvalidation = TimeSpan.FromSeconds(90);

        /// <summary>
        /// Raises a recoverable refresh failure when <paramref name="newState"/> carries an access key ID that
        /// <see cref="Invalidate"/> recorded. The specification makes such a response a failed refresh: IMDS, container
        /// endpoints and the credential daemon return the same credentials until they rotate, and a success would clear
        /// the refresh backoff, so every rejected request would call the source again.
        /// </summary>
        private void ThrowIfRefreshReturnedRejectedCredentials(CredentialsRefreshState newState)
        {
            var accessKey = newState?.Credentials?.AccessKey;
            if (!IsInvalidatedAccessKeyId(accessKey))
                return;

            throw new AmazonClientException(string.Format(CultureInfo.InvariantCulture,
                "The credential refresh returned the credentials that the service rejected (access key ending {0}). " +
                "The credential source has not rotated them yet, so the SDK treats this as a failed refresh and keeps " +
                "using the cached credentials.",
                Redact(accessKey)));
        }

        /// <summary>
        /// Expires the cached credentials if <see cref="Invalidate"/> recorded their key while this refresh held the
        /// lock, which kept it from expiring them itself. Called on a recoverable failure before the backoff is drawn,
        /// so the backoff is 60 to 90 seconds. The recorded keys are kept for the next refresh.
        /// </summary>
        private void ExpireCachedCredentialsRejectedWhileRefreshing()
        {
            if (!UsesManagedRefreshLifecycle)
                return;
            var state = currentState;
            if (state?.Credentials == null || !IsInvalidatedAccessKeyId(state.Credentials.AccessKey))
                return;
            var now = _timeProvider.CorrectedUtcNow;
            // Credentials without an expiration are moved to now too, so the backoff is 60 to 90 seconds, not 60 to 600.
            if (state.ExpirationUtc <= now && !state.ObtainedWithoutExpiration && !HasMissingExpiration(state))
                return; // already expired; nothing to move

            // A new state rather than a mutation; see WithExpiredAt.
            Interlocked.CompareExchange(ref currentState, state.WithExpiredAt(now), state);
        }

        #endregion

        #region Success publication

        /// <summary>
        /// The single success path for every refresh, so the ordering is the same everywhere. All callers hold
        /// <see cref="_updateGeneratedCredentialsSemaphore"/>. The cached non-recoverable error is cleared even within
        /// its cache duration, so a stale error is not raised over fresh credentials, and before
        /// <see cref="currentState"/> is replaced, so a thread that reads the fresh state (an acquiring read of the
        /// volatile field) also sees the cleared error. Not gated by <see cref="UsesManagedRefreshLifecycle"/>:
        /// installing fresh credentials is right for every provider. <paramref name="rejectionChecked"/> is true when
        /// the caller ran <see cref="ThrowIfRefreshReturnedRejectedCredentials"/> on <paramref name="newState"/>.
        /// </summary>
        private void PublishRefreshSuccess(CredentialsRefreshState newState, bool rejectionChecked = false)
        {
            Volatile.Write(ref _cachedError, null);
            Volatile.Write(ref _lastRefreshFailedNonRecoverably, false);

            // Invalidate() records keys without the lock, so it can record this key after the check. Then keep it and
            // publish the credentials expired, as Invalidate() does when it gets the lock. One compare-and-swap, so a
            // ClearCredentials() that runs meanwhile is not undone.
            var accessKey = rejectionChecked ? newState.Credentials?.AccessKey : null;
            string[] recorded;
            bool rejected;
            do
            {
                recorded = Volatile.Read(ref _invalidatedAccessKeyIds);
                rejected = accessKey != null && Array.IndexOf(recorded, accessKey) >= 0;
            }
            while (!ReferenceEquals(Interlocked.CompareExchange(ref _invalidatedAccessKeyIds,
                rejected ? new[] { accessKey } : EmptyAccessKeyIds, recorded), recorded));
            if (rejected)
                newState = newState.WithExpiredAt(_timeProvider.CorrectedUtcNow);

            currentState = newState;
            ClearRefreshBackoff();
            Volatile.Write(ref _backgroundRefreshDeferredState, null);
        }

        // Test-only seams; each calls the production method.
        internal bool HasCachedErrorForTest => Volatile.Read(ref _cachedError) != null;
        internal void CacheNonRecoverableErrorForTest(Exception e) => CacheNonRecoverableError(e, Volatile.Read(ref _clearCount));
        internal void PublishRefreshSuccessForTest(CredentialsRefreshState newState) => PublishRefreshSuccess(newState);

        // Lets a test exercise the expiry clear without a full resolution, which would clear the cache first.
        internal void ThrowIfNonRecoverableErrorCachedForTest() => ThrowIfNonRecoverableErrorCached();

        // Test-only seam, null in production: fires once in GetLiveCachedError between observing an expired entry and
        // the compare-and-swap that clears it, so a test can cache a replacement in that window.
        internal Action _cachedErrorExpiryClearHookForTest;

        #endregion

        /// <summary>
        /// When overridden in a derived class, generates new credentials and new expiration date.
        /// 
        /// Called on first credentials request and when expiration date is in the past.
        /// </summary>
        /// <returns></returns>
        protected virtual CredentialsRefreshState GenerateNewCredentials()
        {
            throw new NotImplementedException();
        }

        /// <summary> 
        /// When overridden in a derived class, generates new credentials and new expiration date.
        /// 
        /// Called on first credentials request and when expiration date is in the past.
        /// </summary>
        /// <returns></returns>
        protected virtual Task<CredentialsRefreshState> GenerateNewCredentialsAsync()
        {
            return Task.Run(() => this.GenerateNewCredentials());
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            // Set first, so Invalidate stops using the semaphore; it also tolerates a Dispose that races past its check.
            _disposed = true;

            if (disposing)
            {
                _scheduledRefreshTimer?.Dispose();
                _updateGeneratedCredentialsSemaphore.Dispose();
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Clears currently-stored credentials, forcing the next GetCredentials call to generate new credentials.
        /// Also clears any cached non-recoverable error, refresh backoff and recorded credential rejection. A refresh
        /// already running when this is called that then fails does not cache its error or apply the refresh backoff.
        /// </summary>
        public virtual void ClearCredentials()
        {
            // Counted before anything is cleared: a refresh attempt that fails after this point either sees the new
            // count and records nothing, or recorded its failure before the fields below are cleared.
            Interlocked.Increment(ref _clearCount);
            // Only a reset from outside a fetch advances the generation: a provider clearing from inside its own fetch
            // is not discarding the session that fetch is for, so its write-backs still apply.
            if (_fetchResetGeneration.Value == null)
            {
                Interlocked.Increment(ref _resetGeneration);
            }
            DiscardCachedState();
        }

        /// <summary>
        /// Discards the cached credentials and all state derived from them, for a provider whose own identity changed
        /// while it was resolving credentials. Use this rather than <see cref="ClearCredentials"/> from inside a fetch:
        /// <see cref="ClearCredentials"/> records an application reset, which marks the in-flight attempt's outcome as
        /// belonging to discarded state. Here the attempt is resolving the <i>new</i> identity, so its result is current,
        /// including a non-recoverable error, which the credential refresh specification requires be cached and raised
        /// again for 1 to 5 seconds.
        /// </summary>
        protected void DiscardCachedStateForIdentityChange() => DiscardCachedState();

        private void DiscardCachedState()
        {
            currentState = null;
            Volatile.Write(ref _cachedError, null);
            Volatile.Write(ref _lastRefreshFailedNonRecoverably, false);
            ClearRefreshBackoff();
            Volatile.Write(ref _backgroundRefreshDeferredState, null);
            ClearInvalidatedAccessKeyIds();
        }

        /// <summary>
        /// Returns credentials that remain valid for at least <paramref name="minimumLifetime"/> when the credential
        /// provider can supply them, regenerating the current credentials if they would expire sooner. This lets callers
        /// such as the RDS and DSQL auth-token generators ensure the generated token stays valid for its full lifetime.
        /// If the regenerated credentials still expire within <paramref name="minimumLifetime"/> (for example, the
        /// requested lifetime exceeds the provider's maximum session duration), they are returned anyway and an
        /// informational message is logged. Exceptions thrown while regenerating the credentials propagate to the caller,
        /// except for the EC2 instance metadata providers (see below).
        /// <para />
        /// Except for those providers, this method is not limited by the refresh backoff and does not apply it: every
        /// call that finds the cached credentials too close to expiry contacts the credential source, and a failure is
        /// thrown rather than returning the cached credentials. A non-recoverable error is raised as
        /// <see cref="GetCredentials()"/> raises it, but is not cached. After
        /// <see cref="Invalidate(ImmutableCredentials)"/>, a response carrying the rejected access key ID is a failed
        /// refresh: the cached credentials are kept, the refresh backoff is applied, and an
        /// <see cref="AmazonClientException"/> is thrown.
        /// <para />
        /// The EC2 instance metadata providers, such as <see cref="InstanceProfileAWSCredentials"/>, ignore
        /// <paramref name="minimumLifetime"/>, because the instance metadata service returns the same credentials until
        /// it rotates them. For them this method behaves exactly as <see cref="GetCredentials()"/>, including its
        /// background refresh, refresh backoff and fallback to cached credentials when a refresh fails, so the result can
        /// expire within <paramref name="minimumLifetime"/>.
        /// </summary>
        public ImmutableCredentials GetCredentials(TimeSpan minimumLifetime)
        {
            if (minimumLifetime < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException("minimumLifetime", "minimumLifetime cannot be negative");

            if (!SupportsMinimumLifetimeRefresh)
                return GetCredentials();

            // Lock-free fast path, mirroring GetCredentials: most calls will find credentials
            // that already satisfy the minimum lifetime.
            var tempState = currentState;
            if (tempState != null && !tempState.IsExpiredWithin(minimumLifetime))
                return tempState.Credentials;

            _updateGeneratedCredentialsSemaphore.Wait();
            var clearCount = Volatile.Read(ref _clearCount);
            var returnedRejectedCredentials = false;
            try
            {
                // Re-check under the lock in case another thread refreshed first.
                tempState = currentState;
                if (tempState != null && !tempState.IsExpiredWithin(minimumLifetime))
                    return tempState.Credentials;

                var newState = GenerateNewCredentialsInFetchScope();
                returnedRejectedCredentials = ReturnsRejectedCredentials(newState);
                ThrowIfRefreshReturnedRejectedCredentials(newState);
                ValidateGeneratedCredentials(newState);
                LogCredentialsBelowMinimumLifetime(newState, minimumLifetime);

                // The background single-flight guard is left to the background refresh that set it.
                PublishRefreshSuccess(newState, rejectionChecked: true);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                // Passed on unchanged, not raised as a non-recoverable error; see FetchInitialCredentials.
                throw;
            }
            catch (Exception e) when (UsesManagedRefreshLifecycle && IsNonRecoverableError(e))
            {
                // Raised as the same exception type as on the other paths. Not cached: this method contacts the
                // credential source on every call that needs a refresh, as in earlier versions of the SDK.
                var raised = AsNonRecoverableException(e);
                if (ReferenceEquals(raised, e))
                    throw;
                throw raised;
            }
            catch (Exception) when (UsesManagedRefreshLifecycle)
            {
                OnRecoverableMinimumLifetimeRefreshFailure(returnedRejectedCredentials, clearCount);
                throw;
            }
            finally
            {
                _updateGeneratedCredentialsSemaphore.Release();
            }
        }

        /// <inheritdoc cref="GetCredentials(TimeSpan)"/>
        public async Task<ImmutableCredentials> GetCredentialsAsync(TimeSpan minimumLifetime)
        {
            if (minimumLifetime < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException("minimumLifetime", "minimumLifetime cannot be negative");

            if (!SupportsMinimumLifetimeRefresh)
                return await GetCredentialsAsync().ConfigureAwait(false);

            // Lock-free fast path, mirroring GetCredentialsAsync: most calls will find credentials
            // that already satisfy the minimum lifetime.
            var tempState = currentState;
            if (tempState != null && !tempState.IsExpiredWithin(minimumLifetime))
                return tempState.Credentials;

            await _updateGeneratedCredentialsSemaphore.WaitAsync().ConfigureAwait(false);
            var clearCount = Volatile.Read(ref _clearCount);
            var returnedRejectedCredentials = false;
            try
            {
                // Re-check under the lock in case another thread refreshed first.
                tempState = currentState;
                if (tempState != null && !tempState.IsExpiredWithin(minimumLifetime))
                    return tempState.Credentials;

                var newState = await GenerateNewCredentialsInFetchScopeAsync().ConfigureAwait(false);
                returnedRejectedCredentials = ReturnsRejectedCredentials(newState);
                ThrowIfRefreshReturnedRejectedCredentials(newState);
                ValidateGeneratedCredentials(newState);
                LogCredentialsBelowMinimumLifetime(newState, minimumLifetime);

                PublishRefreshSuccess(newState, rejectionChecked: true);
                return newState.Credentials;
            }
            catch (Exception e) when (FindRefreshDeferral(e) != null)
            {
                throw;
            }
            catch (Exception e) when (UsesManagedRefreshLifecycle && IsNonRecoverableError(e))
            {
                var raised = AsNonRecoverableException(e);
                if (ReferenceEquals(raised, e))
                    throw;
                throw raised;
            }
            catch (Exception) when (UsesManagedRefreshLifecycle)
            {
                OnRecoverableMinimumLifetimeRefreshFailure(returnedRejectedCredentials, clearCount);
                throw;
            }
            finally
            {
                _updateGeneratedCredentialsSemaphore.Release();
            }
        }

        /// <summary>
        /// Applies the rejected-credentials rules to a recoverable failure of <see cref="GetCredentials(TimeSpan)"/> or
        /// <see cref="GetCredentialsAsync(TimeSpan)"/>, which then rethrow it; caller holds the refresh lock. Only a
        /// response carrying a rejected key applies the backoff, so following rejected requests do not call the source
        /// again; other failures do not apply it on these overloads.
        /// </summary>
        private void OnRecoverableMinimumLifetimeRefreshFailure(bool returnedRejectedCredentials, int clearCount)
        {
            // Before the backoff is drawn, so the backoff is the one for credentials with no remaining lifetime.
            ExpireCachedCredentialsRejectedWhileRefreshing();
            if (returnedRejectedCredentials)
                SetRefreshBackoff(clearCount);
        }

        // True when newState carries an access key ID that Invalidate() recorded as rejected.
        private bool ReturnsRejectedCredentials(CredentialsRefreshState newState)
            => IsInvalidatedAccessKeyId(newState?.Credentials?.AccessKey);

        /// <summary>
        /// False for providers whose source cannot supply longer-lived credentials on request (the IMDS providers, since
        /// IMDS returns the same credentials until it rotates them). For them <see cref="GetCredentials(TimeSpan)"/> and
        /// <see cref="GetCredentialsAsync(TimeSpan)"/> behave exactly as <see cref="GetCredentials()"/> and
        /// <see cref="GetCredentialsAsync()"/>.
        /// </summary>
        internal virtual bool SupportsMinimumLifetimeRefresh => true;

        private void LogCredentialsBelowMinimumLifetime(CredentialsRefreshState state, TimeSpan minimumLifetime)
        {
            if (!state.IsExpiredWithin(minimumLifetime))
            {
                return;
            }

            _logger.InfoFormat(
                "Newly generated credentials expire at {0}, which does not satisfy the requested minimum lifetime of {1}. " +
                "This typically means the requested lifetime exceeds the credential provider's maximum session duration.",
                state.ExpirationUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK", CultureInfo.InvariantCulture),
                minimumLifetime
            );
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}