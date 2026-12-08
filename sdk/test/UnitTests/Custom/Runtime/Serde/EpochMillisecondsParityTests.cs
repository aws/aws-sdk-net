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
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using AWSSDK_DotNet.UnitTests;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs;
using Amazon.Runtime.Serde.Codecs.Json;
using Amazon.Runtime.Serde.Internal;
using Amazon.Util;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// A timestamp member in epoch milliseconds, what the CloudWatch Logs <c>dataTypeSwap</c> becomes in a schema,
    /// against the swap's marshaller (<see cref="AWSSDKUtils.ConvertToUnixEpochMilliseconds"/>, written as a JSON
    /// number) and unmarshaller (<see cref="NullableDateTimeEpochLongMillisecondsUnmarshaller"/>).
    /// </summary>
    [TestClass]
    public class EpochMillisecondsParityTests
    {
        private static readonly JsonCodec Codec = new JsonCodec();

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("1700000000123")]
        [DataRow("0")]
        [DataRow("-1")]
        [DataRow("253402300799999")]
        [DataRow("\"1700000000123\"")]
        [DataRow("\" 42 \"")]
        [DataRow("1.5")]
        [DataRow("1e3")]
        [DataRow("99999999999999999999")]
        [DataRow("true")]
        [DataRow("\"\"")]
        [DataRow("\"x\"")]
        [DataRow("null")]
        public void ReadsAsTheSwapUnmarshallerReadsIt(string json)
        {
            var expected = Outcome(() => UnmarshallJson(json));
            var actual = Outcome(() => Codec.FromBytes<Stamp>(Encoding.UTF8.GetBytes($"{{\"time\":{json}}}")).Time);
            Assert.AreEqual(expected, actual, $"time = {json}");
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void WritesAsTheSwapMarshallerWritesIt()
        {
            foreach (var value in new[]
            {
                new DateTime(2023, 11, 14, 22, 13, 20, 123, DateTimeKind.Utc),
                new DateTime(2023, 11, 14, 22, 13, 20, 123, DateTimeKind.Local),
                new DateTime(2023, 11, 14, 22, 13, 20, 123, DateTimeKind.Unspecified),
                // Sub-millisecond ticks: ConvertToUnixEpochMilliseconds rounds them.
                new DateTime(638355572001234567, DateTimeKind.Utc),
                new DateTime(638355572001235000, DateTimeKind.Utc),
                AWSSDKUtils.EPOCH_START.AddMilliseconds(-1),
            })
            {
                var stream = new MemoryStream();
                using (var writer = new Utf8JsonWriter(stream))
                {
                    writer.WriteStartObject();
                    writer.WritePropertyName("time");
                    writer.WriteNumberValue(AWSSDKUtils.ConvertToUnixEpochMilliseconds(value));
                    writer.WriteEndObject();
                }
                Assert.AreEqual(Encoding.UTF8.GetString(stream.ToArray()), Encoding.UTF8.GetString(Codec.ToBytes(new Stamp { Time = value })), $"{value:o} ({value.Kind})");
            }
        }

        private static string Outcome(Func<DateTime?> read)
        {
            try
            {
                var value = read();
                return value == null ? "null" : "value " + value.Value.ToString("o", CultureInfo.InvariantCulture) + " " + value.Value.Kind;
            }
            catch (Exception e)
            {
                return "throws " + e.GetType().Name;
            }
        }

        // As the generated unmarshallers call it: positioned before the value.
        private static DateTime? UnmarshallJson(string json)
        {
            var stream = Utils.CreateStreamFromString("[" + json + "]");
            var context = new JsonUnmarshallerContext(stream, false, null);
            var reader = new StreamingUtf8JsonReader(stream);
            context.Read(ref reader);
            return NullableDateTimeEpochLongMillisecondsUnmarshaller.Instance.Unmarshall(context, ref reader);
        }

        // A CloudWatch Logs shape with a timestamp member in epoch milliseconds.
        private sealed class Stamp : ISerializableStruct
        {
            private static readonly StructureSchema ShapeSchema = new StructureSchema("Stamp")
            {
                Create = static () => new Stamp(),
                Members = [new MemberSchema("time", Prelude.Timestamp) { TimestampFormat = TimestampFormat.EpochMilliseconds }],
            };

            public DateTime? Time { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Time.HasValue) writer.WriteTimestamp(ShapeSchema.Member(0), Time.Value);
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0) Time = reader.ReadTimestamp(ShapeSchema.Member(0));
            }
        }
    }
}
