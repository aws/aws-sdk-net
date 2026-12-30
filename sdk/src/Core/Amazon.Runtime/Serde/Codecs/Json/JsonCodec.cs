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
using System.Text;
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

        /// <summary>
        /// A convenience that returns the JSON of <paramref name="shape"/> as a string, for example to log it. It builds the
        /// whole document in memory and then copies it into the string; to send or store the JSON, write it to the
        /// destination stream with <see cref="Codec.Serialize(ISerializableStruct, Stream)"/> instead.
        /// </summary>
        public string Serialize(ISerializableStruct shape)
        {
            using (var output = new MemoryStream())
            {
                Serialize(shape, output);
                return Encoding.UTF8.GetString(output.GetBuffer(), 0, (int)output.Length);
            }
        }

        /// <summary>
        /// A convenience that reads JSON already held in a string into a new <typeparamref name="T"/>. It first copies the
        /// whole string into UTF-8 bytes; when the JSON comes from a stream, pass the stream to
        /// <see cref="Codec.Deserialize{T}(Stream)"/> instead of reading it into a string.
        /// </summary>
        public T Deserialize<T>(string json) where T : class, ISerializableStruct, new()
        {
            return Deserialize<T>(Encoding.UTF8.GetBytes(json));
        }

        /// <summary>
        /// A convenience that reads JSON already held in UTF-8 bytes into a new <typeparamref name="T"/>. The array is read
        /// in place, not copied; when the JSON comes from a stream, pass the stream to
        /// <see cref="Codec.Deserialize{T}(Stream)"/> instead of reading it into an array.
        /// </summary>
        public T Deserialize<T>(byte[] json) where T : class, ISerializableStruct, new()
        {
            using (var input = new MemoryStream(json, writable: false))
            {
                return Deserialize<T>(input);
            }
        }
    }
}
