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
using System.IO;
using System.Numerics;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Serde.Internal;

namespace Amazon.Runtime.Serde
{
    /// <summary>
    /// Reads shape values from one wire format. The reader walks the body and calls
    /// <see cref="ISerializableStruct.ReadMember"/> once per non-null member it finds, skipping unknown ones; the
    /// model answers with the Read method for the member's type. Structures, lists and maps are filled before
    /// ReadMember is called, so the model never iterates the wire.
    /// </summary>
    /// <remarks>
    /// Anyone can implement a reader for another format. To keep existing implementations working, a member added after
    /// the first release is virtual and has a default, never abstract.
    /// </remarks>
    public abstract class ShapeReader
    {
        /// <summary>Reads the document root into <paramref name="target"/> (the operation response). An empty document leaves it untouched.</summary>
        public abstract void ReadInto(ISerializableStruct target);

        /// <summary>
        /// Reads the document root into <paramref name="target"/> as <see cref="ReadInto"/> does, and says whether there
        /// was a body to read. False for an empty body, which leaves the target untouched: a structure payload
        /// that isn't in the response stays unset.
        /// </summary>
        public virtual bool TryReadInto(ISerializableStruct target)
        {
            ReadInto(target);
            return true;
        }

        /// <summary>
        /// Reads the whole body as a document, for a response whose <c>httpPayload</c> is a document. False for an
        /// empty body.
        /// </summary>
        public virtual bool TryReadDocument(out Document document)
        {
            throw new NotSupportedException($"{GetType().Name} does not read a document as the whole body.");
        }

        internal const string LastKnownLocationKey = "Amazon.Runtime.Serde.LastKnownLocation";

        /// <summary>
        /// Where in the body the read that threw <paramref name="e"/> failed, in the form
        /// <see cref="AmazonUnmarshallingException.LastKnownLocation"/> has on the generated unmarshallers; null when the
        /// reader recorded none.
        /// </summary>
        internal static string LastKnownLocation(Exception e) => e.Data[LastKnownLocationKey] as string;

        public abstract bool? ReadBoolean(MemberSchema member);
        public abstract sbyte? ReadByte(MemberSchema member);
        public abstract short? ReadShort(MemberSchema member);
        public abstract int? ReadInteger(MemberSchema member);
        public abstract long? ReadLong(MemberSchema member);
        public abstract float? ReadFloat(MemberSchema member);
        public abstract double? ReadDouble(MemberSchema member);
        public abstract BigInteger? ReadBigInteger(MemberSchema member);
        public abstract BigDecimal? ReadBigDecimal(MemberSchema member);
        public abstract string ReadString(MemberSchema member);
        public abstract MemoryStream ReadBlob(MemberSchema member);
        public abstract DateTime? ReadTimestamp(MemberSchema member);
        public abstract Document ReadDocument(MemberSchema member);

        /// <summary>The structure or union the reader built with its schema's Create.</summary>
        public abstract T ReadStruct<T>(MemberSchema member) where T : class, ISerializableStruct;

        /// <summary><typeparamref name="T"/> is the element type the model declares: a scalar, a model type or another collection.</summary>
        public abstract List<T> ReadList<T>(MemberSchema member);
        public abstract Dictionary<string, TValue> ReadMap<TValue>(MemberSchema member);

        /// <summary>A <c>streaming</c> payload; see <see cref="ShapeWriter.WriteStream"/>.</summary>
        public virtual Stream ReadStream(MemberSchema member)
        {
            throw new NotSupportedException($"{GetType().Name} does not read streaming member '{member?.Name}'; streaming payloads are bound by the protocol.");
        }
    }
}
