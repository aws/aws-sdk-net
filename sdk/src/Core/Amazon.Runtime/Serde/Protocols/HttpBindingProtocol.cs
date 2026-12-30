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
using System.Globalization;
using System.IO;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Codecs;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Internal.HttpBindings;
using Amazon.Util;

namespace Amazon.Runtime.Serde.Protocols
{
    /// <summary>
    /// The base of the protocols that bind operation input members to the HTTP message.
    /// The operation's <c>http</c> trait gives the method and URI, and each member goes to its label, query string
    /// parameter, header, the payload or the body, as its traits say. The body is written by the protocol's
    /// <see cref="Codec"/>. On the response, the headers, prefix headers and status code members are read from the
    /// HTTP message, the <c>httpPayload</c> member is the whole body, and every other member is read from the body by the
    /// codec; the subclass supplies the body reader and reads errors.
    /// </summary>
    public abstract class HttpBindingProtocol : ClientProtocol
    {
        private readonly string _contentType;

        /// <param name="codec">Writes and reads the body.</param>
        /// <param name="contentType">The Content-Type of a body the codec writes, for example <c>application/json</c>.</param>
        internal HttpBindingProtocol(Codec codec, string contentType)
        {
            Codec = codec ?? throw new ArgumentNullException(nameof(codec));
            _contentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
        }

        /// <summary>Writes and reads the body.</summary>
        internal Codec Codec { get; }

        /// <summary>The response body as the context holds it, before anything has been read.</summary>
        internal abstract Stream OpenBody(UnmarshallerContext context);

        /// <summary>
        /// A reader for the response body of <paramref name="context"/>, to be used once. A <paramref name="payload"/> body
        /// is the <c>httpPayload</c> member's value, whose members are all read from the body.
        /// </summary>
        internal abstract ShapeReader CreateBodyReader(UnmarshallerContext context, IClientConfig config, bool payload);

        internal override IRequest Marshall(OperationSchema operation, AmazonWebServiceRequest request)
        {
            if (!(request is ISerializableStruct input))
                throw new AmazonClientException($"{request.GetType().Name} does not carry a schema.");
            var http = operation.Http
                ?? throw new AmazonClientException($"{operation.Name} has no http trait, which {Id} needs.");
            var info = operation.Input.HttpRequestBindings;
            var values = TraitMemberValues(operation, request);

            var httpRequest = CreateRequest(operation, request);
            try
            {
                SetContentType(operation, httpRequest, http, info);
                httpRequest.HttpMethod = http.Method;

                var binder = new HttpBindingRequestWriter(operation, input, httpRequest);
                if (info.HasBodyMembers || info.PayloadKind == PayloadKind.Structure || info.PayloadKind == PayloadKind.Document)
                {
                    WriteBody(httpRequest, Codec, binder, static (writer, state) => state.WriteBody(writer));
                }
                else
                {
                    binder.WriteWithoutBody();
                }
                binder.Complete();
                if (info.PayloadKind == PayloadKind.Blob)
                    SetBlobPayloadLength(operation, httpRequest, info.Payload);
                ApplyOperationTraits(operation, httpRequest, values, info.HasBody);
            }
            catch
            {
                // Returns the body buffer rented by a request that is never sent.
                httpRequest.Dispose();
                throw;
            }
            return httpRequest;
        }

        // A blob payload is the stream itself, sent with its length unless it is unsigned and can't give one.
        private static void SetBlobPayloadLength(OperationSchema operation, IRequest httpRequest, MemberSchema payload)
        {
            var stream = httpRequest.ContentStream ?? (httpRequest.ContentStream = new MemoryStream());
            if (payload.Streaming.IsStreaming && operation.UnsignedPayload && !payload.Streaming.RequiresLength)
            {
                if (stream.CanSeek)
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    httpRequest.Headers[HeaderKeys.ContentLengthHeader] = stream.Length.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    httpRequest.Headers[HeaderKeys.TransferEncodingHeader] = "chunked";
                }
                return;
            }

