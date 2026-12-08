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
using Amazon.Runtime.Internal.Util;

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// Connects <see cref="RefreshingAWSCredentials.Invalidate(ImmutableCredentials)"/> to the request pipeline.
    /// When a service rejects a request with an invalid credential error code, the credentials that signed the
    /// request are marked expired, so the next attempt refreshes them instead of sending the rejected credentials
    /// again.
    /// <para />
    /// Called from <see cref="RetryHandler"/> rather than from <c>RetryPolicy.NotifyError</c>: the latter is public
    /// and virtual, so a customer override that does not call <c>base</c> would silently disable this behavior.
    /// <see cref="RetryHandler"/> observes every error.
    /// </summary>
    internal static class CredentialsInvalidation
    {
        /// <summary>
        /// Error codes that mean the service rejected the credentials themselves, so they must be refreshed before a
        /// retry: exactly <c>ExpiredToken</c> and <c>ExpiredTokenException</c> (the code JSON-protocol services such as
        /// DynamoDB and Lambda return), the invalid credential errors of the credential refresh specification, compared
        /// exactly (<see cref="StringComparer.Ordinal"/>) and whatever the HTTP status code. <c>InvalidToken</c> is not
        /// included: services return it for other tokens, such as Step Functions task tokens, not for expired
        /// credentials. Neither is <c>UnrecognizedClientException</c>, which means the credentials are not valid at all. <c>SignatureDoesNotMatch</c> is deliberately excluded: it
        /// almost always means clock skew or a malformed canonical request, and treating it as a bad access key would
        /// turn a signing bug into a credential-refresh loop.
        /// </summary>
        internal static readonly HashSet<string> InvalidatingErrorCodes =
            new HashSet<string>(StringComparer.Ordinal)
            {
                "ExpiredToken",
                "ExpiredTokenException",
            };

        /// <summary>
        /// If <paramref name="exception"/> is an invalid credential error (see <see cref="IsInvalidCredentialError"/>),
        /// marks the credentials that signed the request expired so the next <c>GetCredentials()</c> call, including
        /// the one made when a retry of this request is re-signed, goes through the mandatory refresh path. Never
        /// throws: invalidation is best effort and must not replace the service exception.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Invalidation is best effort; a failure is logged so the service exception reaches the retry logic and the caller unchanged.")]
        internal static void NotifyIfAuthFailure(IExecutionContext executionContext, Exception exception)
        {
            if (!TryGetRejectedCredentials(executionContext, exception, out var refreshingCredentials, out var used))
                return;

            try
            {
                // Invalidate() is conditional on the access key still matching; a concurrent refresh may have
                // already replaced the rejected credentials.
                refreshingCredentials.Invalidate(used);
            }
            catch (Exception e)
            {
                // Invalidate() is virtual, and the credentials may have been disposed while still in use.
                Logger.GetLogger(typeof(CredentialsInvalidation)).Error(e,
                    "Failed to invalidate credentials after the service returned {0}.",
                    ((AmazonServiceException)exception).ErrorCode);
            }
        }

        /// <summary>
        /// Returns <c>true</c> when <paramref name="exception"/> is a service exception with an invalid credential
        /// error code (<c>ExpiredToken</c>/<c>ExpiredTokenException</c>) that the operation does not model (see
        /// <see cref="IsModeledError"/>). Such an error is retryable whatever credentials signed the request: the
        /// retry is re-signed with credentials resolved again, and for credentials that support invalidation the
        /// pipeline has already marked the rejected ones expired, so the retry gets refreshed credentials.
        /// <para />
        /// The retry does not depend on the credential type. The Retry specification states its condition at the SDK
        /// level -- the SDK supports invalidation and resolves the identity for each attempt -- and the SDKs agreed to
        /// retry these errors for every credential type, bounded by the retry quota and the maximum attempts. For
        /// credentials that cannot be invalidated, such as static credentials, the retry is likely to be rejected
        /// again.
        /// </summary>
        internal static bool IsInvalidCredentialError(IExecutionContext executionContext, Exception exception)
        {
            return executionContext != null && IsUnmodeledInvalidCredentialError(exception);
        }

        // An invalid credential error code that the called operation does not model.
        private static bool IsUnmodeledInvalidCredentialError(Exception exception)
        {
            return exception is AmazonServiceException ase &&
                !string.IsNullOrEmpty(ase.ErrorCode) &&
                InvalidatingErrorCodes.Contains(ase.ErrorCode) &&
                !IsModeledError(ase);
        }

        /// <summary>
        /// Returns <c>true</c> when the operation that was called models the error. An operation's response
        /// unmarshaller creates a modeled exception class (which derives from the service's exception class) only for
        /// the errors that operation models, and creates the service's exception class, which derives directly from
        /// <see cref="AmazonServiceException"/>, for any other error. A few operations, such as STS <c>AssumeRole</c>,
        /// model <c>ExpiredTokenException</c> for an expired token in the request input, which refreshing the
        /// credentials cannot resolve, so a modeled error neither invalidates the credentials nor is retried for them.
        /// </summary>
        internal static bool IsModeledError(AmazonServiceException exception)
        {
            var type = exception.GetType();
            return type != typeof(AmazonServiceException) && type.BaseType != typeof(AmazonServiceException);
        }

        private static bool TryGetRejectedCredentials(IExecutionContext executionContext, Exception exception,
            out RefreshingAWSCredentials refreshingCredentials, out ImmutableCredentials used)
        {
            refreshingCredentials = null;
            used = null;

            if (executionContext == null || !IsUnmodeledInvalidCredentialError(exception))
                return false;

            var requestContext = executionContext.RequestContext;
            if (requestContext == null)
                return false;
            if (!(requestContext.Identity is RefreshingAWSCredentials credentials) || !credentials.SupportsInvalidationOnAuthFailure)
                return false;

            used = requestContext.ResolvedCredentials;
            if (used == null)
                return false;

            refreshingCredentials = credentials;
            return true;
        }
    }
}
