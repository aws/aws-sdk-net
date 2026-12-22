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
using System.Text;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs.Json;
using Amazon.Runtime.Serde.Internal;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>What the JSON codec reads and writes for common shapes, and for the ways a body can name or leave out a member.</summary>
    [TestClass]
    public class JsonCodecTests
    {
        private static readonly JsonCodec Codec = new JsonCodec();
        private static readonly JsonCodec NamedCodec = new JsonCodec(new JsonCodecOptions { UseJsonName = true });

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void StringsIntegersBooleansStructuresAndListsReadFromJson()
        {
            var order = Read<Order>("{\"id\":\"o-1\",\"quantity\":3,\"paid\":true,\"shipTo\":{\"city\":\"Paris\"},\"tags\":[\"a\",\"b\"]}");

            Assert.AreEqual("o-1", order.Id);
            Assert.AreEqual(3, order.Quantity);
            Assert.AreEqual(true, order.Paid);
            Assert.AreEqual("Paris", order.ShipTo.City);
            CollectionAssert.AreEqual(new[] { "a", "b" }, order.Tags);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AMapOfStructuresReadsEachValueAsAStructure()
        {
            var order = Read<Order>("{\"lines\":{\"first\":{\"sku\":\"x\",\"count\":2},\"second\":{\"sku\":\"y\"}}}");

            Assert.AreEqual(2, order.Lines.Count);
            Assert.AreEqual("x", order.Lines["first"].Sku);
            Assert.AreEqual(2, order.Lines["first"].Count);
            Assert.AreEqual("y", order.Lines["second"].Sku);
            Assert.IsNull(order.Lines["second"].Count);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AMapKeyThatAppearsTwiceThrows()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Read<Order>("{\"lines\":{\"a\":{\"sku\":\"x\"},\"a\":{\"sku\":\"y\"}}}"));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("1762594202", 0)]
        [DataRow("1762594202.123", 123)]
        [DataRow("1762594202.1239", 123)]
        public void EpochSecondsAreReadToTheMillisecondWithoutRounding(string json, int milliseconds)
        {
            var stamp = Read<Stamp>("{\"when\":" + json + "}");

            Assert.AreEqual(new DateTime(2025, 11, 8, 9, 30, 2, milliseconds, DateTimeKind.Utc), stamp.When);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void StringsIntegersBooleansStructuresMapsAndListsWriteAsJson()
        {
            var order = new Order
            {
                Id = "o-1",
                Quantity = 3,
                Paid = true,
                ShipTo = new Address { City = "Paris" },
                Lines = new Dictionary<string, Line> { ["a"] = new Line { Sku = "x", Count = 2 } },
                Tags = new List<string> { "a", "b" },
            };

            Assert.AreEqual(
                "{\"id\":\"o-1\",\"quantity\":3,\"paid\":true,\"shipTo\":{\"city\":\"Paris\"},\"lines\":{\"a\":{\"sku\":\"x\",\"count\":2}},\"tags\":[\"a\",\"b\"]}",
                Write(order));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ANullStructureInAMapIsWrittenAsAnEmptyObject()
        {
            var order = new Order { Lines = new Dictionary<string, Line> { ["a"] = null } };

            Assert.AreEqual("{\"lines\":{\"a\":{}}}", Write(order));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void UnknownMembersAreSkippedWhateverTheirShape()
        {
            var order = Read<Order>("{\"extra\":{\"a\":[1,{\"b\":null}]},\"id\":\"o-1\",\"more\":[1,[2,3]],\"quantity\":2,\"flag\":true}");

            Assert.AreEqual("o-1", order.Id);
            Assert.AreEqual(2, order.Quantity);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NullMembersKeepTheirInitialValue()
        {
            var order = Read<Order>("{\"id\":null,\"quantity\":null,\"paid\":null,\"shipTo\":null,\"lines\":null,\"tags\":null}");

            Assert.IsNull(order.Id);
            Assert.IsNull(order.Quantity);
            Assert.IsNull(order.Paid);
            Assert.IsNull(order.ShipTo);
            Assert.IsNull(order.Lines);
            Assert.IsNull(order.Tags);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("\"true\"", true)]
        [DataRow("\"false\"", false)]
        [DataRow("\"\"", null)]
        public void ABooleanAsTextIsParsedAndAnEmptyOneIsNull(string json, bool? expected)
        {
            var order = Read<Order>("{\"paid\":" + json + "}");

            Assert.AreEqual(expected, order.Paid);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnEmptyBodyLeavesTheStructureUntouched()
        {
            var order = new Order { Id = "kept" };

            Assert.IsFalse(Codec.CreateReader(new MemoryStream()).TryReadInto(order));
            Assert.AreEqual("kept", order.Id);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("[{\"id\":\"x\"}]")]
        [DataRow("\"text\"")]
        public void AnArrayOrStringBodyIsSkippedAndSetsNothing(string body)
        {
            var order = new Order { Id = "kept" };

            Assert.IsTrue(Codec.CreateReader(new MemoryStream(Encoding.UTF8.GetBytes(body))).TryReadInto(order));
            Assert.AreEqual("kept", order.Id);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("null")]
        [DataRow("1 ")]
        [DataRow("true")]
        public void ANullNumberOrBooleanBodyThrows(string body)
        {
            Assert.ThrowsExactly<Amazon.Runtime.AmazonClientException>(() => Codec.CreateReader(new MemoryStream(Encoding.UTF8.GetBytes(body))).TryReadInto(new Order()));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnEmptyObjectSetsNothing()
        {
            var order = Read<Order>("{}");

            Assert.IsNull(order.Id);
            Assert.IsNull(order.Tags);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void MembersWhoseNamesShareTheirFirstSevenBytesAreToldApart()
        {
            var value = Read<SharedPrefix>("{\"abcdefg_two\":\"2\",\"abcdefg_one\":\"1\",\"abcdefg_six\":\"unknown\"}");

            Assert.AreEqual("1", value.One);
            Assert.AreEqual("2", value.Two);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnEscapedMemberNameMatchesItsMember()
        {
            var order = Read<Order>("{\"\\u0069d\":\"o-1\",\"shi\\u0070To\":{\"city\":\"Paris\"}}");

            Assert.AreEqual("o-1", order.Id);
            Assert.AreEqual("Paris", order.ShipTo.City);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheJsonNameIsReadAndWrittenOnlyWhenTheCodecIsToldTo()
        {
            const string json = "{\"ItemName\":\"n\",\"item_name\":\"other\"}";

            Assert.AreEqual("n", Read<Renamed>(json).ItemName);
            Assert.AreEqual("other", Read<Renamed>(json, NamedCodec).ItemName);

            Assert.AreEqual("{\"ItemName\":\"n\"}", Write(new Renamed { ItemName = "n" }));
            Assert.AreEqual("{\"item_name\":\"n\"}", Write(new Renamed { ItemName = "n" }, NamedCodec));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnUnsetIdempotencyTokenIsWrittenAsAGuid()
        {
            var member = new MemberSchema("token", Prelude.String) { IdempotencyToken = true };

            var json = WriteMember(member, writer => writer.WriteString(member, null));

            Assert.IsTrue(Guid.TryParse(json.Substring("{\"token\":\"".Length, 36), out _), json);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow(double.NaN, "\"NaN\"")]
        [DataRow(double.PositiveInfinity, "\"Infinity\"")]
        [DataRow(double.NegativeInfinity, "\"-Infinity\"")]
        [DataRow(1.5, "1.5")]
        public void ADoubleWritesAsANumberOrAsTheNameOfASpecialValue(double value, string expected)
        {
            var member = new MemberSchema("d", Prelude.Double);

            Assert.AreEqual("{\"d\":" + expected + "}", WriteMember(member, writer => writer.WriteDouble(member, value)));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow(float.NaN, "\"NaN\"")]
        [DataRow(float.PositiveInfinity, "\"Infinity\"")]
        [DataRow(float.NegativeInfinity, "\"-Infinity\"")]
        [DataRow(2.5f, "2.5")]
        public void AFloatWritesAsANumberOrAsTheNameOfASpecialValue(float value, string expected)
        {
            var member = new MemberSchema("f", Prelude.Float);

            Assert.AreEqual("{\"f\":" + expected + "}", WriteMember(member, writer => writer.WriteFloat(member, value)));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ATimestampInAFormatTheCodecCannotWriteThrows()
        {
            var member = new MemberSchema("when", Prelude.Timestamp) { TimestampFormat = (TimestampFormat)999 };

            Assert.ThrowsExactly<NotSupportedException>(() => WriteMember(member, writer => writer.WriteTimestamp(member, DateTime.UtcNow)));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ABlobWritesAsBase64WhetherOrNotItsStreamExposesItsBuffer()
        {
            var bytes = new byte[] { 1, 2, 3, 4, 5, 250 };

            foreach (var stream in new[] { new MemoryStream(bytes), new MemoryStream(bytes, 0, bytes.Length, false, true) })
            {
                var member = new MemberSchema("B", Prelude.Blob);

                Assert.AreEqual("{\"B\":\"AQIDBAX6\"}", WriteMember(member, writer => writer.WriteBlob(member, stream)));
            }
        }

        private static T Read<T>(string json, JsonCodec codec = null) where T : class, ISerializableStruct, new() =>
            (codec ?? Codec).FromBytes<T>(Encoding.UTF8.GetBytes(json));

        private static string Write(ISerializableStruct value, JsonCodec codec = null) => Encoding.UTF8.GetString((codec ?? Codec).ToBytes(value));

        // The JSON of a structure with this one member, written by the callback.
        private static string WriteMember(MemberSchema member, Action<ShapeWriter> write) =>
            Write(new SingleMember(new StructureSchema("Single") { Members = [member] }, write));

        private sealed class SingleMember : ISerializableStruct
        {
            private readonly StructureSchema _schema;
            private readonly Action<ShapeWriter> _write;

            public SingleMember(StructureSchema schema, Action<ShapeWriter> write)
            {
                _schema = schema;
                _write = write;
            }

            StructureSchema ISerializableStruct.Schema => _schema;

            void ISerializableStruct.Write(ShapeWriter writer) => _write(writer);

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        private sealed class Order : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Order")
            {
                Create = static () => new Order(),
                Members =
                [
                    new MemberSchema("id", Prelude.String),
                    new MemberSchema("quantity", Prelude.Integer),
                    new MemberSchema("paid", Prelude.Boolean),
                    new MemberSchema("shipTo", Address.ShapeSchema),
                    new MemberSchema("lines", new MapSchema<Line>("Lines", Line.ShapeSchema)),
                    new MemberSchema("tags", new ListSchema<string>("Tags", Prelude.String)),
                ],
            };

            public string Id { get; set; }
            public int? Quantity { get; set; }
            public bool? Paid { get; set; }
            public Address ShipTo { get; set; }
            public Dictionary<string, Line> Lines { get; set; }
            public List<string> Tags { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Id != null) writer.WriteString(ShapeSchema.Member(0), Id);
                if (Quantity.HasValue) writer.WriteInteger(ShapeSchema.Member(1), Quantity.Value);
                if (Paid.HasValue) writer.WriteBoolean(ShapeSchema.Member(2), Paid.Value);
                if (ShipTo != null) writer.WriteStruct(ShapeSchema.Member(3), ShipTo);
                if (Lines != null) writer.WriteStructMap(ShapeSchema.Member(4), Lines);
                if (Tags != null) writer.WriteStringList(ShapeSchema.Member(5), Tags);
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                switch (index)
                {
                    case 0: Id = reader.ReadString(ShapeSchema.Member(0)); break;
                    case 1: Quantity = reader.ReadInteger(ShapeSchema.Member(1)); break;
                    case 2: Paid = reader.ReadBoolean(ShapeSchema.Member(2)); break;
                    case 3: ShipTo = reader.ReadStruct<Address>(ShapeSchema.Member(3)); break;
                    case 4: Lines = reader.ReadMap<Line>(ShapeSchema.Member(4)); break;
                    case 5: Tags = reader.ReadList<string>(ShapeSchema.Member(5)); break;
                }
            }
        }

        private sealed class Stamp : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Stamp")
            {
                Create = static () => new Stamp(),
                Members = [new MemberSchema("when", Prelude.Timestamp)],
            };

            public DateTime? When { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0) When = reader.ReadTimestamp(ShapeSchema.Member(0));
            }
        }

        private sealed class Address : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Address")
            {
                Create = static () => new Address(),
                Members = [new MemberSchema("city", Prelude.String)],
            };

            public string City { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (City != null) writer.WriteString(ShapeSchema.Member(0), City);
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0) City = reader.ReadString(ShapeSchema.Member(0));
            }
        }

        private sealed class Line : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Line")
            {
                Create = static () => new Line(),
                Members = [new MemberSchema("sku", Prelude.String), new MemberSchema("count", Prelude.Integer)],
            };

            public string Sku { get; set; }
            public int? Count { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Sku != null) writer.WriteString(ShapeSchema.Member(0), Sku);
                if (Count.HasValue) writer.WriteInteger(ShapeSchema.Member(1), Count.Value);
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                switch (index)
                {
                    case 0: Sku = reader.ReadString(ShapeSchema.Member(0)); break;
                    case 1: Count = reader.ReadInteger(ShapeSchema.Member(1)); break;
                }
            }
        }

        private sealed class Renamed : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Renamed")
            {
                Create = static () => new Renamed(),
                Members = [new MemberSchema("ItemName", Prelude.String) { Json = new() { Name = "item_name" } }],
            };

            public string ItemName { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (ItemName != null) writer.WriteString(ShapeSchema.Member(0), ItemName);
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0) ItemName = reader.ReadString(ShapeSchema.Member(0));
            }
        }

        // Both names are 11 bytes and start with the same 7, so they have the same key.
        private sealed class SharedPrefix : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("SharedPrefix")
            {
                Create = static () => new SharedPrefix(),
                Members = [new MemberSchema("abcdefg_one", Prelude.String), new MemberSchema("abcdefg_two", Prelude.String)],
            };

            public string One { get; set; }
            public string Two { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                switch (index)
                {
                    case 0: One = reader.ReadString(ShapeSchema.Member(0)); break;
                    case 1: Two = reader.ReadString(ShapeSchema.Member(1)); break;
                }
            }
        }
    }
}