            if (payload.Streaming.IsStreaming && payload.Streaming.RequiresLength && !stream.CanSeek)
                throw new InvalidOperationException("Cannot determine stream length for the payload when content-length is required.");
            if (stream.CanSeek)
                stream.Seek(0, SeekOrigin.Begin);
            httpRequest.Headers[HeaderKeys.ContentLengthHeader] = stream.Length.ToString(CultureInfo.InvariantCulture);
        }

        // The body is declared by the schema, not the values (an operation whose body members are all unset still sends
        // an empty object), and GET and DELETE carry none. A blob payload always names its type: the stream's media type,
        // else octet-stream. A modeled Content-Type header is written after this, so it wins.
        private void SetContentType(OperationSchema operation, IRequest httpRequest, HttpTrait http, HttpBindingInfo info)
        {
            string contentType;
            if (operation.Service.OverrideContentType != null && http.Method != "GET" && http.Method != "DELETE")
            {
                // The service's own, whatever the body is, even with none; a modeled Content-Type header is written after.
                contentType = operation.Service.OverrideContentType;
            }
            else if (info.PayloadKind == PayloadKind.Blob)
            {
                contentType = info.Payload.MediaType ?? "application/octet-stream";
            }
            else if (!info.HasBody || http.Method == "GET" || http.Method == "DELETE")
            {
                return;
            }
            else if (info.PayloadKind == PayloadKind.Text)
            {
                contentType = info.Payload.MediaType ?? "text/plain";
            }
            else
            {
                contentType = _contentType;
            }
            httpRequest.Headers[HeaderKeys.ContentTypeHeader] = contentType;
        }

        /// <summary>
        /// Reads the body (the payload, or the body members) and then the members bound to the headers, the prefix headers
        /// and the status code. A failure that isn't a service or client exception is
        /// an <see cref="AmazonUnmarshallingException"/>, so a malformed body is retried.
        /// </summary>
        internal override void Unmarshall(OperationSchema operation, UnmarshallerContext context, IClientConfig config, AmazonWebServiceResponse response)
        {
            if (!(response is ISerializableStruct output))
                throw new AmazonClientException($"{response.GetType().Name} does not carry a schema.");
            var info = operation.Output.HttpResponseBindings;

            try
            {
                var reader = ReadBody(info, context, config, output);
                ReadBoundMembers(info, context.ResponseData, output, reader);
            }
            catch (Exception e) when (!(e is AmazonServiceException))
            {
                throw new AmazonUnmarshallingException(context.ResponseData.GetHeaderValue(HeaderKeys.RequestIdHeader), ShapeReader.LastKnownLocation(e), e, context.ResponseData.StatusCode);
            }
        }

        // The reader the payload was read through, for the bound members to reuse; null without a payload.
        private HttpMessageReader ReadBody(HttpBindingInfo info, UnmarshallerContext context, IClientConfig config, ISerializableStruct output)
        {
            var payload = info.Payload;
            if (payload == null)
            {
                // An output of only bound members has no body to read. Body members need one: an empty body is an unmarshalling exception.
                if (info.HasBodyMembers && !CreateBodyReader(context, config, payload: false).TryReadInto(output))
                    throw new AmazonClientException("The response body is empty, but the operation has output members.");
                return null;
            }

            var reader = new HttpMessageReader();
            switch (info.PayloadKind)
            {
                case PayloadKind.Text:
                    using (var text = new StreamReader(OpenBody(context)))
                    {
                        reader.Set(text.ReadToEnd());
                    }
                    break;
                case PayloadKind.Blob when payload.Streaming.IsStreaming:
                    // The caller reads the response stream, so the pipeline keeps it open.
                    reader.Set(OpenBody(context));
                    break;
                case PayloadKind.Blob:
                    // Sized from Content-Length when the response has one, so the buffer doesn't regrow as the body is copied.
                    var length = context.ResponseData.ContentLength;
                    var blob = length > 0 && length <= int.MaxValue ? new MemoryStream((int)length) : new MemoryStream();
                    AWSSDKUtils.CopyStream(OpenBody(context), blob);
                    blob.Seek(0, SeekOrigin.Begin);
                    // An empty body leaves the member unset.
                    if (blob.Length == 0)
                        return reader;
                    reader.Set(blob);
                    break;
                case PayloadKind.Structure:
                    var create = ((StructureSchema)payload.Target).Create
                        ?? throw new AmazonClientException($"The schema of '{payload.Name}' cannot create a {payload.Target.Name}.");
                    var value = create();
                    // An empty body leaves the member unset.
                    if (!CreateBodyReader(context, config, payload: true).TryReadInto(value))
                        return reader;
                    reader.Set(value);
                    break;
                case PayloadKind.Document:
                    if (!CreateBodyReader(context, config, payload: true).TryReadDocument(out var document))
                        return reader;
                    reader.Set(document);
                    break;
            }
            output.ReadMember(payload.Index, reader);
            return reader;
        }

