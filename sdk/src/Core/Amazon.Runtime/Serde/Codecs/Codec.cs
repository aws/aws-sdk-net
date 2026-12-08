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

namespace Amazon.Runtime.Serde.Codecs
{
    /// <summary>
    /// A body format: creates the writer and reader for it. <see cref="Serialize"/> and <see cref="Deserialize{T}"/>
    /// are for callers that only need the body.
    /// </summary>
    /// <remarks>
    /// Anyone can implement a codec for another format. A member added after the first release is virtual and has a
    /// default, never abstract, so existing implementations keep working.
    /// </remarks>
    public abstract class Codec
    {
        public abstract ShapeWriter CreateWriter(IBufferWriter<byte> output);
        public abstract ShapeWriter CreateWriter(Stream output);

        /// <summary>Response bodies are read incrementally from the stream, not buffered.</summary>
        public abstract ShapeReader CreateReader(Stream input);

        /// <summary>Writes <paramref name="shape"/> to <paramref name="output"/> as one document. The stream stays open.</summary>
        public void Serialize(ISerializableStruct shape, Stream output)
        {
            using (var writer = CreateWriter(output))
            {
                writer.WriteStruct(null, shape);
                writer.Flush();
            }
        }

        /// <summary>Reads one document from <paramref name="input"/> into a new <typeparamref name="T"/>.</summary>
        public T Deserialize<T>(Stream input) where T : class, ISerializableStruct, new()
        {
            var value = new T();
            CreateReader(input).ReadInto(value);
            return value;
        }
    }
}
