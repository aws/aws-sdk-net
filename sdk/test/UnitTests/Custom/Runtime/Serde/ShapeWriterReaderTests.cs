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
using Amazon.Runtime.Serde;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Amazon.Runtime.Serde.Internal;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// What <see cref="ShapeWriter"/> and <see cref="ShapeReader"/> do in the base class, whatever the format: the list
    /// helpers, the blob conversion, and the streaming defaults. A recording writer stands in for a format.
    /// </summary>
    [TestClass]
    public class ShapeWriterReaderTests
    {
        private static readonly byte[] Bytes = { 1, 2, 3, 4, 5, 250 };

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ListHelpersWriteStartThenElementsThenEnd()
        {
            var strings = new MemberSchema("Strings", new ListSchema<string>("StringList", Prelude.String));
            var doubles = new MemberSchema("Doubles", new ListSchema<double>("DoubleList", Prelude.Double));
            var blobs = new MemberSchema("Blobs", new ListSchema<MemoryStream>("BlobList", Prelude.Blob));
            var structs = new MemberSchema("Things", new ListSchema<Thing>("ThingList", Thing.ShapeSchema));
            var writer = new RecordingWriter();

            writer.WriteStringList(strings, new List<string> { "a", "b" });
            writer.WriteDoubleList(doubles, new List<double> { 1.5 });
            writer.WriteBlobList(blobs, new List<MemoryStream> { new MemoryStream(Bytes) });
            writer.WriteStructList(structs, new List<Thing> { new Thing() });

            CollectionAssert.AreEqual(new[]
            {
                "StartList Strings 2", "String member a", "String member b", "EndList",
                "StartList Doubles 1", "Double member 1.5", "EndList",
                "StartList Blobs 1", "Blob member 6", "EndList",
                "StartList Things 1", "Struct member", "EndList",
            }, writer.Calls);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void BlobFromMemoryStreamIsTheWholeContent()
        {
            var member = new MemberSchema("B", Prelude.Blob);

            // Exposed buffer: its segment, whatever the position; the position is left alone.
            var exposed = new MemoryStream();
            exposed.Write(Bytes, 0, Bytes.Length);
            exposed.Position = 2;
            AssertBlob(member, exposed, Bytes);
            Assert.AreEqual(2, exposed.Position);

            // Exposed segment of a larger array: only the segment.
            var padded = new byte[] { 9, 9, 1, 2, 3, 9 };
            AssertBlob(member, new MemoryStream(padded, 2, 3, false, true), new byte[] { 1, 2, 3 });

            // Hidden buffer: rewound and read whole, which leaves the position at the end.
            var hidden = new MemoryStream(Bytes);
            hidden.Position = 3;
            AssertBlob(member, hidden, Bytes);
            Assert.AreEqual(Bytes.Length, hidden.Position);

            AssertBlob(member, new MemoryStream(), Array.Empty<byte>());
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void WriteStreamAndReadStreamThrowUnlessAProtocolHandlesThem()
        {
            var member = new MemberSchema("Body", Prelude.Blob) { Http = new() { Payload = true }, Streaming = new() { IsStreaming = true } };

            var write = Assert.ThrowsExactly<NotSupportedException>(() => new RecordingWriter().WriteStream(member, Stream.Null));
            StringAssert.Contains(write.Message, "'Body'");
            var read = Assert.ThrowsExactly<NotSupportedException>(() => new EmptyReader().ReadStream(member));
            StringAssert.Contains(read.Message, "'Body'");
        }

        private static void AssertBlob(MemberSchema member, MemoryStream stream, byte[] expected)
        {
            var writer = new RecordingWriter();
            writer.WriteBlob(member, stream);
            CollectionAssert.AreEqual(expected, writer.LastBlob);
        }

        // A structure with no members; the list helper writes it as one struct element.
        private sealed class Thing : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Thing") { Create = static () => new Thing() };

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        // Records the calls the base class helpers make, by member name ("member" for a list element).
        private sealed class RecordingWriter : ShapeWriter
        {
            public List<string> Calls { get; } = new List<string>();

            public byte[] LastBlob { get; private set; }

            public override void Flush() { }
            protected override void Dispose(bool disposing) { }

            public override void WriteStruct(MemberSchema member, ISerializableStruct value) => Calls.Add($"Struct {member.Name}");
            public override void WriteStartList(MemberSchema member, int count) => Calls.Add($"StartList {member.Name} {count}");
            public override void WriteEndList() => Calls.Add("EndList");
            public override void WriteStartMap(MemberSchema member, int count) => Calls.Add($"StartMap {member.Name} {count}");
            public override void WriteKey(string key) => Calls.Add($"Key {key}");
            public override void WriteEndMap() => Calls.Add("EndMap");
            public override void WriteStringMap(MemberSchema member, Dictionary<string, string> values) => Calls.Add($"StringMap {member.Name}");
            public override void WriteStructMap<T>(MemberSchema member, Dictionary<string, T> values) => Calls.Add($"StructMap {member.Name}");
            public override void WriteBoolean(MemberSchema member, bool value) => Calls.Add($"Boolean {member.Name} {value}");
            public override void WriteByte(MemberSchema member, sbyte value) => Calls.Add($"Byte {member.Name} {value}");
            public override void WriteShort(MemberSchema member, short value) => Calls.Add($"Short {member.Name} {value}");
            public override void WriteInteger(MemberSchema member, int value) => Calls.Add($"Integer {member.Name} {value}");
            public override void WriteLong(MemberSchema member, long value) => Calls.Add($"Long {member.Name} {value}");
            public override void WriteFloat(MemberSchema member, float value) => Calls.Add($"Float {member.Name} {value.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            public override void WriteDouble(MemberSchema member, double value) => Calls.Add($"Double {member.Name} {value.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            public override void WriteBigInteger(MemberSchema member, BigInteger value) => Calls.Add($"BigInteger {member.Name} {value}");
            public override void WriteBigDecimal(MemberSchema member, BigDecimal value) => Calls.Add($"BigDecimal {member.Name}");
            public override void WriteString(MemberSchema member, string value) => Calls.Add($"String {member.Name} {value}");

            public override void WriteBlob(MemberSchema member, ReadOnlySpan<byte> value)
            {
                LastBlob = value.ToArray();
                Calls.Add($"Blob {member.Name} {value.Length}");
            }

            public override void WriteTimestamp(MemberSchema member, DateTime value) => Calls.Add($"Timestamp {member.Name}");
            public override void WriteDocument(MemberSchema member, Document value) => Calls.Add($"Document {member.Name}");
            public override void WriteNull(MemberSchema member) => Calls.Add($"Null {member.Name}");
        }

        private sealed class EmptyReader : ShapeReader
        {
            public override void ReadInto(ISerializableStruct target) { }
            public override bool? ReadBoolean(MemberSchema member) => null;
            public override sbyte? ReadByte(MemberSchema member) => null;
            public override short? ReadShort(MemberSchema member) => null;
            public override int? ReadInteger(MemberSchema member) => null;
            public override long? ReadLong(MemberSchema member) => null;
            public override float? ReadFloat(MemberSchema member) => null;
            public override double? ReadDouble(MemberSchema member) => null;
            public override BigInteger? ReadBigInteger(MemberSchema member) => null;
            public override BigDecimal? ReadBigDecimal(MemberSchema member) => null;
            public override string ReadString(MemberSchema member) => null;
            public override MemoryStream ReadBlob(MemberSchema member) => null;
            public override DateTime? ReadTimestamp(MemberSchema member) => null;
            public override Document ReadDocument(MemberSchema member) => default;
            public override T ReadStruct<T>(MemberSchema member) => null;
            public override List<T> ReadList<T>(MemberSchema member) => null;
            public override Dictionary<string, TValue> ReadMap<TValue>(MemberSchema member) => null;
        }
    }
}
