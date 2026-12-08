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


#if NETCOREAPP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs.Json;
using Amazon.Runtime.Serde.Internal;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The JSON reader fills a value-type list or map through its element type, so the elements are not boxed: a read
    /// allocates about what building the same collection by hand does.
    /// </summary>
    [TestClass]
    public class JsonCollectionAllocationTests
    {
        private const int Count = 1000;
        private static readonly JsonCodec Codec = new JsonCodec();

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnIntListIsReadWithoutBoxingItsElements()
        {
            var json = Encoding.UTF8.GetBytes("{\"ints\":[" + string.Join(",", Enumerable.Range(0, Count)) + "]}");

            var ints = AssertAllocatesAsBuildingByHand(() => Codec.FromBytes<Collections>(json).Ints, () =>
            {
                var list = new List<int>();
                for (var i = 0; i < Count; i++)
                    list.Add(i);
                return list;
            });

            CollectionAssert.AreEqual(Enumerable.Range(0, Count).ToList(), ints);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ADoubleMapIsReadWithoutBoxingItsValues()
        {
            var json = Encoding.UTF8.GetBytes("{\"doubles\":{" + string.Join(",", Enumerable.Range(0, Count).Select(i => $"\"k{i:D3}\":{i}.5")) + "}}");

            var doubles = AssertAllocatesAsBuildingByHand(() => Codec.FromBytes<Collections>(json).Doubles, () =>
            {
                var map = new Dictionary<string, double>();
                for (var i = 0; i < Count; i++)
                    map[$"k{i:D3}"] = i + 0.5;
                return map;
            });

            Assert.AreEqual(Count, doubles.Count);
            Assert.AreEqual(999.5, doubles["k999"]);
        }

        // The read may allocate up to 8 bytes per element more than building the collection; a box per element is 24.
        private static T AssertAllocatesAsBuildingByHand<T>(Func<T> read, Func<T> byHand)
        {
            var (value, readBytes) = Measure(read);
            var (_, handBytes) = Measure(byHand);
            Assert.IsTrue(readBytes - handBytes < Count * 8, $"read {readBytes} B, by hand {handBytes} B");
            return value;
        }

        // Runs once to JIT the path, then counts what a second run allocates on this thread.
        private static (T Value, long Bytes) Measure<T>(Func<T> run)
        {
            run();
            var before = GC.GetAllocatedBytesForCurrentThread();
            var value = run();
            return (value, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        private sealed class Collections : ISerializableStruct
        {
            private static readonly StructureSchema ShapeSchema = new StructureSchema("Collections")
            {
                Create = static () => new Collections(),
                Members =
                [
                    new MemberSchema("ints", new ListSchema<int>("Ints", Prelude.Integer)),
                    new MemberSchema("doubles", new MapSchema<double>("Doubles", Prelude.Double)),
                ],
            };

            public List<int> Ints { get; set; }
            public Dictionary<string, double> Doubles { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) => throw new NotSupportedException();

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                switch (index)
                {
                    case 0: Ints = reader.ReadList<int>(ShapeSchema.Member(0)); break;
                    case 1: Doubles = reader.ReadMap<double>(ShapeSchema.Member(1)); break;
                }
            }
        }
    }
}
#endif
