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
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Serde.Internal;

namespace Amazon.Runtime.Serde
{
    /// <summary>
    /// Writes shape values to one wire format: one method per Smithy type, plus start and end calls for collections.
    /// The member is null for the document root, and is the collection's member for a list element or map key or
    /// value; those have no name.
    /// </summary>
    /// <remarks>
    /// Anyone can implement a writer for another format. To keep existing implementations working, a member added after
    /// the first release is virtual and has a default, never abstract.
    /// </remarks>
    public abstract class ShapeWriter : IDisposable
    {
        /// <summary>Pushes buffered output to the destination.</summary>
        public abstract void Flush();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected abstract void Dispose(bool disposing);

        #region Aggregates

        /// <summary>
        /// Writes the whole body: a structure that is the <c>httpPayload</c> member <paramref name="payload"/>, or, for a
        /// null value, an unset payload. For JSON it is the object (an empty one for null); a format whose document
        /// has a named root (XML) names it after the member and sends nothing for null.
        /// </summary>
        public virtual void WriteRoot(MemberSchema payload, ISerializableStruct value) => WriteStruct(null, value);

        /// <summary>Writes a structure or union: its start, <see cref="ISerializableStruct.Write"/>, its end.</summary>
        public abstract void WriteStruct(MemberSchema member, ISerializableStruct value);

        /// <summary><paramref name="count"/> lets definite-length formats (CBOR) write the length up front.</summary>
        public abstract void WriteStartList(MemberSchema member, int count);
        public abstract void WriteEndList();
        public abstract void WriteStartMap(MemberSchema member, int count);
        public abstract void WriteKey(string key);
        public abstract void WriteEndMap();

        // Each format writes maps itself; JSON puts a key and its value out in one call.
        public abstract void WriteStringMap(MemberSchema member, Dictionary<string, string> values);
        public abstract void WriteStructMap<T>(MemberSchema member, Dictionary<string, T> values) where T : ISerializableStruct;

        public virtual void WriteStringList(MemberSchema member, List<string> values)
        {
            var element = member.ListMember;
            WriteStartList(member, values.Count);
            foreach (var value in values)
            {
                WriteString(element, value);
            }
            WriteEndList();
        }

        public void WriteDoubleList(MemberSchema member, List<double> values)
        {
            var element = member.ListMember;
            WriteStartList(member, values.Count);
            foreach (var value in values)
            {
                WriteDouble(element, value);
            }
            WriteEndList();
        }

        public void WriteBlobList(MemberSchema member, List<MemoryStream> values)
        {
            var element = member.ListMember;
            WriteStartList(member, values.Count);
            foreach (var value in values)
            {
                WriteBlob(element, value);
            }
            WriteEndList();
        }

        public void WriteStructList<T>(MemberSchema member, List<T> values) where T : ISerializableStruct
        {
            var element = member.ListMember;
            WriteStartList(member, values.Count);
            foreach (var value in values)
            {
                WriteStruct(element, value);
            }
            WriteEndList();
        }

        #endregion

        #region Simple types

        public abstract void WriteBoolean(MemberSchema member, bool value);
        public abstract void WriteByte(MemberSchema member, sbyte value);
        public abstract void WriteShort(MemberSchema member, short value);
        public abstract void WriteInteger(MemberSchema member, int value);
        public abstract void WriteLong(MemberSchema member, long value);
        public abstract void WriteFloat(MemberSchema member, float value);
        public abstract void WriteDouble(MemberSchema member, double value);
        public abstract void WriteBigInteger(MemberSchema member, BigInteger value);
        public abstract void WriteBigDecimal(MemberSchema member, BigDecimal value);
        public abstract void WriteString(MemberSchema member, string value);

        /// <summary>The bytes are only valid for the duration of the call; a writer that needs them later copies them.</summary>
        public abstract void WriteBlob(MemberSchema member, ReadOnlySpan<byte> value);

        /// <summary>
        /// Writes the stream's whole content, whatever its position. A stream that
        /// doesn't expose its buffer is rewound and read, which leaves its position at the end.
        /// </summary>
        public virtual void WriteBlob(MemberSchema member, MemoryStream value)
        {
            if (value.TryGetBuffer(out var buffer))
            {
                WriteBlob(member, new ReadOnlySpan<byte>(buffer.Array, buffer.Offset, buffer.Count));
                return;
            }

            var length = (int)value.Length;
            var array = ArrayPool<byte>.Shared.Rent(length);
            try
            {
                value.Position = 0;
                // A MemoryStream returns the whole requested count in one Read.
                value.Read(array, 0, length);
                WriteBlob(member, new ReadOnlySpan<byte>(array, 0, length));
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(array);
            }
        }

        public abstract void WriteTimestamp(MemberSchema member, DateTime value);
        public abstract void WriteDocument(MemberSchema member, Document value);

        /// <summary>A null element of a sparse list or map.</summary>
        public abstract void WriteNull(MemberSchema member);

        /// <summary>
        /// A <c>streaming</c> payload, sent without buffering. Streaming members are always <c>httpPayload</c>, so the
        /// HTTP binding layer handles them and a body writer never receives one.
        /// </summary>
        public virtual void WriteStream(MemberSchema member, Stream value)
        {
            throw new NotSupportedException($"{GetType().Name} does not write streaming member '{member?.Name}'; streaming payloads are bound by the protocol.");
        }

        #endregion
    }
}