        // The headers that start with the prefix, by name without it, or null when none does.
        private static Dictionary<string, string> PrefixHeaders(IWebResponseData response, string prefix)
        {
            Dictionary<string, string> headers = null;
#if !NETFRAMEWORK
            if (response is HttpClientResponseData data)
            {
                foreach (var header in data.HeaderValues)
                {
                    if (header.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        (headers ??= new Dictionary<string, string>())[header.Key.Substring(prefix.Length)] = header.Value;
                }
                return headers;
            }
#endif
            foreach (var name in response.GetHeaderNames())
            {
                if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    (headers ??= new Dictionary<string, string>())[name.Substring(prefix.Length)] = response.GetHeaderValue(name);
            }
            return headers;
        }

        /// <summary>Reads an error response into its exception: the code, the message and the body members.</summary>
        internal abstract AmazonServiceException ReadError(OperationSchema operation, UnmarshallerContext context, IClientConfig config, Exception innerException);

        /// <summary>The exception <see cref="ReadError"/> gives, with its members bound to headers and the status code read.</summary>
        internal sealed override AmazonServiceException UnmarshallException(OperationSchema operation, UnmarshallerContext context, IClientConfig config, Exception innerException)
        {
            var exception = ReadError(operation, context, config, innerException);
            if (exception is ISerializableStruct error)
                ReadBoundMembers(error.Schema.HttpResponseBindings, context.ResponseData, error, null);
            return exception;
        }

        /// <summary>
        /// Reads the members bound to a header, to the headers with a prefix, and to the status code. A header member is
        /// read only when the response has the header; a prefix headers member only when some header has the prefix.
        /// </summary>
        internal static void ReadBoundMembers(HttpBindingInfo info, IWebResponseData response, ISerializableStruct output, HttpMessageReader reader)
        {
            if (!info.HasHttpMessageMembers)
                return;

            var headerMembers = info.ResponseHeaderMembers;
            if (headerMembers != null)
                reader = ReadHeaderMembers(headerMembers, response, output, reader);

            var schema = info.Schema;
            foreach (var index in info.PrefixHeadersAndStatusMembers)
            {
                if (info.Routes[index] == HttpRoute.PrefixHeaders)
                {
                    var headers = PrefixHeaders(response, schema.Member(index).Http.PrefixHeaders);
                    if (headers == null)
                        continue;
                    reader ??= new HttpMessageReader();
                    reader.Set(headers);
                }
                else
                {
                    reader ??= new HttpMessageReader();
                    reader.Set(((int)response.StatusCode).ToString(CultureInfo.InvariantCulture));
                }
                output.ReadMember(index, reader);
            }
        }

        // The header members the response has a header for. A response usually has far fewer headers than its output has
        // header members, so its headers are looked up in the members when they can be enumerated without allocating.
        private static HttpMessageReader ReadHeaderMembers(Dictionary<string, int> headerMembers, IWebResponseData response, ISerializableStruct output, HttpMessageReader reader)
        {
#if !NETFRAMEWORK
            if (response is HttpClientResponseData data)
            {
                foreach (var header in data.HeaderValues)
                {
                    if (!headerMembers.TryGetValue(header.Key, out var index))
                        continue;
                    reader ??= new HttpMessageReader();
                    reader.Set(header.Value);
                    output.ReadMember(index, reader);
                }
                return reader;
            }
#endif
            foreach (var member in headerMembers)
            {
                if (!response.IsHeaderPresent(member.Key))
                    continue;
                reader ??= new HttpMessageReader();
                reader.Set(response.GetHeaderValue(member.Key));
                output.ReadMember(member.Value, reader);
            }
            return reader;
        }
    }
}
