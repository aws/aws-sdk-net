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
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde.Internal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The schema classes: structure member indexing, lazy and recursive targets, the collection schemas and what they
    /// create, the shared Prelude scalars, and the union and scalar kinds.
    /// </summary>
    [TestClass]
    public class SchemaTests
    {
        // A self-recursive structure, as the generator emits one (DynamoDB AttributeValue): the members that target
        // it read the static field through a lambda, since it is still null while the initializer runs.
        private static class Recursive
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("Recursive")
            {
                Members =
                [
                    new MemberSchema("Name", Prelude.String),
                    new MemberSchema("Self", () => ShapeSchema),
                    new MemberSchema("List", new ListSchema<object>("RecursiveList", () => ShapeSchema)),
                    new MemberSchema("Map", new MapSchema<object>("RecursiveMap", () => ShapeSchema)),
                ],
            };
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void MembersAreIndexedInModelOrder()
        {
            var schema = new StructureSchema("S")
            {
                Members =
                [
                    new MemberSchema("A", Prelude.String),
                    new MemberSchema("B", Prelude.Integer),
                    new MemberSchema("C", Prelude.Timestamp),
                ],
            };

            Assert.AreEqual(3, schema.MemberCount);
            for (int i = 0; i < schema.MemberCount; i++)
            {
                Assert.AreEqual(i, schema.Member(i).Index);
                Assert.AreSame(schema.Members[i], schema.Member(i));
            }
            Assert.AreEqual("B", schema.Member(1).Name);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void StructureWithoutMembersIsEmpty()
        {
            var schema = new StructureSchema("Empty");

            Assert.AreEqual(0, schema.MemberCount);
            Assert.AreEqual(0, schema.Members.Count);
            Assert.AreEqual(ShapeType.Structure, schema.Type);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void MemberCannotBelongToTwoStructures()
        {
            var shared = new MemberSchema("A", Prelude.String);
            _ = new StructureSchema("First") { Members = [shared] };

            var e = Assert.ThrowsExactly<ArgumentException>(() => new StructureSchema("Second") { Members = [shared] });
            StringAssert.Contains(e.Message, "'A'");
            Assert.AreEqual(0, shared.Index);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void CollectionMembersAreNamedAsInTheModelAndHaveNoIndex()
        {
            var list = new ListSchema<string>("L", Prelude.String);
            var map = new MapSchema<string>("M", Prelude.String);

            Assert.AreEqual(-1, list.Member.Index);
            Assert.AreEqual(-1, map.Key.Index);
            Assert.AreEqual(-1, map.Value.Index);
            Assert.AreEqual("member", list.Member.Name);
            Assert.AreEqual("key", map.Key.Name);
            Assert.AreEqual("value", map.Value.Name);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void RecursiveTargetsResolveToTheEnclosingSchema()
        {
            var schema = Recursive.ShapeSchema;

            Assert.AreSame(schema, schema.Member(1).Target);
            Assert.AreSame(schema, schema.Member(2).ListMember.Target);
            Assert.AreSame(schema, schema.Member(3).MapValue.Target);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void LazyTargetIsResolvedOnceOnFirstUse()
        {
            var calls = 0;
            var member = new MemberSchema("Lazy", () =>
            {
                calls++;
                return Prelude.String;
            });

            Assert.AreEqual(0, calls);
            Assert.AreSame(Prelude.String, member.Target);
            Assert.AreSame(Prelude.String, member.Target);
            Assert.AreEqual(1, calls);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void CollectionHelpersFollowTheTarget()
        {
            var list = new MemberSchema("L", new ListSchema<int>("Ints", Prelude.Integer));
            var map = new MemberSchema("M", new MapSchema<int>("IntMap", Prelude.Integer));
            var scalar = new MemberSchema("S", Prelude.String);

            Assert.AreSame(Prelude.Integer, list.ListMember.Target);
            Assert.IsNull(list.MapKey);
            Assert.IsNull(list.MapValue);
            Assert.AreSame(Prelude.Integer, map.MapValue.Target);
            Assert.AreSame(Prelude.String, map.MapKey.Target);
            Assert.IsNull(map.ListMember);
            Assert.IsNull(scalar.ListMember);
            Assert.IsNull(scalar.MapKey);
            Assert.IsNull(scalar.MapValue);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void CollectionMembersMustUseTheModelNames()
        {
            Assert.ThrowsExactly<ArgumentException>(() => new ListSchema<string>("L", new MemberSchema("item", Prelude.String)));
            Assert.ThrowsExactly<ArgumentException>(() => new MapSchema<string>("M",
                new MemberSchema("k", Prelude.String), new MemberSchema("value", Prelude.String)));
            Assert.ThrowsExactly<ArgumentException>(() => new MapSchema<string>("M",
                new MemberSchema("key", Prelude.String), new MemberSchema("v", Prelude.String)));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void CollectionsCreateTheTypesTheUnmarshallersReturn()
        {
            var list = new ListSchema<string>("L", Prelude.String);
            var map = new MapSchema<int>("M", Prelude.Integer);

            Assert.IsInstanceOfType(list.Create(), typeof(AlwaysSendList<string>));
            Assert.AreEqual(typeof(List<string>), list.CreatePlain().GetType());
            Assert.IsInstanceOfType(map.Create(), typeof(AlwaysSendDictionary<string, int>));
            Assert.AreEqual(typeof(Dictionary<string, int>), map.CreatePlain().GetType());
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void UnionIsAStructureWithItsOwnType()
        {
            StructureSchema schema = new UnionSchema("U") { Members = [new MemberSchema("A", Prelude.String)] };

            Assert.AreEqual(ShapeType.Union, schema.Type);
            Assert.AreEqual(0, schema.Member(0).Index);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void PreludeCoversEverySimpleType()
        {
            var prelude = new[]
            {
                Prelude.Blob, Prelude.Boolean, Prelude.String, Prelude.Timestamp, Prelude.Byte, Prelude.Short,
                Prelude.Integer, Prelude.Long, Prelude.Float, Prelude.Double, Prelude.BigInteger, Prelude.BigDecimal,
                Prelude.Document,
            };
            var types = new HashSet<ShapeType>();
            foreach (var schema in prelude)
            {
                Assert.IsTrue(types.Add(schema.Type), $"{schema.Type} appears twice.");
            }
            foreach (ShapeType type in Enum.GetValues(typeof(ShapeType)))
            {
                var aggregate = type == ShapeType.List || type == ShapeType.Map || type == ShapeType.Structure || type == ShapeType.Union;
                Assert.AreEqual(!aggregate, types.Contains(type), type.ToString());
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ScalarSchemaRejectsAggregateTypes()
        {
            foreach (var type in new[] { ShapeType.List, ShapeType.Map, ShapeType.Structure, ShapeType.Union })
            {
                Assert.ThrowsExactly<ArgumentException>(() => new ScalarSchema("X", type), type.ToString());
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NameKeysFollowTheMembersAndUseTheJsonNameWhenThereIsOne()
        {
            var schema = new StructureSchema("S")
            {
                Members =
                [
                    new MemberSchema("Alpha", Prelude.String),
                    new MemberSchema("Beta", Prelude.String) { Json = new() { Name = "beta_json" } },
                ],
            };

            Assert.AreEqual(Utf8Key.Of(Encoding.UTF8.GetBytes("Alpha")), schema.NameKeys[0]);
            Assert.AreEqual(Utf8Key.Of(Encoding.UTF8.GetBytes("Beta")), schema.NameKeys[1]);
            Assert.AreEqual(Utf8Key.Of(Encoding.UTF8.GetBytes("Alpha")), schema.JsonNameKeys[0]);
            Assert.AreEqual(Utf8Key.Of(Encoding.UTF8.GetBytes("beta_json")), schema.JsonNameKeys[1]);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NameFormsAndKeysAreCorrectWhenManyThreadsAskForThemFirst()
        {
            for (var round = 0; round < 200; round++)
            {
                var name = "Na<me" + round;
                var member = new MemberSchema(name, Prelude.String) { Json = new() { Name = "json_" + name } };
                var schema = new StructureSchema("S") { Members = [member] };
                var results = new (string Utf8, string Encoded, string JsonEncoded, ulong Key, ulong JsonKey)[16];

                Parallel.For(0, results.Length, i =>
                {
                    results[i] = (Encoding.UTF8.GetString(member.Utf8Name.ToArray()), member.EncodedName.ToString(), member.EncodedJsonName.ToString(),
                        schema.NameKeys[0], schema.JsonNameKeys[0]);
                });

                foreach (var result in results)
                {
                    Assert.AreEqual(name, result.Utf8);
                    Assert.AreEqual(JsonEncodedText.Encode(name).ToString(), result.Encoded);
                    Assert.AreEqual(JsonEncodedText.Encode("json_" + name).ToString(), result.JsonEncoded);
                    Assert.AreEqual(Utf8Key.Of(Encoding.UTF8.GetBytes(name)), result.Key);
                    Assert.AreEqual(Utf8Key.Of(Encoding.UTF8.GetBytes("json_" + name)), result.JsonKey);
                }
            }
        }
    }
}
