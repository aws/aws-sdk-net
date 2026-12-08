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
using System.Numerics;
using System.Text;
using System.Text.Json;
using AWSSDK_DotNet.UnitTests;
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Documents.Internal.Transform;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs;
using Amazon.Runtime.Serde.Codecs.Json;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Amazon.Runtime.Serde.Internal;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The JSON codec against the generated unmarshallers, for byte, short, bigInteger, bigDecimal and document: the same
    /// input must give the same value, or an exception of the same type. Also the JSON the codec writes for those types,
    /// and a union member.
    /// </summary>
    [TestClass]
    public class JsonCodecParityTests
    {
        private static readonly JsonCodec Codec = new JsonCodec();

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("5")]
        [DataRow("-128")]
        [DataRow("127")]
        [DataRow("\"12\"")]
        [DataRow("\"-7\"")]
        [DataRow("200")]
        [DataRow("-129")]
        [DataRow("1.5")]
        [DataRow("1e2")]
        [DataRow("true")]
        [DataRow("\"\"")]
        [DataRow("\"x\"")]
        public void ByteReadsAsTheUnmarshallerReadsIt(string json)
        {
            AssertSameRead(json, "small", value => value.Small, NullableSByteUnmarshaller.Instance);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("300")]
        [DataRow("-32768")]
        [DataRow("32767")]
        [DataRow("\"123\"")]
        [DataRow("40000")]
        [DataRow("-40000")]
        [DataRow("2.5")]
        [DataRow("1e2")]
        [DataRow("false")]
        [DataRow("\"x\"")]
        public void ShortReadsAsTheUnmarshallerReadsIt(string json)
        {
            AssertSameRead(json, "short", value => value.Short, NullableShortUnmarshaller.Instance);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("0")]
        [DataRow("123456789012345678901234567890")]
        [DataRow("-98765432109876543210987654321")]
        [DataRow("\"123456789012345678901234567890\"")]
        [DataRow("1.5")]
        [DataRow("1e3")]
        [DataRow("true")]
        [DataRow("\"x\"")]
        public void BigIntegerReadsAsTheUnmarshallerReadsIt(string json)
        {
            AssertSameRead(json, "big", value => value.Big, NullableBigIntegerUnmarshaller.Instance);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("1.50")]
        [DataRow("0")]
        [DataRow("-0.001")]
        [DataRow("123456789012345678901234567890.123456789")]
        [DataRow("\"2.500\"")]
        [DataRow("1e3")]
        [DataRow("-1.5E-7")]
        [DataRow("true")]
        [DataRow("\"x\"")]
        public void BigDecimalReadsAsTheUnmarshallerReadsIt(string json)
        {
            AssertSameRead(json, "precise", value => value.Precise, NullableBigDecimalUnmarshaller.Instance);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("{\"a\":[1,2.5,null,\"x\",true,{\"b\":null}],\"large\":12345678901234,\"n\":null,\"e\":{}}")]
        [DataRow("[]")]
        [DataRow("[[],[null]]")]
        [DataRow("\"text\"")]
        [DataRow("3000000000")]
        [DataRow("1.5e300")]
        [DataRow("-7")]
        [DataRow("false")]
        public void DocumentReadsAsTheUnmarshallerReadsIt(string json)
        {
            AssertSameRead(json, "doc", value => DocumentJson(value.Doc), DocumentUnmarshaller.Instance, DocumentJson);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NullDocumentMemberIsTheNullDocument()
        {
            // The reader skips a null member; the property's default is the null document the unmarshaller returns.
            var value = Read("{\"doc\":null}");

            Assert.IsTrue(value.Doc.IsNull());
            Assert.AreEqual(UnmarshallJson(DocumentUnmarshaller.Instance, "null"), value.Doc);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ListsAndMapsReadTheirElementsWithTheirElementTypes()
        {
            var value = Read("{\"bytes\":[1,\"2\",-3],\"sparseShorts\":[1,null,\"3\"],\"docs\":[null,{\"k\":[1]}],\"decimals\":{\"a\":1.50,\"b\":\"2\"}}");

            CollectionAssert.AreEqual(new List<sbyte> { 1, 2, -3 }, value.Bytes);
            CollectionAssert.AreEqual(new List<short?> { 1, null, 3 }, value.SparseShorts);
            CollectionAssert.AreEqual(new[] { "null", "{\"k\":[1]}" }, value.Docs.ConvertAll(DocumentJson));
            Assert.AreEqual("1.50", StringUtils.FromBigDecimal(value.Decimals["a"]));
            Assert.AreEqual("2", StringUtils.FromBigDecimal(value.Decimals["b"]));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NumbersDocumentsAndCollectionsWriteAsJson()
        {
            var value = new Numbers
            {
                Small = -5,
                Short = 300,
                Big = BigInteger.Parse("123456789012345678901234567890", CultureInfo.InvariantCulture),
                Precise = BigDecimal.Parse("1.50", CultureInfo.InvariantCulture),
                Doc = new Document(new Dictionary<string, Document>
                {
                    ["a"] = new Document(new List<Document> { new Document(1), new Document(2.5), new Document(), new Document("x") }),
                    ["b"] = new Document(true),
                    ["c"] = new Document(12345678901234L),
                }),
                Bytes = new List<sbyte> { 1, -2, 127 },
                SparseShorts = new List<short?> { 1, null, 3 },
                Docs = new List<Document> { new Document("y"), new Document() },
                Decimals = new Dictionary<string, BigDecimal> { ["d"] = BigDecimal.Parse("-0.001", CultureInfo.InvariantCulture) },
            };

            Assert.AreEqual(
                "{\"small\":-5,\"short\":300,\"big\":123456789012345678901234567890,\"precise\":1.50," +
                "\"doc\":{\"a\":[1,2.5,null,\"x\"],\"b\":true,\"c\":12345678901234}," +
                "\"bytes\":[1,-2,127],\"sparseShorts\":[1,null,3],\"docs\":[\"y\",null],\"decimals\":{\"d\":-0.001}}",
                Encoding.UTF8.GetString(Codec.ToBytes(value)));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void WrittenValuesReadBack()
        {
            var value = new Numbers
            {
                Small = sbyte.MinValue,
                Short = short.MaxValue,
                Big = BigInteger.Parse("-98765432109876543210987654321", CultureInfo.InvariantCulture),
                Precise = BigDecimal.Parse("123456789012345678901234567890.123456789", CultureInfo.InvariantCulture),
                Doc = new Document(new List<Document> { new Document(), new Document(3000000000L) }),
            };

            var read = Codec.FromBytes<Numbers>(Codec.ToBytes(value));

            Assert.AreEqual(value.Small, read.Small);
            Assert.AreEqual(value.Short, read.Short);
            Assert.AreEqual(value.Big, read.Big);
            Assert.AreEqual(StringUtils.FromBigDecimal(value.Precise.Value), StringUtils.FromBigDecimal(read.Precise.Value));
            Assert.AreEqual(DocumentJson(value.Doc), DocumentJson(read.Doc));
        }

        // The member read through the codec and the value read by the unmarshaller compare equal, or both throw the
        // same exception type.
        private static void AssertSameRead<T, TValue>(string json, string member, Func<Numbers, TValue> select, IJsonUnmarshaller<T, JsonUnmarshallerContext> unmarshaller, Func<T, object> project = null)
        {
            var expected = Outcome(() => project == null ? UnmarshallJson(unmarshaller, json) : project(UnmarshallJson(unmarshaller, json)));
            var actual = Outcome(() => select(Read($"{{\"{member}\":{json}}}")));
            Assert.AreEqual(expected, actual, $"{member} = {json}");
        }

        private static string Outcome(Func<object> read)
        {
            try
            {
                var value = read();
                return value switch
                {
                    null => "null",
                    BigDecimal precise => "value " + StringUtils.FromBigDecimal(precise),
                    _ => "value " + Convert.ToString(value, CultureInfo.InvariantCulture),
                };
            }
            catch (Exception e)
            {
                return "throws " + e.GetType().Name;
            }
        }

        private static Numbers Read(string json) => Codec.FromBytes<Numbers>(Encoding.UTF8.GetBytes(json));

        // As the generated unmarshallers call it: positioned before the value.
        private static T UnmarshallJson<T>(IJsonUnmarshaller<T, JsonUnmarshallerContext> unmarshaller, string json)
        {
            var stream = Utils.CreateStreamFromString("[" + json + "]");
            var context = new JsonUnmarshallerContext(stream, false, null);
            var reader = new StreamingUtf8JsonReader(stream);
            context.Read(ref reader);
            return unmarshaller.Unmarshall(context, ref reader);
        }

        private static string DocumentJson(Document document)
        {
            var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                DocumentMarshaller.Instance.Write(writer, document);
            }
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void UnionMemberReadsAndWritesAsAStructure()
        {
            var json = Encoding.UTF8.GetBytes("""{"Choice":{"Text":"hi"},"Unknown":1}""");

            var box = Codec.FromBytes<Box>(json);

            Assert.IsNotNull(box.Choice);
            Assert.AreEqual("hi", box.Choice.Text);
            Assert.AreEqual("""{"Choice":{"Text":"hi"}}""", Encoding.UTF8.GetString(Codec.ToBytes(box)));
        }

        private sealed class Numbers : ISerializableStruct
        {
            private static readonly StructureSchema ShapeSchema = new StructureSchema("Numbers")
            {
                Create = static () => new Numbers(),
                Members =
                [
                    new MemberSchema("small", Prelude.Byte),
                    new MemberSchema("short", Prelude.Short),
                    new MemberSchema("big", Prelude.BigInteger),
                    new MemberSchema("precise", Prelude.BigDecimal),
                    new MemberSchema("doc", Prelude.Document),
                    new MemberSchema("bytes", new ListSchema<sbyte>("Bytes", Prelude.Byte)),
                    new MemberSchema("sparseShorts", new ListSchema<short?>("SparseShorts", Prelude.Short) { Sparse = true }),
                    new MemberSchema("docs", new ListSchema<Document>("Docs", Prelude.Document)),
                    new MemberSchema("decimals", new MapSchema<BigDecimal>("Decimals", Prelude.BigDecimal)),
                ],
            };

            public sbyte? Small { get; set; }
            public short? Short { get; set; }
            public BigInteger? Big { get; set; }
            public BigDecimal? Precise { get; set; }
            public Document Doc { get; set; }
            public List<sbyte> Bytes { get; set; }
            public List<short?> SparseShorts { get; set; }
            public List<Document> Docs { get; set; }
            public Dictionary<string, BigDecimal> Decimals { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            // Shaped like the generated Write: guarded members, loops for collections without a helper.
            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Small.HasValue) writer.WriteByte(ShapeSchema.Member(0), Small.Value);
                if (Short.HasValue) writer.WriteShort(ShapeSchema.Member(1), Short.Value);
                if (Big.HasValue) writer.WriteBigInteger(ShapeSchema.Member(2), Big.Value);
                if (Precise.HasValue) writer.WriteBigDecimal(ShapeSchema.Member(3), Precise.Value);
                if (!Doc.IsNull()) writer.WriteDocument(ShapeSchema.Member(4), Doc);
                if (Bytes != null)
                {
                    var element = ShapeSchema.Member(5).ListMember;
                    writer.WriteStartList(ShapeSchema.Member(5), Bytes.Count);
                    foreach (var item in Bytes) writer.WriteByte(element, item);
                    writer.WriteEndList();
                }
                if (SparseShorts != null)
                {
                    var element = ShapeSchema.Member(6).ListMember;
                    writer.WriteStartList(ShapeSchema.Member(6), SparseShorts.Count);
                    foreach (var item in SparseShorts)
                    {
                        if (item.HasValue) writer.WriteShort(element, item.Value);
                        else writer.WriteNull(element);
                    }
                    writer.WriteEndList();
                }
                if (Docs != null)
                {
                    var element = ShapeSchema.Member(7).ListMember;
                    writer.WriteStartList(ShapeSchema.Member(7), Docs.Count);
                    foreach (var item in Docs) writer.WriteDocument(element, item);
                    writer.WriteEndList();
                }
                if (Decimals != null)
                {
                    var value = ShapeSchema.Member(8).MapValue;
                    writer.WriteStartMap(ShapeSchema.Member(8), Decimals.Count);
                    foreach (var entry in Decimals)
                    {
                        writer.WriteKey(entry.Key);
                        writer.WriteBigDecimal(value, entry.Value);
                    }
                    writer.WriteEndMap();
                }
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                switch (index)
                {
                    case 0: Small = reader.ReadByte(ShapeSchema.Member(0)); break;
                    case 1: Short = reader.ReadShort(ShapeSchema.Member(1)); break;
                    case 2: Big = reader.ReadBigInteger(ShapeSchema.Member(2)); break;
                    case 3: Precise = reader.ReadBigDecimal(ShapeSchema.Member(3)); break;
                    case 4: Doc = reader.ReadDocument(ShapeSchema.Member(4)); break;
                    case 5: Bytes = reader.ReadList<sbyte>(ShapeSchema.Member(5)); break;
                    case 6: SparseShorts = reader.ReadList<short?>(ShapeSchema.Member(6)); break;
                    case 7: Docs = reader.ReadList<Document>(ShapeSchema.Member(7)); break;
                    case 8: Decimals = reader.ReadMap<BigDecimal>(ShapeSchema.Member(8)); break;
                }
            }
        }

        // A structure with one union member.
        private sealed class Box : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Box")
            {
                Create = static () => new Box(),
                Members = [new MemberSchema("Choice", ChoiceUnion.ShapeSchema)],
            };

            public ChoiceUnion Choice { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Choice != null)
                {
                    writer.WriteStruct(ShapeSchema.Member(0), Choice);
                }
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0)
                {
                    Choice = reader.ReadStruct<ChoiceUnion>(ShapeSchema.Member(0));
                }
            }
        }

        private sealed class ChoiceUnion : ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new UnionSchema("Choice")
            {
                Create = static () => new ChoiceUnion(),
                Members = [new MemberSchema("Text", Prelude.String), new MemberSchema("Number", Prelude.Integer)],
            };

            public string Text { get; set; }
            public int? Number { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Text != null)
                {
                    writer.WriteString(ShapeSchema.Member(0), Text);
                }
                if (Number.HasValue)
                {
                    writer.WriteInteger(ShapeSchema.Member(1), Number.Value);
                }
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                switch (index)
                {
                    case 0: Text = reader.ReadString(ShapeSchema.Member(0)); break;
                    case 1: Number = reader.ReadInteger(ShapeSchema.Member(1)); break;
                }
            }
        }
    }
}
