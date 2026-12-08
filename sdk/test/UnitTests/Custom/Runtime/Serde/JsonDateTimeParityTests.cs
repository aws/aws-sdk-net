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
using System.Text;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs.Json;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Amazon.Runtime.Serde.Internal;

namespace AWSSDK.UnitTests
{
    /// <summary>A date-time body timestamp is written as the marshallers write it: the fraction only when there is one.</summary>
    [TestClass]
    public class JsonDateTimeParityTests
    {
        private sealed class Event : ISerializableStruct
        {
            public static readonly StructureSchema ShapeSchema = new StructureSchema("Event")
            {
                Members = [new MemberSchema("when", Prelude.Timestamp) { TimestampFormat = TimestampFormat.DateTime }],
            };

            public DateTime When { get; set; }
            StructureSchema ISerializableStruct.Schema => ShapeSchema;
            void ISerializableStruct.Write(ShapeWriter writer) => writer.WriteTimestamp(ShapeSchema.Member(0), When);
            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheFractionIsWrittenOnlyWhenThereIsOne()
        {
            var codec = new JsonCodec();

            foreach (var when in new[]
            {
                new DateTime(2019, 12, 16, 23, 48, 18, DateTimeKind.Utc),
                new DateTime(2019, 12, 16, 23, 48, 18, 120, DateTimeKind.Utc),
                new DateTime(2019, 12, 16, 23, 48, 18, 7, DateTimeKind.Utc),
                new DateTime(2019, 12, 16, 23, 48, 18, DateTimeKind.Utc).AddTicks(9999),
            })
            {
                var json = Encoding.UTF8.GetString(codec.ToBytes(new Event { When = when }));

                Assert.AreEqual("{\"when\":\"" + StringUtils.FromDateTimeToISO8601WithOptionalMs(when) + "\"}", json);
            }
        }
    }
}
