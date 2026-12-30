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
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Codecs.Json;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Protocols
{
    /// <summary>
    /// The awsJson protocols: POST to <c>/</c>, the operation in <c>X-Amz-Target</c>, the input as the JSON body,
    /// errors named by <c>__type</c> or the <c>x-amzn-ErrorType</c> header. awsJson1_0 and awsJson1_1 differ only in
    /// the Content-Type version.
    /// </summary>
    public abstract class AwsJsonProtocol : ClientProtocol
    {
        private static readonly JsonCodec Codec = new JsonCodec();

        private readonly string _contentType;

        /// <param name="contentType">The request Content-Type, <c>application/x-amz-json-1.0</c> or <c>-1.1</c>.</param>
        internal AwsJsonProtocol(string contentType)
        {
            _contentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
        }

        internal override IRequest Marshall(OperationSchema operation, AmazonWebServiceRequest request)
        {
            if (!(request is ISerializableStruct input))
                throw new AmazonClientException($"{request.GetType().Name} does not carry a schema.");

            var httpRequest = CreateRequest(operation, request);
            try
            {
                httpRequest.Headers["X-Amz-Target"] = operation.AwsJsonTarget;
                httpRequest.Headers["Content-Type"] = _contentType;
                if (operation.Service.AwsQueryCompatible)
                {
                    httpRequest.Headers[HeaderKeys.XAmzQueryMode] = "true";
                }
                httpRequest.HttpMethod = "POST";
                httpRequest.ResourcePath = "/";
                
                // Before the body, so an invalid host label throws before a buffer is rented.
                ApplyOperationTraits(operation, httpRequest, TraitMemberValues(operation, request), hasBody: true);
                if (operation.Input is { MemberCount: 0 } schema && ReferenceEquals(schema, input.Schema))
                {
                    // AWS JSON sends an empty object for an input without members. Keep the mutable content per request.
                    httpRequest.Content = new byte[] { (byte)'{', (byte)'}' };
                }
                else
                {
                    WriteBody(httpRequest, Codec, input, static (writer, value) => writer.WriteStruct(null, value));
                }
            }
            catch
            {
                // Returns the body buffer rented by a request that is never sent.
                httpRequest.Dispose();
                throw;
            }
            return httpRequest;
        }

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

        internal override void Unmarshall(OperationSchema operation, UnmarshallerContext context, IClientConfig config, AmazonWebServiceResponse response)
        {
            var json = AsJson(context);
            if (!(response is ISerializableStruct output))
                throw new AmazonClientException($"{response.GetType().Name} does not carry a schema.");
            // An output without members doesn't read the body, which may be empty.
            if (operation.Output.MemberCount == 0)
                return;

            // A malformed body is an unmarshalling exception, which the retry handler retries.
            try
            {
                if (!Codec.CreateReader(json.Stream, config.JsonMaxDepth).TryReadInto(output))
                {
                    throw new AmazonClientException("The response body is empty, but the operation has output members.");
                }
            }
            catch (Exception e)
            {
                throw new AmazonUnmarshallingException(json.ResponseData.GetHeaderValue(HeaderKeys.RequestIdHeader), ShapeReader.LastKnownLocation(e), e, json.ResponseData.StatusCode);
            }
        }

        internal override AmazonServiceException UnmarshallException(OperationSchema operation, UnmarshallerContext context, IClientConfig config, Exception innerException)
        {
            return JsonErrors.Unmarshall(operation, AsJson(context), config.JsonMaxDepth, innerException, Codec);
        }

        private static JsonUnmarshallerContext AsJson(UnmarshallerContext context) =>
            context as JsonUnmarshallerContext ?? throw new AmazonClientException("Unsupported UnmarshallerContext.");
    }
}
