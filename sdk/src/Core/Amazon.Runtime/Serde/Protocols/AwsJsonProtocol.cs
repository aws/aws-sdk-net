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
using System.Net;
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

            IRequest httpRequest = new DefaultRequest(request, operation.Service.ServiceName);
#if NET8_0_OR_GREATER
            if (operation.RequiresHttp2)
                httpRequest.HttpProtocolVersion = System.Net.HttpVersion.Version20;
#endif
            if (operation.RequestCompression != CompressionEncodingAlgorithm.NONE)
                CompressionAlgorithmUtils.SetCompressionAlgorithm(httpRequest, operation.RequestCompression);
            httpRequest.Headers["X-Amz-Target"] = operation.AwsJsonTarget;
            httpRequest.Headers["Content-Type"] = _contentType;
            httpRequest.Headers[HeaderKeys.XAmzApiVersion] = operation.Service.Version;
            if (operation.Service.AwsQueryCompatible)
                httpRequest.Headers[HeaderKeys.XAmzQueryMode] = "true";
            httpRequest.HttpMethod = "POST";
            httpRequest.ResourcePath = "/";
            // Before the body, so an invalid host label throws before a buffer is rented.
            var values = TraitMemberValues(operation, request);
            ApplyChecksum(operation, httpRequest, values);
            ApplyHostPrefix(operation, httpRequest, values);
#if !NETFRAMEWORK
            // Most request bodies fit in 4 KB, so the buffer is rented once instead of growing from 256 bytes.
            var content = new PooledContentStream(4096);
            httpRequest.ContentStream = content;
            using (var writer = Codec.CreateWriter(content.BufferWriter))
            {
                writer.WriteStruct(null, input);
                writer.Flush();
            }
#else
            using (var content = new MemoryStream())
            {
                using (var writer = Codec.CreateWriter(content))
                {
                    writer.WriteStruct(null, input);
                    writer.Flush();
                }
                httpRequest.Content = content.ToArray();
            }
#endif
            if (operation.UnsignedPayload)
                httpRequest.DisablePayloadSigning = true;
            return httpRequest;
        }

        internal override void Unmarshall(OperationSchema operation, UnmarshallerContext context, AmazonWebServiceResponse response)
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
                if (!Codec.CreateReader(json.Stream, json.JsonMaxDepth).TryReadInto(output))
                {
                    throw new AmazonClientException("The response body is empty or null, but the operation has output members.");
                }
            }
            catch (Exception e)
            {
                throw new AmazonUnmarshallingException(json.ResponseData.GetHeaderValue(HeaderKeys.RequestIdHeader), json.CurrentPath, e, json.ResponseData.StatusCode);
            }
        }

        internal override AmazonServiceException UnmarshallException(OperationSchema operation, UnmarshallerContext context, Exception innerException, HttpStatusCode statusCode)
        {
            return JsonErrors.Unmarshall(operation, AsJson(context), innerException, statusCode, Codec);
        }

        private static JsonUnmarshallerContext AsJson(UnmarshallerContext context) =>
            context as JsonUnmarshallerContext ?? throw new AmazonClientException("Unsupported UnmarshallerContext.");
    }
}
