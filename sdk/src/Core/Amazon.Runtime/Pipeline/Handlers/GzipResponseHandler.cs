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

using Amazon.Util;

namespace Amazon.Runtime.Internal
{
    /// <summary>
    /// Asks the service for gzip-compressed responses, and has them decompressed when they are unmarshalled.
    /// Not for services with streaming responses: validating the CRC reads the body to its end.
    /// </summary>
    /// <remarks>
    /// Add this handler after <see cref="Signer"/>. Proxies may rewrite Accept-Encoding, which would invalidate
    /// a signature that covers it. The header is removed again after each attempt so that a retry that signs again leaves it out.
    /// If the request already has an Accept-Encoding header, such as one set in BeforeRequestEvent, the handler does
    /// nothing: the caller has chosen the encoding and deals with it.
    /// </remarks>
    public class GzipResponseHandler : PipelineHandler
    {
        /// <summary>
        /// Requests a gzip-compressed response before calling the next handler in the pipeline.
        /// </summary>
        /// <param name="executionContext">The execution context which contains both the
        /// requests and response context.</param>
        public override void InvokeSync(IExecutionContext executionContext)
        {
            var headerAdded = PreInvoke(executionContext);
            try
            {
                base.InvokeSync(executionContext);
            }
            finally
            {
                if (headerAdded)
                    executionContext.RequestContext.Request.Headers.Remove(HeaderKeys.AcceptEncodingHeader);
            }
        }

        /// <summary>
        /// Requests a gzip-compressed response before calling the next handler in the pipeline.
        /// </summary>
        /// <typeparam name="T">The response type for the current request.</typeparam>
        /// <param name="executionContext">The execution context, it contains the
        /// request and response context.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public override async System.Threading.Tasks.Task<T> InvokeAsync<T>(IExecutionContext executionContext)
        {
            var headerAdded = PreInvoke(executionContext);
            try
            {
                return await base.InvokeAsync<T>(executionContext).ConfigureAwait(false);
            }
            finally
            {
                if (headerAdded)
                    executionContext.RequestContext.Request.Headers.Remove(HeaderKeys.AcceptEncodingHeader);
            }
        }

        private static bool PreInvoke(IExecutionContext executionContext)
        {
            // Without the concrete context there is no way to have the response decompressed, so don't ask for it.
            if (!(executionContext.RequestContext is RequestContext requestContext))
                return false;

            var headers = requestContext.Request.Headers;
            if (headers.ContainsKey(HeaderKeys.AcceptEncodingHeader))
                return false;

            requestContext.DecompressGzipResponse = true;
            headers[HeaderKeys.AcceptEncodingHeader] = "gzip";
            return true;
        }
    }
}
