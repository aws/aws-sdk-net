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
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime.EventStreams;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Serde.Protocols;
using Amazon.Runtime.Telemetry;
using Amazon.Runtime.Telemetry.Metrics;
using Amazon.Util;

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// This handler unmarshalls the HTTP response.
    /// </summary>
    public class Unmarshaller : PipelineHandler
    {
        private bool _supportsResponseLogging;

        /// <summary>
        /// The constructor for Unmarshaller.
        /// </summary>
        /// <param name="supportsResponseLogging">
        /// Boolean value which indicated if the unmarshaller 
        /// handler supports response logging.
        /// </param>
        public Unmarshaller(bool supportsResponseLogging)
        {
            _supportsResponseLogging = supportsResponseLogging;
        }

        /// <summary>
        /// Unmarshalls the response returned by the HttpHandler.
        /// </summary>
        /// <param name="executionContext">The execution context which contains both the
        /// requests and response context.</param>
        public override void InvokeSync(IExecutionContext executionContext)
        {
            base.InvokeSync(executionContext);

            if (executionContext.ResponseContext.HttpResponse.IsSuccessStatusCode)
            {
                // Unmarshall the http response.
                Unmarshall(executionContext);  
            }                      
        }

#if BCL
        /// <summary>
        /// Unmarshalls the response returned by the HttpHandler.
        /// </summary>
        /// <typeparam name="T">The response type for the current request.</typeparam>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public override async Task<T> InvokeAsync<T>(IExecutionContext executionContext)
        {
            await base.InvokeAsync<T>(executionContext).ConfigureAwait(false);
            // Unmarshall the response
            Unmarshall(executionContext);
            return (T)executionContext.ResponseContext.Response;
        }
#elif NETSTANDARD
        /// <summary>
        /// Unmarshalls the response returned by the HttpHandler.
        /// </summary>
        /// <typeparam name="T">The response type for the current request.</typeparam>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public override async Task<T> InvokeAsync<T>(IExecutionContext executionContext)
        {
            await base.InvokeAsync<T>(executionContext).ConfigureAwait(false);
            // Unmarshall the response
            await UnmarshallAsync(executionContext).ConfigureAwait(false);
            return (T)executionContext.ResponseContext.Response;
        }
#endif

        /// <summary>
        /// Unmarshalls the HTTP response.
        /// </summary>
        /// <param name="executionContext">
        /// The execution context, it contains the request and response context.
        /// </param>
        private void Unmarshall(IExecutionContext executionContext)
        {
            var requestContext = executionContext.RequestContext;
            var responseContext = executionContext.ResponseContext;

            using (requestContext.Metrics.StartEvent(Metric.ResponseProcessingTime))
            {
                ClientProtocol.TryGet(requestContext, out var protocol, out var operation);
                var hasStreamingProperty = protocol != null ? operation.Output.HasStreamingMember : requestContext.Unmarshaller.HasStreamingProperty;
                UnmarshallerContext context = null;
                try
                {
                    var readEntireResponse = _supportsResponseLogging &&
                        (requestContext.ClientConfig.LogResponse
                        || AWSConfigs.LoggingConfig.LogResponses != ResponseLoggingOption.Never);

                    var responseStream = responseContext.HttpResponse.ResponseBody.OpenResponse();
                    if (protocol != null)
                    {
                        context = protocol.CreateUnmarshallerContext(responseContext.HttpResponse, readEntireResponse, responseStream, false, requestContext);
                    }
                    else
                    {
                        context = requestContext.Unmarshaller.CreateContext(responseContext.HttpResponse, readEntireResponse, responseStream, requestContext.Metrics, false, requestContext);
                    }

                    try
                    {
                        var response = UnmarshallResponse(context, requestContext);
                        responseContext.Response = response;
                    }
                    catch(Exception e)
                    {
                        // Rethrow Amazon service or client exceptions
                        if (e is AmazonServiceException ||
                            e is AmazonClientException)
                        {
                            throw;
                        }

                        // Else, there was an issue with the response body, throw AmazonUnmarshallingException
                        var requestId = responseContext.HttpResponse.GetHeaderValue(HeaderKeys.RequestIdHeader);
                        var body = context.ResponseBody;
                        throw new AmazonUnmarshallingException(requestId, lastKnownLocation: null, responseBody: body, innerException: e,
                            statusCode: responseContext.HttpResponse.StatusCode);
                    }
                }
                finally
                {
                    if (!hasStreamingProperty)
                    {
                        // The response has been fully consumed, so the context (and the pooled
                        // buffers it holds) can be released together with the body.
                        context?.Dispose();
                        responseContext.HttpResponse.ResponseBody.Dispose();
                    }
                }
            }
        }

#if NETSTANDARD

        /// <summary>
        /// Unmarshalls the HTTP response.
        /// </summary>
        /// <param name="executionContext">
        /// The execution context, it contains the request and response context.
        /// </param>
        private async Task UnmarshallAsync(IExecutionContext executionContext)
        {
            var requestContext = executionContext.RequestContext;
            var responseContext = executionContext.ResponseContext;

            using (requestContext.Metrics.StartEvent(Metric.ResponseProcessingTime))
            {
                ClientProtocol.TryGet(requestContext, out var protocol, out var operation);
                var hasStreamingProperty = protocol != null ? operation.Output.HasStreamingMember : requestContext.Unmarshaller.HasStreamingProperty;
                var cancellationToken = requestContext.CancellationToken;
                var abortRegistration = default(CancellationTokenRegistration);
                UnmarshallerContext context = null;
                try
                {
                    // HttpClient stops observing the token once headers arrive; abort the response on cancellation
                    // so a stalled synchronous body read doesn't block forever (aws/aws-sdk-net#4534).
                    if (!hasStreamingProperty)
                        abortRegistration = cancellationToken.Register(responseContext.HttpResponse.ResponseBody.Dispose);

                    var readEntireResponse = _supportsResponseLogging &&
                        (requestContext.ClientConfig.LogResponse
                        || AWSConfigs.LoggingConfig.LogResponses != ResponseLoggingOption.Never);

                    var responseStream = await responseContext.HttpResponse.
                        ResponseBody.OpenResponseAsync().ConfigureAwait(false);
                    if (protocol != null)
                    {
                        context = protocol.CreateUnmarshallerContext(responseContext.HttpResponse, readEntireResponse, responseStream, false, requestContext);
                    }
                    else
                    {
                        context = requestContext.Unmarshaller.CreateContext(responseContext.HttpResponse, readEntireResponse, responseStream, requestContext.Metrics, false, requestContext);
                    }

                    var response = UnmarshallResponse(context, requestContext);
                    responseContext.Response = response;
                }
                catch (Exception e) when (cancellationToken.IsCancellationRequested && !(e is OperationCanceledException))
                {
                    // Body read failed because we aborted it; match what HttpClient throws for pre-header cancellation.
#if NET8_0_OR_GREATER
                    throw new TaskCanceledException(e.Message, e, cancellationToken);
#else
                    throw new TaskCanceledException(e.Message, e);
#endif
                }
                finally
                {
                    abortRegistration.Dispose();
                    if (!hasStreamingProperty)
                    {
                        // The response has been fully consumed, so the context (and the pooled
                        // buffers it holds) can be released together with the body.
                        context?.Dispose();
                        responseContext.HttpResponse.ResponseBody.Dispose();
                    }
                }
            }
        }
#endif

        private AmazonWebServiceResponse UnmarshallResponse(UnmarshallerContext context,
            IRequestContext requestContext)
        {
            try
            {
                AmazonWebServiceResponse response = null;
                using (requestContext.Metrics.StartEvent(Metric.ResponseUnmarshallTime))
                using (MetricsUtilities.MeasureDuration(requestContext, TelemetryConstants.DeserializationDurationMetricName))
                {
                    if (ClientProtocol.TryGet(requestContext, out var protocol, out var operation))
                        response = protocol.UnmarshallResponse(operation, context, requestContext.ClientConfig);
                    else
                        response = requestContext.Unmarshaller.UnmarshallResponse(context);
                    InitializeEventInputStream(response, requestContext);
                }

                // Guarded to avoid boxing the value-type properties when metrics are disabled.
                if (requestContext.Metrics.IsEnabled)
                {
                    requestContext.Metrics.AddProperty(Metric.StatusCode, response.HttpStatusCode);
                    requestContext.Metrics.AddProperty(Metric.BytesProcessed, response.ContentLength);
                }
                if (response.ResponseMetadata != null)
                {
                    requestContext.Metrics.AddProperty(Metric.AWSRequestID, response.ResponseMetadata.RequestId);

                    var userAgentHeaderKey = requestContext.ClientConfig.UseAlternateUserAgentHeader
                        ? HeaderKeys.XAmzUserAgentHeader : HeaderKeys.UserAgentHeader;

                    if (requestContext.Request.Headers.ContainsKey(userAgentHeaderKey))
                    {
                        response.ResponseMetadata.Metadata.Add(userAgentHeaderKey, requestContext.Request.Headers[userAgentHeaderKey]);
                    }
                }

                context.ValidateCRC32IfAvailable();
                context.ValidateFlexibleCheckumsIfAvailable(response.ResponseMetadata);
                return response;
            }
            finally
            {
                var logResponseBody = ShouldLogResponseBody(_supportsResponseLogging, requestContext);

                if (logResponseBody)
                {
                    this.Logger.DebugFormat("Received response (truncated to {0} bytes): [{1}]",
                        AWSConfigs.LoggingConfig.LogResponsesSizeLimit,
                        context.ResponseBody);
                }
            }
        }

        private static bool ShouldLogResponseBody(bool supportsResponseLogging, IRequestContext requestContext)
        {
            return supportsResponseLogging &&
                (requestContext.ClientConfig.LogResponse || AWSConfigs.LoggingConfig.LogResponses == ResponseLoggingOption.Always);
        }

        private static void InitializeEventInputStream(AmazonWebServiceResponse response, IRequestContext requestContext)
        {
            var eventInputStreamResponse = response as IEventInputStreamContextOwner;
            if (eventInputStreamResponse != null)
            {
                eventInputStreamResponse.SetEventInputStreamContext(new EventInputStreamContext
                {
                    RequestStreamHandle = requestContext.RequestStreamHandle,
                });
            }
        }
    }
}
