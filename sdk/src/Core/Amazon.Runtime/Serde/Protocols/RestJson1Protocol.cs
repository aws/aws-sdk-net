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

        private static JsonUnmarshallerContext AsJson(UnmarshallerContext context)
        {
            return context as JsonUnmarshallerContext ?? throw new AmazonClientException("Unsupported UnmarshallerContext.");
        }

        internal override Stream OpenBody(UnmarshallerContext context) => AsJson(context).Stream;

        internal override ShapeReader CreateBodyReader(UnmarshallerContext context, bool payload)
        {
            var json = AsJson(context);
            return JsonCodec.CreateReader(json.Stream, json.JsonMaxDepth, payload);
        }

        internal override AmazonServiceException ReadError(OperationSchema operation, UnmarshallerContext context, Exception innerException, HttpStatusCode statusCode)
        {
            return JsonErrors.Unmarshall(operation, AsJson(context), innerException, statusCode, JsonCodec);
        }
    }
}
