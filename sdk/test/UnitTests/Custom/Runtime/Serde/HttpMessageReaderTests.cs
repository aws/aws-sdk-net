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
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Internal.HttpBindings;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// What the protocol tests cannot show about reading a header's text: the culture doesn't change the value, every form
    /// of an HTTP date reads the same, and a header list of epoch-millisecond timestamps is an error.
    /// </summary>
    [TestClass]
    public class HttpMessageReaderTests
    {
        private static readonly MemberSchema Plain = new MemberSchema("Value", Prelude.String);
        private static readonly MemberSchema When = new MemberSchema("When", Prelude.Timestamp);

        internal static void UnderCulture(string name, Action body)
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
        [DataRow("en-US")]
        [DataRow("de-DE")]
        [DataRow("fr-FR")]
        [DataRow("ar-SA")]
        [DataRow("th-TH")]
        public void NumbersAndTimestampsReadTheSameValueInCulture(string culture)
        {
            UnderCulture(culture, () =>
            {
                var reader = new HttpMessageReader();
                reader.Set("-0.25");
                Assert.AreEqual(-0.25, reader.ReadDouble(Plain));
                reader.Set("1234567");
                Assert.AreEqual(1234567, reader.ReadInteger(Plain));
                reader.Set("Mon, 16 Dec 2019 23:48:18 GMT");
                Assert.AreEqual(new DateTime(2019, 12, 16, 23, 48, 18, DateTimeKind.Utc), reader.ReadTimestamp(When));
            });
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ATimestampListInEpochMillisecondsThrows()
        {
            var element = new MemberSchema("member", Prelude.Timestamp) { TimestampFormat = TimestampFormat.EpochMilliseconds };
            var member = new MemberSchema("Times", new ListSchema<DateTime>("TimestampList", element));
            var reader = new HttpMessageReader();
            reader.Set("1576540098000");

            Assert.ThrowsExactly<NotSupportedException>(() => reader.ReadList<DateTime>(member));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("Fri, 01 Jan 2021 00:00:00 GMT")]
        [DataRow("fri, 01 jan 2021 00:00:00 gmt")]
        [DataRow("Fri, 1 Jan 2021 00:00:00 GMT")]
        [DataRow("Friday, 01-Jan-21 00:00:00 GMT")]
        [DataRow("Fri, 01 Jan 2021 01:00:00 +0100")]
        [DataRow("2021-01-01T00:00:00Z")]
        public void AnHttpDateInAnyFormReadsAsTheSameUtcTime(string header)
        {
            var reader = new HttpMessageReader();
            reader.Set(header);

            var value = reader.ReadTimestamp(When).Value;

            Assert.AreEqual(new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc), value);
            Assert.AreEqual(DateTimeKind.Utc, value.Kind);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnHttpDateWithTheWrongDayOfTheWeekThrows()
        {
            var reader = new HttpMessageReader();
            reader.Set("Sat, 01 Jan 2021 00:00:00 GMT");

            Assert.ThrowsExactly<FormatException>(() => reader.ReadTimestamp(When));
        }
    }
}
