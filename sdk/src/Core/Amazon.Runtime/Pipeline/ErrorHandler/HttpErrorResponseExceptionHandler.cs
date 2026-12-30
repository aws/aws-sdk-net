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

using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Protocols;
using Amazon.Util;
using System;
using System.Diagnostics;
using System.Net;

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// The exception handler for HttpErrorResponseException exception.
    /// </summary>
    public class HttpErrorResponseExceptionHandler : ExceptionHandler<HttpErrorResponseException>
    {
        /// <summary>
        /// The constructor for HttpErrorResponseExceptionHandler.
        /// </summary>
        /// <param name="logger">in instance of ILogger.</param>
        public HttpErrorResponseExceptionHandler(ILogger logger) :
            base(logger)
        {
        }

        /// <summary>
        /// Handles an exception for the given execution context.
        /// </summary>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <param name="exception">The exception to handle.</param>
        /// <returns>
        /// Returns a boolean value which indicates if the original exception
        /// should be rethrown.
        /// This method can also throw a new exception to replace the original exception.
        /// </returns>
        public override bool HandleException(IExecutionContext executionContext, HttpErrorResponseException exception)
        {
            var requestContext = executionContext.RequestContext;
            var httpErrorResponse = exception.Response;

            // If 404 was suppressed and successfully unmarshalled,
            // don't rethrow the original exception.
            if (HandleSuppressed404(executionContext, httpErrorResponse))
                return false;

            using (httpErrorResponse.ResponseBody)
            {
                var responseStream = httpErrorResponse.ResponseBody.OpenResponse();
                return HandleExceptionStream(requestContext, httpErrorResponse, exception, responseStream);
            }
        }

        /// <summary>
        /// Handles an exception for the given execution context.
        /// </summary>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <param name="exception">The exception to handle.</param>
        /// <returns>
        /// Returns a boolean value which indicates if the original exception
        /// should be rethrown.
        /// This method can also throw a new exception to replace the original exception.
        /// </returns>
        public override async System.Threading.Tasks.Task<bool> HandleExceptionAsync(IExecutionContext executionContext, HttpErrorResponseException exception)
        {
            var requestContext = executionContext.RequestContext;
            var httpErrorResponse = exception.Response;
            var cancellationToken = requestContext.CancellationToken;

            // Error bodies are read synchronously; abort the response on cancellation so a stalled read
            // doesn't block forever (aws/aws-sdk-net#4534).
            using (cancellationToken.Register(httpErrorResponse.ResponseBody.Dispose))
            {
                try
                {
                    // If 404 was suppressed and successfully unmarshalled,
                    // don't rethrow the original exception.
                    if (HandleSuppressed404(executionContext, httpErrorResponse))
                        return false;

                    using (httpErrorResponse.ResponseBody)
                    {
                        var responseStream = await httpErrorResponse.ResponseBody.OpenResponseAsync().ConfigureAwait(false);
                        return HandleExceptionStream(requestContext, httpErrorResponse, exception, responseStream);
                    }
                }
                catch (Exception e) when (cancellationToken.IsCancellationRequested && !(e is OperationCanceledException))
                {
#if NET8_0_OR_GREATER
                    throw new System.Threading.Tasks.TaskCanceledException(e.Message, e, cancellationToken);
#else
                    throw new System.Threading.Tasks.TaskCanceledException(e.Message, e);
#endif
                }
            }
        }

        /// <summary>
        /// Shared logic for the HandleException and HandleExceptionAsync
        /// </summary>
        /// <param name="requestContext"></param>
        /// <param name="httpErrorResponse"></param>
        /// <param name="exception"></param>
        /// <param name="responseStream"></param>
        /// <returns></returns>
        private bool HandleExceptionStream(IRequestContext requestContext, IWebResponseData httpErrorResponse, HttpErrorResponseException exception, System.IO.Stream responseStream)
        {
            requestContext.Metrics.AddProperty(Metric.StatusCode, httpErrorResponse.StatusCode);

            AmazonServiceException errorResponseException = null;
            // Unmarshall the service error response and throw the corresponding service exception.
            try
            {
                var readEntireResponse = true;

                UnmarshallerContext errorContext;
                if (ClientProtocol.TryGet(requestContext, out var protocol, out var operation))
                {
                    errorContext = protocol.CreateUnmarshallerContext(httpErrorResponse, readEntireResponse, responseStream, true, requestContext);
                }
                else
                {
                    errorContext = requestContext.Unmarshaller.CreateContext(httpErrorResponse, readEntireResponse, responseStream, requestContext.Metrics, true, requestContext);
                }

                try
                {
                    if (protocol != null)
                        errorResponseException = protocol.UnmarshallException(operation, errorContext, requestContext.ClientConfig, exception);
                    else
                        errorResponseException = requestContext.Unmarshaller.UnmarshallException(errorContext,
                            exception, httpErrorResponse.StatusCode);
                }
                catch (Exception e)
                {
                    // Rethrow Amazon service or client exceptions 
                    if (e is AmazonServiceException ||
                        e is AmazonClientException)
                    {
                        throw;
                    }

                    // Else, there was an issue with the response body, throw AmazonUnmarshallingException
                    var requestId = httpErrorResponse.GetHeaderValue(HeaderKeys.RequestIdHeader);
                    var body = errorContext.ResponseBody;
                    throw new AmazonUnmarshallingException(requestId, lastKnownLocation: null, responseBody: body,
                        innerException: e, statusCode: httpErrorResponse.StatusCode);
                }

                requestContext.Metrics.AddProperty(Metric.AWSRequestID, errorResponseException.RequestId);
                requestContext.Metrics.AddProperty(Metric.AWSErrorCode, errorResponseException.ErrorCode);

                var logResponseBody = requestContext.ClientConfig.LogResponse ||
                    AWSConfigs.LoggingConfig.LogResponses != ResponseLoggingOption.Never;
                if (logResponseBody)
                {
                    this.Logger.Error(errorResponseException, "Received error response: [{0}]",
                        errorContext.ResponseBody);
                }
            }
            catch (Exception unmarshallException)
            {
                this.Logger.Error(unmarshallException, "Failed to unmarshall a service error response.");
                throw;
            }

            throw errorResponseException;
        }

        /// <summary>
        /// Checks if a HTTP 404 status code is returned which needs to be suppressed and 
        /// processes it.
        /// If a suppressed 404 is present, it unmarshalls the response and returns true to 
        /// indicate that a suppressed 404 was processed, else returns false.
        /// </summary>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <param name="httpErrorResponse"></param>
        /// <returns>
        /// If a suppressed 404 is present, returns true, else returns false.
        /// </returns>
        private bool HandleSuppressed404(IExecutionContext executionContext, IWebResponseData httpErrorResponse)
        {
            var requestContext = executionContext.RequestContext;
            var responseContext = executionContext.ResponseContext;

            // If the error is a 404 and the request is configured to supress it,
            // then unmarshall as much as we can.
            // TODO: S3 is the only service that suppresses 404s. Read this response through ClientConfig.Protocol
            // when S3 moves to schema serde.
            if (httpErrorResponse != null &&
                httpErrorResponse.StatusCode == HttpStatusCode.NotFound &&
                requestContext.Request.Suppress404Exceptions)
            {
                using (httpErrorResponse.ResponseBody)
                {
                    var unmarshaller = requestContext.Unmarshaller;
                    var readEntireResponse = requestContext.ClientConfig.LogResponse ||
                            AWSConfigs.LoggingConfig.LogResponses != ResponseLoggingOption.Never;

                    UnmarshallerContext errorContext = unmarshaller.CreateContext(
                        httpErrorResponse,
                        readEntireResponse,
                        httpErrorResponse.ResponseBody.OpenResponse(),
                        requestContext.Metrics,
                        true,
                        requestContext);
                    try
                    {
                        responseContext.Response = unmarshaller.Unmarshall(errorContext);
                        responseContext.Response.ContentLength = httpErrorResponse.ContentLength;
                        responseContext.Response.HttpStatusCode = httpErrorResponse.StatusCode;
                        return true;
                    }
                    catch (Exception unmarshallException)
                    {
                        this.Logger.Debug(unmarshallException, "Failed to unmarshall 404 response when it was supressed.");
                    }
                }
            }
            return false;
        }
    }
}
