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
using System.Threading;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Internal.HttpBindings;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// What the protocol tests cannot show, since they run in one culture: the text form of a header, query string parameter
    /// or label does not depend on the culture, and a timestamp format the writer does not handle is an error.
    /// </summary>
    [TestClass]
    public class StringShapeTests
    {
        private static readonly MemberSchema Plain = new MemberSchema("Value", Prelude.String);
        private static readonly MemberSchema When = new MemberSchema("When", Prelude.Timestamp);

        private static void UnderCulture(string name, Action body)
        {
            var original = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(name);
                body();
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = original;
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NumbersAndTimestampsWriteTheSameTextInEveryCulture()
        {
            var timestamp = new DateTime(2019, 12, 16, 23, 48, 18, 500, DateTimeKind.Utc);
            foreach (var culture in new[] { "en-US", "de-DE", "fr-FR", "ar-SA", "th-TH" })
            {
                UnderCulture(culture, () =>
                {
                    var writer = new StringShapeWriter(TimestampFormat.HttpDate);
                    writer.WriteDouble(Plain, -0.25);
                    Assert.AreEqual("-0.25", writer.Value, culture);
                    writer.WriteInteger(Plain, 1234567);
                    Assert.AreEqual("1234567", writer.Value, culture);
                    writer.WriteTimestamp(When, timestamp);
                    Assert.AreEqual("Mon, 16 Dec 2019 23:48:18 GMT", writer.Value, culture);

                    var iso = new StringShapeWriter(TimestampFormat.DateTime);
                    iso.WriteTimestamp(When, timestamp);
                    Assert.AreEqual("2019-12-16T23:48:18.500Z", iso.Value, culture);
                });
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void NumbersAndTimestampsReadTheSameValueInEveryCulture()
        {
            foreach (var culture in new[] { "en-US", "de-DE", "fr-FR", "ar-SA", "th-TH" })
            {
                UnderCulture(culture, () =>
                {
                    var reader = new StringShapeReader(TimestampFormat.HttpDate);
                    reader.Set("-0.25");
                    Assert.AreEqual(-0.25, reader.ReadDouble(Plain), culture);
                    reader.Set("1234567");
                    Assert.AreEqual(1234567, reader.ReadInteger(Plain), culture);
                    reader.Set("Mon, 16 Dec 2019 23:48:18 GMT");
                    Assert.AreEqual(new DateTime(2019, 12, 16, 23, 48, 18, DateTimeKind.Utc), reader.ReadTimestamp(When), culture);
                });
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ATimestampFormatTheWriterDoesNotHandleThrows()
        {
            var unknown = new MemberSchema("When", Prelude.Timestamp) { TimestampFormat = (TimestampFormat)999 };
            var writer = new StringShapeWriter(TimestampFormat.HttpDate);
            writer.WriteString(Plain, "previous");

            // The writer must not fall through and leave the previous member's text in Value.
            Assert.ThrowsExactly<NotSupportedException>(() => writer.WriteTimestamp(unknown, DateTime.UtcNow));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AStringListWithAMediaTypeRoundTripsAsBase64()
        {
            var element = new MemberSchema("member", Prelude.String) { MediaType = "application/json" };
            var member = new MemberSchema("Items", new ListSchema<string>("StringList", element));
            var original = new List<string> { "{\"a\":1}", "{\"b\":[1,2]}" };

            var writer = new StringShapeWriter(TimestampFormat.HttpDate, base64MediaType: true);
            writer.WriteStringList(member, original);
            Assert.AreEqual("\"eyJhIjoxfQ==\",\"eyJiIjpbMSwyXX0=\"", writer.Value);

            var reader = new StringShapeReader(TimestampFormat.HttpDate, base64MediaType: true);
            reader.Set(writer.Value);
            CollectionAssert.AreEqual(original, reader.ReadList<string>(member));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ATimestampListRoundTripsInTheFormatsAHeaderCanHold()
        {
            var timestamps = new List<DateTime>
            {
                new DateTime(2019, 12, 16, 23, 48, 18, DateTimeKind.Utc),
                new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            };

            foreach (var format in new[] { TimestampFormat.HttpDate, TimestampFormat.DateTime, TimestampFormat.EpochSeconds })
            {
                var element = new MemberSchema("member", Prelude.Timestamp) { TimestampFormat = format };
                var member = new MemberSchema("Times", new ListSchema<DateTime>("TimestampList", element));

                var writer = new StringShapeWriter(TimestampFormat.HttpDate);
                writer.WriteStartList(member, timestamps.Count);
                foreach (var timestamp in timestamps)
                {
                    writer.WriteTimestamp(element, timestamp);
                }
                writer.WriteEndList();

                var reader = new StringShapeReader(TimestampFormat.HttpDate);
                reader.Set(writer.Value);
                CollectionAssert.AreEqual(timestamps, reader.ReadList<DateTime>(member), format.ToString());
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ATimestampListInEpochMillisecondsThrows()
        {
            var element = new MemberSchema("member", Prelude.Timestamp) { TimestampFormat = TimestampFormat.EpochMilliseconds };
            var member = new MemberSchema("Times", new ListSchema<DateTime>("TimestampList", element));
            var reader = new StringShapeReader(TimestampFormat.HttpDate);
            reader.Set("1576540098000");

            Assert.ThrowsExactly<NotSupportedException>(() => reader.ReadList<DateTime>(member));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ReadMapReturnsASnapshotOfThePrefixHeaders()
        {
            var member = new MemberSchema("Metadata", new MapSchema<string>("StringMap", Prelude.String));
            var source = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("a", "1") };
            var reader = new StringShapeReader(TimestampFormat.HttpDate);
            reader.SetMap(source);

            var first = reader.ReadMap<string>(member);
            source.Add(new KeyValuePair<string, string>("b", "2"));

            Assert.AreEqual(1, first.Count);
            Assert.AreEqual("1", first["a"]);
        }
    }
}
