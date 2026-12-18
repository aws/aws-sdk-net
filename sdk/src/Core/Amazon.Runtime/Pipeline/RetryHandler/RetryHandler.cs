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

using Amazon.Runtime.Internal.UserAgent;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Telemetry;
using Amazon.Runtime.Telemetry.Metrics;
using Amazon.Util;
using System;
using System.Net;

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// The retry handler has the generic logic for retrying requests.
    /// It uses a retry policy which specifies when 
    /// a retry should be performed.
    /// </summary>
    public class RetryHandler : PipelineHandler
    {
        private ILogger _logger;

        /// <summary>
        /// The logger used to log messages.
        /// </summary>
        public override ILogger Logger
        {
            get { return _logger; }
            set
            {
                _logger = value;
                this.RetryPolicy.Logger = value;
            }
        }

        /// <summary>
        /// The retry policy which specifies when 
        /// a retry should be performed.
        /// </summary>
        public RetryPolicy RetryPolicy { get; private set; }

        /// <summary>
        /// Constructor which takes in a retry policy.
        /// </summary>
        /// <param name="retryPolicy">Retry Policy</param>
        public RetryHandler(RetryPolicy retryPolicy)
        {
            this.RetryPolicy = retryPolicy;
        }

        /// <summary>
        /// Invokes the inner handler and performs a retry, if required as per the
        /// retry policy.
        /// </summary>
        /// <param name="executionContext">The execution context which contains both the
        /// requests and response context.</param>
        public override void InvokeSync(IExecutionContext executionContext)
        {
            var requestContext = executionContext.RequestContext;
            switch (requestContext.ClientConfig.RetryMode)
            {
                case RequestRetryMode.Standard:
                    requestContext.UserAgentDetails.AddFeature(UserAgentFeatureId.RETRY_MODE_STANDARD);
                    break;
                case RequestRetryMode.Adaptive:
                    requestContext.UserAgentDetails.AddFeature(UserAgentFeatureId.RETRY_MODE_ADAPTIVE);
                    break;
            }

            bool shouldRetry = false;
            int staleConnectionRetries = 0;
            int maxStaleConnectionRetries = requestContext.ClientConfig.MaxStaleConnectionRetries;
            
            this.RetryPolicy.ObtainSendToken(executionContext, null);
            do
            {
                try
                {
                    SetRetryHeaders(requestContext);
                    base.InvokeSync(executionContext);
                    this.RetryPolicy.NotifySuccess(executionContext);
                    return;
                }
                catch (Exception exception)
                {
                    // Check for stale connection retry first
                    if (ShouldRetryForStaleConnection(exception, executionContext, 
                        staleConnectionRetries, maxStaleConnectionRetries))
                    {
                        staleConnectionRetries++;
                        PrepareForRetry(requestContext);
                        shouldRetry = true;
                        // No backoff delay for stale connections - immediate retry.
                        // We assume these socket errors (ConnectionReset, Shutdown, ConnectionAborted) indicate
                        // client-side idle connection pool issues, not server overload. The retry uses a fresh
                        // connection and doesn't contribute to server load since the original request never
                        // reached the server.
                        // Don't increment requestContext.Retries - this is a "free" retry
                        continue;
                    }
                    
                    // Notify the retry policy of the error so it can update its rate limiting
                    // state (e.g. adaptive retry token bucket). This must be called for every
                    // error, regardless of whether the request will be retried, to ensure the
                    // client send rate is adjusted even when retries are disabled.
                    this.RetryPolicy.NotifyError(executionContext, exception);

                    // If the service rejected the signing credentials (ExpiredToken/ExpiredTokenException), invalidate them
                    // so that a retry is signed with refreshed credentials. This runs whether or not a retry follows.
                    CredentialsInvalidation.NotifyIfAuthFailure(executionContext, exception);

                    // Standard retry logic
                    shouldRetry = this.RetryPolicy.Retry(executionContext, exception);
                    if (!shouldRetry)
                    {
                        // Long-polling operations must always back off when the error is
                        // retryable and retry quota is exhausted (but NOT when max attempts is reached).
                        // The RetryLimitReached check distinguishes quota exhaustion from max attempts.
                        if (IsLongPollingOperation(executionContext)
                            && requestContext.IsLastExceptionRetryable
                            && !this.RetryPolicy.RetryLimitReached(executionContext))
                        {
                            // Temporarily increment Retries so the backoff formula computes the
                            // delay for the correct attempt index (i=1 for first failure), then
                            // restore the original value so LogForError reports accurately.
                            requestContext.Retries++;
                            this.RetryPolicy.WaitBeforeRetry(executionContext);
                            requestContext.Retries--;
                        }

                        LogForError(requestContext, exception);
                        throw;
                    }
                    else
                    {
                        requestContext.Retries++;
                        requestContext.Metrics.SetCounter(Metric.AttemptCount, requestContext.Retries);
                        MetricsUtilities.AddMonotonicCounterValue(requestContext, TelemetryConstants.CallAttemptsMetricName, TelemetryConstants.AttemptUnitName);

                        LogForRetry(requestContext, exception);
                    }

                    this.RetryPolicy.ObtainSendToken(executionContext, exception);
                }

                PrepareForRetry(requestContext);

                using (requestContext.Metrics.StartEvent(Metric.RetryPauseTime))
                    this.RetryPolicy.WaitBeforeRetry(executionContext);

            } while (shouldRetry);
        }

        /// <summary>
        /// Invokes the inner handler and performs a retry, if required as per the
        /// retry policy.
        /// </summary>
        /// <typeparam name="T">The response type for the current request.</typeparam>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public override async System.Threading.Tasks.Task<T> InvokeAsync<T>(IExecutionContext executionContext)
        {
            var requestContext = executionContext.RequestContext;
            switch (requestContext.ClientConfig.RetryMode)
            {
                case RequestRetryMode.Standard:
                    requestContext.UserAgentDetails.AddFeature(UserAgentFeatureId.RETRY_MODE_STANDARD);
                    break;
                case RequestRetryMode.Adaptive:
                    requestContext.UserAgentDetails.AddFeature(UserAgentFeatureId.RETRY_MODE_ADAPTIVE);
                    break;
            }

            bool shouldRetry = false;
            int staleConnectionRetries = 0;
            int maxStaleConnectionRetries = requestContext.ClientConfig.MaxStaleConnectionRetries;
            
            await this.RetryPolicy.ObtainSendTokenAsync(executionContext, null).ConfigureAwait(false);

            do
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo capturedException = null;

                try
                {
                    SetRetryHeaders(requestContext);
                    T result = await base.InvokeAsync<T>(executionContext).ConfigureAwait(false);
                    this.RetryPolicy.NotifySuccess(executionContext);
                    return result;
                }
                catch (Exception e)
                {
                    capturedException = System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e);
                }

                if (capturedException != null)
                {
                    // Check for stale connection retry first
                    if (ShouldRetryForStaleConnection(capturedException.SourceException, executionContext, 
                        staleConnectionRetries, maxStaleConnectionRetries))
                    {
                        staleConnectionRetries++;
                        PrepareForRetry(requestContext);
                        shouldRetry = true;
                        // No backoff delay for stale connections - immediate retry.
                        // We assume these socket errors (ConnectionReset, Shutdown, ConnectionAborted) indicate
                        // client-side idle connection pool issues, not server overload. The retry uses a fresh
                        // connection and doesn't contribute to server load since the original request never
                        // reached the server.
                        // Don't increment requestContext.Retries - this is a "free" retry
                        continue;
                    }
                    
                    // Notify the retry policy of the error so it can update its rate limiting
                    // state (e.g. adaptive retry token bucket). This must be called for every
                    // error, regardless of whether the request will be retried, to ensure the
                    // client send rate is adjusted even when retries are disabled.
                    this.RetryPolicy.NotifyError(executionContext, capturedException.SourceException);

                    // If the service rejected the signing credentials (ExpiredToken/ExpiredTokenException), invalidate them
                    // so that a retry is signed with refreshed credentials. This runs whether or not a retry follows.
                    CredentialsInvalidation.NotifyIfAuthFailure(executionContext, capturedException.SourceException);

                    // Standard retry logic
                    shouldRetry = await this.RetryPolicy.RetryAsync(executionContext, capturedException.SourceException).ConfigureAwait(false);
                    if (!shouldRetry)
                    {
                        // Long-polling operations must always back off when the error is
                        // retryable and retry quota is exhausted (but NOT when max attempts is reached).
                        // The RetryLimitReached check distinguishes quota exhaustion from max attempts.
                        if (IsLongPollingOperation(executionContext)
                            && requestContext.IsLastExceptionRetryable
                            && !this.RetryPolicy.RetryLimitReached(executionContext))
                        {
                            // Temporarily increment Retries so the backoff formula computes the
                            // delay for the correct attempt index (i=1 for first failure), then
                            // restore the original value so LogForError reports accurately.
                            requestContext.Retries++;
                            await RetryPolicy.WaitBeforeRetryAsync(executionContext).ConfigureAwait(false);
                            requestContext.Retries--;
                        }

                        LogForError(requestContext, capturedException.SourceException);
                        capturedException.Throw();
                    }
                    else
                    {
                        requestContext.Retries++;
                        requestContext.Metrics.SetCounter(Metric.AttemptCount, requestContext.Retries);
                        MetricsUtilities.AddMonotonicCounterValue(requestContext, TelemetryConstants.CallAttemptsMetricName, TelemetryConstants.AttemptUnitName);

                        LogForRetry(requestContext, capturedException.SourceException);
                    }

                    await this.RetryPolicy.ObtainSendTokenAsync(executionContext, capturedException.SourceException).ConfigureAwait(false);
                }

                PrepareForRetry(requestContext);

                using (requestContext.Metrics.StartEvent(Metric.RetryPauseTime))
                    await RetryPolicy.WaitBeforeRetryAsync(executionContext).ConfigureAwait(false);

            } while (shouldRetry);
            throw new AmazonClientException("Neither a response was returned nor an exception was thrown in the Runtime RetryHandler.");
        }

        /// <summary>
        /// Prepares the request for retry.
        /// </summary>
        /// <param name="requestContext">Request context containing the state of the request.</param>
        internal static void PrepareForRetry(IRequestContext requestContext)
        {
            if (requestContext.Request.ContentStream != null &&
                requestContext.Request.OriginalStreamPosition >= 0)
            {
                var originalStream = requestContext.Request.ContentStream;
                var seekableStream = originalStream;

                // If the stream is wrapped in a CompressionWrapperStream, reset the CompressionWrapperStream
                var compressionWrapperStream = originalStream as CompressionWrapperStream;
                if (compressionWrapperStream != null)
                {
                    compressionWrapperStream.Reset();
                    seekableStream = compressionWrapperStream.GetSeekableBaseStream();
                }

                // If the stream is wrapped in a HashStream, reset the HashStream
                var hashStream = originalStream as HashStream;
                if (hashStream != null)
                {
                    hashStream.Reset();
                    seekableStream = hashStream.GetSeekableBaseStream();
                }
                seekableStream.Position = requestContext.Request.OriginalStreamPosition;
            }
        }

        private void LogForRetry(IRequestContext requestContext, Exception exception)
        {
#if !NETSTANDARD
            var webException = exception as WebException;
            if (webException != null)
            {
                Logger.InfoFormat("WebException ({1}) making request {2} to {3}. Attempting retry {4} of {5}.",
                          webException.Status,
                          requestContext.RequestName,
                          requestContext.Request.GetEndpointString(),
                          requestContext.Retries,
                          this.RetryPolicy.MaxRetries);
            }
            else
            {
#endif
                Logger.InfoFormat("{0} making request {1} to {2}. Attempting retry {3} of {4}.",
                              exception.GetType().Name,
                              requestContext.RequestName,
                              requestContext.Request.GetEndpointString(),
                              requestContext.Retries,
                              this.RetryPolicy.MaxRetries);
#if !NETSTANDARD
            }
#endif
        }

        private void LogForError(IRequestContext requestContext, Exception exception)
        {
            Logger.Error(exception, "{0} making request {1} to {2}. Attempt {3}.",
                          exception.GetType().Name,
                          requestContext.RequestName,
                          requestContext.Request.GetEndpointString(),
                          requestContext.Retries + 1);
        }

        /// <summary>
        /// Checks if exception is a stale connection error that should be retried.
        /// Logs the decision and returns true if it qualifies for a stale connection retry.
        /// </summary>
        /// <param name="exception">The exception to evaluate</param>
        /// <param name="executionContext">The execution context</param>
        /// <param name="staleConnectionRetries">Current count of stale connection retries</param>
        /// <param name="maxStaleConnectionRetries">Maximum allowed stale connection retries</param>
        /// <returns>True if this should be retried as a stale connection error</returns>
        private bool ShouldRetryForStaleConnection(
            Exception exception,
            IExecutionContext executionContext,
            int staleConnectionRetries,
            int maxStaleConnectionRetries)
        {
            var requestContext = executionContext.RequestContext;
            var isStaleConnectionError = this.RetryPolicy.IsStaleConnectionError(exception);
            var canRetry = this.RetryPolicy.CanRetry(executionContext);
            
            Logger.DebugFormat(
                "Retry check: IsStaleConnectionError={0}, CanRetry={1}, staleConnectionRetries={2}, maxStaleConnectionRetries={3}, IsRequestStreamRewindable={4}",
                isStaleConnectionError,
                canRetry,
                staleConnectionRetries,
                maxStaleConnectionRetries,
                requestContext.Request.IsRequestStreamRewindable());
            
            if (isStaleConnectionError && 
                staleConnectionRetries < maxStaleConnectionRetries &&
                canRetry)
            {
                Logger.DebugFormat(
                    "Detected stale pooled connection error ({0}). Automatic retry {1} of {2} for request {3}",
                    exception.GetType().Name,
                    staleConnectionRetries + 1,
                    requestContext.ClientConfig.MaxStaleConnectionRetries,
                    requestContext.RequestName);
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// Determines if the current operation is a long-polling operation that should always back off
        /// when retryable, even if retry quota is exhausted. This applies only to StandardRetryPolicy
        /// and its subclasses. Other RetryPolicy implementations do not get the extra back-off.
        /// </summary>
        private bool IsLongPollingOperation(IExecutionContext executionContext)
        {
            if (!(this.RetryPolicy is StandardRetryPolicy)) return false;

            // TODO: Check longPoll trait from model when available in C2J models.
            // Until the trait is available, use hard-coded service/operation combinations.
            var serviceId = executionContext.RequestContext.ClientConfig?.ServiceId;
            var operationName = AWSSDKUtils.ExtractOperationName(executionContext.RequestContext.RequestName);

            if (string.Equals(serviceId, "SQS", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(operationName, "ReceiveMessage", StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.Equals(serviceId, "Kinesis", StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(operationName, "ReceiveQueueRecords", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(operationName, "ReceiveDeadLetterQueueRecords", StringComparison.OrdinalIgnoreCase)))
                return true;

            if (string.Equals(serviceId, "SFN", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(operationName, "GetActivityTask", StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.Equals(serviceId, "SWF", StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(operationName, "PollForActivityTask", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(operationName, "PollForDecisionTask", StringComparison.OrdinalIgnoreCase)))
                return true;

            return false;
        }

        private static readonly string[] FirstAttemptRetryHeaders =
        {
            "attempt=1; max=1",
            "attempt=1; max=2",
            "attempt=1; max=3",
            "attempt=1; max=4",
            "attempt=1; max=5",
            "attempt=1; max=6",
        };

        private void SetRetryHeaders(IRequestContext requestContext)
        {
            var request = requestContext.Request;

            //The invocation id will be the same for all retry requests for the initial operation invocation.
            if (!request.Headers.ContainsKey(HeaderKeys.AmzSdkInvocationId))
            {
                request.Headers.Add(HeaderKeys.AmzSdkInvocationId, requestContext.InvocationId.ToString());
            }

            //Update the amz-sdk-request header with the current retry index.
            int retries = requestContext.Retries;
            int maxRetries = RetryPolicy.MaxRetries;
            var requestPairs = (retries == 0 && (uint)maxRetries < (uint)FirstAttemptRetryHeaders.Length)
                ? FirstAttemptRetryHeaders[maxRetries]
                : $"attempt={retries + 1}; max={maxRetries + 1}";

            request.Headers[HeaderKeys.AmzSdkRequest] = requestPairs;
        }
    }
}
