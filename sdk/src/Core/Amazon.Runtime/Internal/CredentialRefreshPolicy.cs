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

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// Policy helpers for the credential refresh lifecycle in <see cref="RefreshingAWSCredentials"/>: the
    /// advisory-window lifetime table, non-recoverable error classification, and jittered durations. They use no
    /// clock and no shared state other than per-thread random number generators, so every member here is directly
    /// unit-testable without constructing a credentials object.
    /// </summary>
    internal static class CredentialRefreshPolicy
    {
        #region Advisory window lifetime table

        internal static readonly TimeSpan ShortLifetimeThreshold = TimeSpan.FromMinutes(20);
        internal static readonly TimeSpan LongLifetimeThreshold = TimeSpan.FromMinutes(90);
        internal static readonly TimeSpan ShortAdvisoryWindow = TimeSpan.FromMinutes(5);
        internal static readonly TimeSpan MediumAdvisoryWindow = TimeSpan.FromMinutes(15);
        internal static readonly TimeSpan LongAdvisoryWindow = TimeSpan.FromMinutes(60);

        /// <summary>
        /// Advisory-window lifetime table: lifetime &lt;= 20 min -&gt; 5 min advisory window;
        /// 20 min &lt; lifetime &lt; 90 min -&gt; 15 min; lifetime &gt;= 90 min -&gt; 60 min.
        /// An unknown (zero or negative) lifetime is treated as short, which is the conservative
        /// choice: it schedules the advisory refresh later, never past expiry. Boundaries are
        /// pinned so they cannot drift: exactly 20 min -&gt; 5 min, exactly 90 min -&gt; 60 min.
        /// </summary>
        internal static TimeSpan AdvisoryWindowForLifetime(TimeSpan lifetime)
        {
            if (lifetime <= TimeSpan.Zero) return ShortAdvisoryWindow;
            if (lifetime <= ShortLifetimeThreshold) return ShortAdvisoryWindow;
            if (lifetime < LongLifetimeThreshold) return MediumAdvisoryWindow;
            return LongAdvisoryWindow;
        }

        #endregion

        #region Non-recoverable error classification

        /// <summary>
        /// Service error codes for which retrying the credential fetch cannot succeed without external action (the
        /// identity source rejected the request outright): the STS codes, keyed by wire error code; the SSO
        /// <c>UnauthorizedException</c>; and the Sign-In OAuth2 errors <c>TOKEN_EXPIRED</c>,
        /// <c>USER_CREDENTIALS_CHANGED</c> and <c>INSUFFICIENT_PERMISSIONS</c>. A Sign-In
        /// <c>AccessDeniedException</c> with any other error, including <c>AUTHCODE_EXPIRED</c>, is recoverable.
        /// Codes are compared exactly (<see cref="StringComparer.Ordinal"/>), because service error codes are
        /// case-sensitive identifiers.
        /// </summary>
        internal static readonly HashSet<string> NonRecoverableErrorCodes =
            new HashSet<string>(StringComparer.Ordinal)
            {
                // STS, keyed by wire error code.
                "AccessDenied",
                "IDPRejectedClaim",
                "InvalidIdentityToken",
                "MalformedPolicyDocument",
                "PackedPolicyTooLarge",
                // The wire code keeps the suffix (the awsQueryError code of RegionDisabledException).
                "RegionDisabledException",
                // SSO.
                "UnauthorizedException",
                // Sign-In: only these three AccessDeniedException OAuth2 errors. AUTHCODE_EXPIRED is recoverable.
                "TOKEN_EXPIRED",
                "USER_CREDENTIALS_CHANGED",
                "INSUFFICIENT_PERMISSIONS",
            };

        /// <summary>
        /// The maximum number of exceptions that <see cref="IsNonRecoverableError"/> inspects. Credential providers
        /// wrap the source error only a few levels deep (the STS client wraps the service error in an
        /// <see cref="AmazonClientException"/>, and each assume-role hop over a source profile adds one more wrapper),
        /// so the bound only guards against a pathological chain. It counts exceptions rather than chain depth,
        /// because <see cref="AggregateException"/> makes the walk a tree (see <see cref="EnumerateExceptions"/>).
        /// </summary>
        internal const int MaxInnerExceptionDepth = 32;

        /// <summary>
        /// Key under which <see cref="MarkNonRecoverable"/> records, in <see cref="Exception.Data"/>, that a provider
        /// classified an exception as non-recoverable through its own
        /// <c>RefreshingAWSCredentials.IsNonRecoverableError</c> override.
        /// </summary>
        private const string NonRecoverableMarkerKey = "Amazon.Runtime.NonRecoverableCredentialsError";

        /// <summary>
        /// Key under which <see cref="MarkNonRecoverableWithoutValidCachedCredentials"/> records, in
        /// <see cref="Exception.Data"/>, that a failure is non-recoverable only while the provider holds no valid
        /// cached credentials. The credential refresh specification classifies an expired SSO token that could not be
        /// refreshed this way: while the role credentials the token minted are still valid they still authorize
        /// requests, so the failure is recoverable and the SDK keeps using them. Only
        /// <c>RefreshingAWSCredentials</c> holds those credentials, so only it can evaluate the condition.
        /// </summary>
        private const string ConditionalMarkerKey =
            "Amazon.Runtime.NonRecoverableCredentialsErrorWithoutValidCachedCredentials";

        /// <summary>
        /// Records on <paramref name="exception"/> that a provider classified it as non-recoverable, so that a
        /// provider which uses those credentials as its source reaches the same verdict. The base classifier knows
        /// only <see cref="AmazonNonRecoverableCredentialsException"/> and <see cref="NonRecoverableErrorCodes"/>, so
        /// without this a provider-specific classification (for example Cognito's <c>NotAuthorizedException</c>) is
        /// recoverable as soon as the provider's client wraps it. The exception's own type is left unchanged, so
        /// handlers that catch it by type keep working.
        /// </summary>
        internal static void MarkNonRecoverable(Exception exception) => Mark(exception, NonRecoverableMarkerKey);

        /// <summary>
        /// Records on <paramref name="exception"/> that it is non-recoverable only while no valid credentials are
        /// cached. The credential refresh specification applies this to an expired SSO token that could not be
        /// refreshed, whether the refresh attempt failed or the token lacks the metadata needed to refresh it: it is
        /// non-recoverable when there are no cached role credentials or they have expired, and recoverable while they
        /// are still valid, because they still authorize requests. The exception's own type is left unchanged, so
        /// callers of the token manager that are not on the refresh lifecycle behave exactly as before.
        /// </summary>
        internal static void MarkNonRecoverableWithoutValidCachedCredentials(Exception exception)
            => Mark(exception, ConditionalMarkerKey);

        /// <summary>
        /// True when <paramref name="exception"/>, or an exception it wraps, carries the marker that
        /// <see cref="MarkNonRecoverableWithoutValidCachedCredentials"/> records. The chain is walked for the same
        /// reason <see cref="IsNonRecoverableError"/> walks it: the failure reaches the refresh lifecycle wrapped.
        /// </summary>
        internal static bool IsNonRecoverableWithoutValidCachedCredentials(Exception exception)
        {
            foreach (var current in EnumerateExceptions(exception))
            {
                if (IsMarked(current, ConditionalMarkerKey))
                    return true;
            }
            return false;
        }

        private static void Mark(Exception exception, string key)
        {
            // Data is read/write on every exception the SDK raises, but a custom exception can override it to null.
            var data = exception?.Data;
            if (data == null || data.IsReadOnly)
                return;
            data[key] = true;
        }

        private static bool IsMarked(Exception exception, string key)
        {
            var data = exception?.Data;
            return data != null && data.Contains(key);
        }

        private static bool IsMarkedNonRecoverable(Exception exception) => IsMarked(exception, NonRecoverableMarkerKey);

        /// <summary>
        /// Walks <paramref name="exception"/> and the exceptions it wraps, breadth first, stopping after
        /// <see cref="MaxInnerExceptionDepth"/> exceptions. Every <see cref="AggregateException.InnerExceptions"/>
        /// entry is walked, not only <see cref="Exception.InnerException"/> (which is just the first of them), so a
        /// failure recorded in a later slot of an aggregate is inspected too. Breadth first keeps the outermost
        /// exceptions first, which is what the "first service exception with an error code decides" rule needs.
        /// </summary>
        internal static IEnumerable<Exception> EnumerateExceptions(Exception exception)
        {
            if (exception == null)
                yield break;

            var queue = new Queue<Exception>();
            queue.Enqueue(exception);
            for (var seen = 0; queue.Count > 0 && seen < MaxInnerExceptionDepth; seen++)
            {
                var current = queue.Dequeue();
                yield return current;

                if (current is AggregateException aggregate)
                {
                    foreach (var inner in aggregate.InnerExceptions)
                    {
                        if (inner != null)
                            queue.Enqueue(inner);
                    }
                }
                else if (current.InnerException != null)
                {
                    queue.Enqueue(current.InnerException);
                }
            }
        }

        /// <summary>
        /// Returns true when <paramref name="exception"/>, or an exception in its inner-exception chain, means the
        /// credential refresh cannot succeed without external action: an
        /// <see cref="AmazonNonRecoverableCredentialsException"/>, or an <see cref="AmazonServiceException"/> whose
        /// error code is in <see cref="NonRecoverableErrorCodes"/>. For a service exception that carries a
        /// credential-refresh discriminator (<see cref="ICredentialRefreshErrorCode"/>) the discriminator is used
        /// in place of <see cref="AmazonServiceException.ErrorCode"/>.
        /// <para />
        /// The chain is walked because the STS client wraps the service error in an
        /// <see cref="AmazonClientException"/>, and wraps an error raised by the source credentials of an
        /// assume-role provider the same way. An <see cref="AmazonNonRecoverableCredentialsException"/> anywhere in
        /// the walk decides, because the SDK raises that type only when it already knows the refresh cannot succeed.
        /// Otherwise the walk stops at the first service exception that carries an error code: that exception is the
        /// credential source's own answer, and its inner exceptions only describe the transport. Transport failures
        /// (for example <see cref="System.IO.IOException"/>, HttpRequestException or WebException) and service errors
        /// with other codes (throttling, 5xx) are recoverable.
        /// </summary>
        internal static bool IsNonRecoverableError(Exception exception)
        {
            // The explicit marker wins wherever it sits, so a coded recoverable wrapper (or a sibling in an
            // AggregateException) cannot swallow a failure the SDK has already classified.
            foreach (var current in EnumerateExceptions(exception))
            {
                if (current is AmazonNonRecoverableCredentialsException || IsMarkedNonRecoverable(current))
                    return true;
            }

            foreach (var current in EnumerateExceptions(exception))
            {
                if (current is AmazonServiceException serviceException)
                {
                    var code = (current as ICredentialRefreshErrorCode)?.EffectiveRefreshErrorCode;
                    if (string.IsNullOrEmpty(code))
                        code = serviceException.ErrorCode;
                    if (!string.IsNullOrEmpty(code))
                        return NonRecoverableErrorCodes.Contains(code);
                }
            }

            return false;
        }

        /// <summary>
        /// Error code of the Sign-In <c>ValidationException</c>, which <c>CreateOAuth2Token</c> returns when it rejects
        /// the refresh token ("The provided authorization grant is invalid, expired, revoked, or malformed"). It is not
        /// in <see cref="NonRecoverableErrorCodes"/>, because other services use the same code for errors that are not
        /// about credentials; <see cref="IsNonRecoverableSigninRefreshError"/> applies it to the Sign-In refresh only.
        /// </summary>
        internal const string SigninValidationExceptionCode = "ValidationException";

        /// <summary>
        /// Returns true when the Sign-In refresh of a Login token failed with an error that retrying cannot resolve: an
        /// error that <see cref="IsNonRecoverableError"/> classifies as non-recoverable, or a Sign-In
        /// <c>ValidationException</c>. As in <see cref="IsNonRecoverableError"/>, the first service exception in the
        /// inner-exception chain that has an error code decides.
        /// </summary>
        internal static bool IsNonRecoverableSigninRefreshError(Exception exception)
        {
            if (IsNonRecoverableError(exception))
                return true;

            foreach (var current in EnumerateExceptions(exception))
            {
                if (current is AmazonServiceException serviceException && !string.IsNullOrEmpty(serviceException.ErrorCode))
                    return string.Equals(serviceException.ErrorCode, SigninValidationExceptionCode, StringComparison.Ordinal);
            }

            return false;
        }

        #endregion

        #region Jitter

        // A shared System.Random is not safe for concurrent Next() on .NET Framework -- it can
        // return zeros, collapsing the jitter to a constant and reintroducing the thundering herd
        // the jitter exists to prevent. Use a per-thread instance instead.
        private static int _seedCounter = Environment.TickCount;
        private static readonly ThreadLocal<Random> _random =
            new ThreadLocal<Random>(() => new Random(Interlocked.Increment(ref _seedCounter)));

        /// <summary>
        /// Refresh backoff for cached credentials with <paramref name="remainingLifetime"/> left: uniform random in
        /// [60s, upper], where upper is half the remaining lifetime, kept between 90s and 600s. Credentials close to
        /// expiring are therefore retried sooner, and a failed refresh does not outlast short-lived credentials.
        /// </summary>
        internal static TimeSpan NextRefreshBackoff(TimeSpan remainingLifetime)
        {
            var remainingSeconds = Math.Max(0.0, remainingLifetime.TotalSeconds);
            var upperSeconds = Math.Max(90.0, Math.Min(remainingSeconds / 2.0, 600.0));
            return TimeSpan.FromSeconds(60.0 + _random.Value.NextDouble() * (upperSeconds - 60.0));
        }

        /// <summary>Uniform random cache duration in [1s, 5s] for a non-recoverable error.</summary>
        internal static TimeSpan NextNonRecoverableErrorCacheDuration()
            => TimeSpan.FromSeconds(1.0 + _random.Value.NextDouble() * 4.0);

        /// <summary>
        /// Uniform random lifetime in [5 min, 10 min] for an EC2 instance metadata response that carries no
        /// expiration. The credential refresh specification keeps each provider's existing behavior for such a
        /// response on the initial fetch, and this is the window the EC2 instance metadata providers used before
        /// that lifecycle existed: the credentials are returned and refreshed again shortly after. Jittered so that
        /// instances that start together do not all re-fetch at the same moment.
        /// </summary>
        internal static TimeSpan NextMissingExpirationWindow()
            => TimeSpan.FromMinutes(5.0 + _random.Value.NextDouble() * 5.0);

        #endregion
    }
}
