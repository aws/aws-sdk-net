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

using System.Buffers;
using System.IO;
using Amazon.Runtime.Internal.Util;

namespace Amazon.Runtime.Serde.Codecs.Json
{
    /// <summary>
    /// The JSON body format shared by awsJson1_0, awsJson1_1 and restJson1.
    /// </summary>
    public sealed class JsonCodec : Codec
    {
        private readonly TimestampFormat _defaultTimestampFormat;
        private readonly bool _useJsonName;
        private readonly bool _skipsResponseBoundMembers;

        /// <param name="options">The codec's settings; null for the defaults.</param>
        public JsonCodec(JsonCodecOptions options = null)
        {
            options = options ?? new JsonCodecOptions();
            _defaultTimestampFormat = options.DefaultTimestampFormat;
            _useJsonName = options.UseJsonName;
            _skipsResponseBoundMembers = options.SkipsResponseBoundMembers;
        }

        public override ShapeWriter CreateWriter(IBufferWriter<byte> output)
        {
            return new JsonShapeWriter(output, _defaultTimestampFormat, _useJsonName);
        }

        public override ShapeWriter CreateWriter(Stream output)
        {
            return new JsonShapeWriter(output, _defaultTimestampFormat, _useJsonName);
        }

        public override ShapeReader CreateReader(Stream input)
        {
            return CreateReader(input, JsonConstants.JsonMaxDepth);
        }

        /// <summary>
        /// A reader that allows <paramref name="maxDepth"/> levels of nesting, for a client's <c>JsonMaxDepth</c>. A
        /// <paramref name="payload"/> body is an <c>httpPayload</c> member's structure, so every member is read from it.
        /// </summary>
        internal ShapeReader CreateReader(Stream input, int maxDepth, bool payload = false)
        {
            return new JsonShapeReader(input, maxDepth, _defaultTimestampFormat, _useJsonName, _skipsResponseBoundMembers && !payload);
        }
    }
}
