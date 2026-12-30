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
using System.IO;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Serde.Codecs.Json;
using Amazon.Runtime.Serde.Internal;

namespace Amazon.Runtime.Serde.Protocols
{
    /// <summary>
    /// The restJson1 protocol: the <c>http</c> trait gives the method and URI, members bind to the path, query string,
    /// headers and status code, and the rest is a JSON body. Errors are named by <c>__type</c> or the
    /// <c>x-amzn-ErrorType</c> header.
    /// </summary>
    public sealed class RestJson1Protocol : HttpBindingProtocol
    {
        private static readonly JsonCodec JsonCodec = new JsonCodec(new JsonCodecOptions { UseJsonName = true, SkipsResponseBoundMembers = true });

        public RestJson1Protocol() : base(JsonCodec, "application/json")
        {
        }

        public override string Id => "aws.protocols#restJson1";

        /// <summary>
        /// The generated JSON unmarshallers never copy an <c>application/octet-stream</c> body for the response log
        /// (<c>JsonResponseUnmarshaller.ShouldReadEntireResponse</c>), so the schema path doesn't either.
        /// </summary>
        internal override UnmarshallerContext CreateUnmarshallerContext(IWebResponseData response, bool readEntireResponse, Stream stream, bool isException, IRequestContext requestContext)
        {
            // JsonUnmarshallerContext, unlike the XML and CBOR ones, validates flexible checksums whenever it has the request
            // context, without checking CoreChecksumMode. So the request context is withheld when checksums are disabled,
            // as ResponseUnmarshaller.CreateContext does. That leaves the context's JsonMaxDepth at the default, which is
            // why the body is read with the client config's depth instead.
            if (requestContext.OriginalRequest?.CoreChecksumMode == CoreChecksumResponseBehavior.DISABLED)
            {
                requestContext = null;
            }
            return new JsonUnmarshallerContext(stream, readEntireResponse && response.ContentType != "application/octet-stream", response, isException, requestContext);
        }

        private static JsonUnmarshallerContext AsJson(UnmarshallerContext context)
        {
            return context as JsonUnmarshallerContext ?? throw new AmazonClientException("Unsupported UnmarshallerContext.");
        }

        internal override Stream OpenBody(UnmarshallerContext context) => AsJson(context).Stream;

        internal override ShapeReader CreateBodyReader(UnmarshallerContext context, IClientConfig config, bool payload)
        {
            return JsonCodec.CreateReader(AsJson(context).Stream, config.JsonMaxDepth, payload);
        }

        internal override AmazonServiceException ReadError(OperationSchema operation, UnmarshallerContext context, IClientConfig config, Exception innerException)
        {
            return JsonErrors.Unmarshall(operation, AsJson(context), config.JsonMaxDepth, innerException, JsonCodec);
        }
    }
}
