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
using Amazon.Extensions.Numerics;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using AWSSDK_DotNet.UnitTests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// Tests for the byte, short, bigInteger and bigDecimal types from the Full Numeric Type Support specification.
    /// </summary>
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Runtime")]
    public class NumericTypeMarshallingTests
    {
        // 50 digits, well beyond long and decimal.
        private const string HugePositive = "12345678901234567890123456789012345678901234567890";
        private const string HugeNegative = "-98765432109876543210987654321098765432109876543210";

        [TestMethod]
        [DataRow("0", (sbyte)0)]
        [DataRow("-128", sbyte.MinValue)]
        [DataRow("127", sbyte.MaxValue)]
        [DataRow("\"-5\"", (sbyte)-5)]
        public void JsonSByteInRange(string json, sbyte expected)
        {
            Assert.AreEqual(expected, UnmarshallJson(SByteUnmarshaller.Instance, json));
            Assert.AreEqual(expected, UnmarshallJson(NullableSByteUnmarshaller.Instance, json));
        }

        [TestMethod]
        [DataRow("128")]
        [DataRow("-129")]
        [DataRow("255")]
        [DataRow("\"128\"")]
        public void JsonSByteOutOfRangeThrows(string json)
        {
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(SByteUnmarshaller.Instance, json));
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(NullableSByteUnmarshaller.Instance, json));
        }

        [TestMethod]
        [DataRow("0", (short)0)]
        [DataRow("-32768", short.MinValue)]
        [DataRow("32767", short.MaxValue)]
        [DataRow("\"-5\"", (short)-5)]
        public void JsonShortInRange(string json, short expected)
        {
            Assert.AreEqual(expected, UnmarshallJson(ShortUnmarshaller.Instance, json));
            Assert.AreEqual(expected, UnmarshallJson(NullableShortUnmarshaller.Instance, json));
        }

        [TestMethod]
        [DataRow("32768")]
        [DataRow("-32769")]
        [DataRow("65535")]
        [DataRow("\"32768\"")]
        public void JsonShortOutOfRangeThrows(string json)
        {
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(ShortUnmarshaller.Instance, json));
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(NullableShortUnmarshaller.Instance, json));
        }

        [TestMethod]
        public void JsonNullValues()
        {
            Assert.IsNull(UnmarshallJson(NullableSByteUnmarshaller.Instance, "null"));
            Assert.IsNull(UnmarshallJson(NullableShortUnmarshaller.Instance, "null"));
            Assert.IsNull(UnmarshallJson(NullableBigIntegerUnmarshaller.Instance, "null"));
            Assert.AreEqual(BigInteger.Zero, UnmarshallJson(BigIntegerUnmarshaller.Instance, "null"));
        }

        [TestMethod]
        [DataRow("1.5")]
        [DataRow("1.5e0")]
        [DataRow("12e-1")]
        public void JsonFractionalValueRejectedForIntegerTypes(string json)
        {
            Assert.ThrowsExactly<FormatException>(() => UnmarshallJson(SByteUnmarshaller.Instance, json));
            Assert.ThrowsExactly<FormatException>(() => UnmarshallJson(ShortUnmarshaller.Instance, json));
            Assert.ThrowsExactly<FormatException>(() => UnmarshallJson(BigIntegerUnmarshaller.Instance, json));
        }

        /// <summary>
        /// The specification requires a bigInteger decoder to accept text that describes a whole integer, even
        /// when it uses exponent notation, so "12E2" reads as 1200.
        /// </summary>
        [TestMethod]
        [DataRow("1e2", "100")]
        [DataRow("12E2", "1200")]
        [DataRow("-12e2", "-1200")]
        [DataRow("12.0", "12")]
        public void JsonIntegralExponentAcceptedForBigInteger(string json, string expected)
        {
            var expectedValue = BigInteger.Parse(expected, CultureInfo.InvariantCulture);
            Assert.AreEqual(expectedValue, UnmarshallJson(BigIntegerUnmarshaller.Instance, json));
            Assert.AreEqual(expectedValue, UnmarshallJson(NullableBigIntegerUnmarshaller.Instance, json));
        }

        [TestMethod]
        [DataRow("0")]
        [DataRow("-1")]
        [DataRow(HugePositive)]
        [DataRow(HugeNegative)]
        // 2^53 + 1 is the first integer a double cannot represent.
        [DataRow("9007199254740993")]
        // One past ulong.MaxValue.
        [DataRow("18446744073709551616")]
        public void JsonBigIntegerKeepsAllDigits(string text)
        {
            var expected = BigInteger.Parse(text, CultureInfo.InvariantCulture);
            Assert.AreEqual(expected, UnmarshallJson(BigIntegerUnmarshaller.Instance, text));
            Assert.AreEqual(expected, UnmarshallJson(NullableBigIntegerUnmarshaller.Instance, text));
            Assert.AreEqual(expected, UnmarshallJson(BigIntegerUnmarshaller.Instance, "\"" + text + "\""));
            Assert.AreEqual(text, UnmarshallJson(BigIntegerUnmarshaller.Instance, text).ToString(CultureInfo.InvariantCulture));
        }

        [TestMethod]
        public void JsonBigIntegerWithHundredsOfDigits()
        {
            var text = "-" + new string('9', 400);
            Assert.AreEqual(text, UnmarshallJson(BigIntegerUnmarshaller.Instance, text).ToString(CultureInfo.InvariantCulture));
        }

        [TestMethod]
        public void XmlValuesInRange()
        {
            Assert.AreEqual(sbyte.MinValue, UnmarshallXml(SByteUnmarshaller.Instance, "-128"));
            Assert.AreEqual(sbyte.MaxValue, UnmarshallXml(SByteUnmarshaller.Instance, "127"));
            Assert.AreEqual(short.MinValue, UnmarshallXml(ShortUnmarshaller.Instance, "-32768"));
            Assert.AreEqual(short.MaxValue, UnmarshallXml(ShortUnmarshaller.Instance, "32767"));
            Assert.AreEqual(BigInteger.Parse(HugePositive, CultureInfo.InvariantCulture), UnmarshallXml(BigIntegerUnmarshaller.Instance, HugePositive));
            Assert.AreEqual(BigInteger.Parse(HugeNegative, CultureInfo.InvariantCulture), UnmarshallXml(BigIntegerUnmarshaller.Instance, HugeNegative));
        }

        [TestMethod]
        public void XmlOutOfRangeThrows()
        {
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallXml(SByteUnmarshaller.Instance, "128"));
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallXml(SByteUnmarshaller.Instance, "-129"));
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallXml(ShortUnmarshaller.Instance, "32768"));
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallXml(ShortUnmarshaller.Instance, "-32769"));
        }

        [TestMethod]
        public void XmlNullableUnmarshallersMatchNullableInt()
        {
            // The nullable XML unmarshallers follow the NullableIntUnmarshaller pattern, so they must read the same value.
            const string xml = "<R><V>12</V><W>34</W></R>";
            var expected = UnmarshallXml(NullableIntUnmarshaller.Instance, xml, "/R");
            Assert.AreEqual(expected, (int?)UnmarshallXml(NullableSByteUnmarshaller.Instance, xml, "/R"));
            Assert.AreEqual(expected, (int?)UnmarshallXml(NullableShortUnmarshaller.Instance, xml, "/R"));
            Assert.AreEqual(expected, (int?)UnmarshallXml(NullableBigIntegerUnmarshaller.Instance, xml, "/R"));
        }

        [TestMethod]
        public void StringUtilsFromNumericTypes()
        {
            Assert.AreEqual("-128", StringUtils.FromSByte(sbyte.MinValue));
            Assert.AreEqual("127", StringUtils.FromSByte((sbyte?)127));
            Assert.IsNull(StringUtils.FromSByte((sbyte?)null));
            Assert.AreEqual("-32768", StringUtils.FromShort(short.MinValue));
            Assert.AreEqual("32767", StringUtils.FromShort((short?)32767));
            Assert.IsNull(StringUtils.FromShort((short?)null));
            Assert.AreEqual(HugeNegative, StringUtils.FromBigInteger(BigInteger.Parse(HugeNegative, CultureInfo.InvariantCulture)));
            Assert.AreEqual(HugePositive, StringUtils.FromBigInteger((BigInteger?)BigInteger.Parse(HugePositive, CultureInfo.InvariantCulture)));
            Assert.IsNull(StringUtils.FromBigInteger((BigInteger?)null));
        }

        [TestMethod]
        public void WriteBigIntegerValueWritesJsonNumber()
        {
            var value = BigInteger.Parse(HugeNegative, CultureInfo.InvariantCulture);
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    writer.WriteStartObject();
                    writer.WritePropertyName("v");
                    StringUtils.WriteBigIntegerValue(writer, value);
                    writer.WriteEndObject();
                }

                var json = Encoding.UTF8.GetString(stream.ToArray());
                Assert.AreEqual("{\"v\":" + HugeNegative + "}", json);

                using (var document = JsonDocument.Parse(json))
                {
                    var element = document.RootElement.GetProperty("v");
                    Assert.AreEqual(JsonValueKind.Number, element.ValueKind);
                    Assert.AreEqual(HugeNegative, element.GetRawText());
                }
            }
        }

        [TestMethod]
        public void InvariantCultureIsUsedUnderOtherCultures()
        {
            // nb-NO uses U+2212 as its negative sign on ICU-based runtimes; de-DE uses a comma decimal separator.
            foreach (var cultureName in new[] { "nb-NO", "sv-SE", "de-DE", "ar-SA" })
            {
                RunInCulture(cultureName, () =>
                {
                    Assert.AreEqual("-5", StringUtils.FromSByte((sbyte)-5));
                    Assert.AreEqual("-5", StringUtils.FromShort((short)-5));
                    Assert.AreEqual("-5", StringUtils.FromBigInteger(new BigInteger(-5)));
                    Assert.AreEqual("-5,-6", StringUtils.FromValueTypeList(new List<short> { -5, -6 }, StringUtils.FromShort));
                    Assert.AreEqual("-1,2", StringUtils.FromValueTypeList(new List<BigInteger> { -1, 2 }, StringUtils.FromBigInteger));
                    Assert.AreEqual("-1.5,1E+3", StringUtils.FromValueTypeList(new List<BigDecimal>
                    {
                        BigDecimal.Parse("-1.5", CultureInfo.InvariantCulture),
                        BigDecimal.Parse("1E+3", CultureInfo.InvariantCulture)
                    }, StringUtils.FromBigDecimal));
                    Assert.AreEqual("-128,127", StringUtils.FromValueTypeList(new List<sbyte> { sbyte.MinValue, sbyte.MaxValue }, StringUtils.FromSByte));
                    Assert.AreEqual((sbyte)-5, UnmarshallJson(SByteUnmarshaller.Instance, "\"-5\""));
                    Assert.AreEqual((short)-5, UnmarshallXml(ShortUnmarshaller.Instance, "-5"));
                    Assert.AreEqual(new BigInteger(-5), UnmarshallJson(BigIntegerUnmarshaller.Instance, "\"-5\""));
                });
            }
        }

        [TestMethod]
        public void MultiValueHeaderParserWithParseFunction()
        {
            var shorts = MultiValueHeaderParser.ToValueTypeList("1, -2,3", s => short.Parse(s, CultureInfo.InvariantCulture));
            CollectionAssert.AreEqual(new List<short> { 1, -2, 3 }, shorts);

            var bigs = MultiValueHeaderParser.ToValueTypeList(HugePositive + "," + HugeNegative, s => BigInteger.Parse(s, CultureInfo.InvariantCulture));
            CollectionAssert.AreEqual(new List<BigInteger>
            {
                BigInteger.Parse(HugePositive, CultureInfo.InvariantCulture),
                BigInteger.Parse(HugeNegative, CultureInfo.InvariantCulture)
            }, bigs);

            Assert.AreEqual(0, MultiValueHeaderParser.ToValueTypeList<short>("", s => short.Parse(s, CultureInfo.InvariantCulture)).Count);
            Assert.AreEqual(0, MultiValueHeaderParser.ToValueTypeList<short>(null, s => short.Parse(s, CultureInfo.InvariantCulture)).Count);
            Assert.ThrowsExactly<ArgumentNullException>(() => MultiValueHeaderParser.ToValueTypeList<short>("1", null));
            Assert.ThrowsExactly<OverflowException>(() => MultiValueHeaderParser.ToValueTypeList("128", s => sbyte.Parse(s, CultureInfo.InvariantCulture)));
        }

        [TestMethod]
        public void FromValueTypeListWithFormatterMatchesExistingOutputForInvariantValues()
        {
            Assert.AreEqual("", StringUtils.FromValueTypeList((List<short>)null, StringUtils.FromShort));
            Assert.AreEqual("", StringUtils.FromValueTypeList(new List<short>(), StringUtils.FromShort));
            Assert.AreEqual(
                StringUtils.FromValueTypeList(new List<int> { 1, 2, 3 }),
                StringUtils.FromValueTypeList(new List<int> { 1, 2, 3 }, StringUtils.FromInt));
            Assert.ThrowsExactly<ArgumentNullException>(() => StringUtils.FromValueTypeList(new List<short> { 1 }, (Func<short, string>)null));
        }


        [TestMethod]
        [DataRow("0", "0", 0)]
        [DataRow("-1", "-1", 0)]
        [DataRow("123456789", "123456789", 0)]
        [DataRow("0.0", "0", 1)]
        [DataRow("-3.14", "-314", 2)]
        [DataRow("1.50", "150", 2)]
        [DataRow("0.001", "1", 3)]
        // Beyond long, ulong and decimal.
        [DataRow("123456789012345678901234567890", "123456789012345678901234567890", 0)]
        [DataRow("1.23456789012345678901234567890", "123456789012345678901234567890", 29)]
        [DataRow("3.14159265358979323846264338327950288419716939937510", "314159265358979323846264338327950288419716939937510", 50)]
        // A double reads this as 0.1, losing the trailing digits.
        [DataRow("0.1000000000000000055511151231257827", "1000000000000000055511151231257827", 34)]
        // Exponent forms are valid JSON numbers.
        [DataRow("1e100", "1", -100)]
        [DataRow("1E10", "1", -10)]
        [DataRow("1e-100", "1", 100)]
        [DataRow("1.5e3", "15", -2)]
        [DataRow("1.23456789012345678901234567890e20", "123456789012345678901234567890", 9)]
        public void JsonBigDecimalKeepsDigitsAndScale(string json, string unscaled, int scale)
        {
            foreach (var input in new[] { json, "\"" + json + "\"" })
            {
                var value = UnmarshallJson(BigDecimalUnmarshaller.Instance, input);
                Assert.AreEqual(BigInteger.Parse(unscaled, CultureInfo.InvariantCulture), value.UnscaledValue, input);
                Assert.AreEqual(scale, value.Scale, input);

                var nullable = UnmarshallJson(NullableBigDecimalUnmarshaller.Instance, input);
                Assert.IsTrue(nullable.HasValue);
                Assert.AreEqual(value.UnscaledValue, nullable.Value.UnscaledValue);
                Assert.AreEqual(value.Scale, nullable.Value.Scale);
            }
        }

        [TestMethod]
        public void JsonBigDecimalNegativeZero()
        {
            Assert.AreEqual(BigDecimal.Zero, UnmarshallJson(BigDecimalUnmarshaller.Instance, "-0"));
            Assert.AreEqual(BigDecimal.Zero, UnmarshallJson(BigDecimalUnmarshaller.Instance, "-0.0"));
        }

        [TestMethod]
        public void JsonBigDecimalNull()
        {
            Assert.IsNull(UnmarshallJson(NullableBigDecimalUnmarshaller.Instance, "null"));
            Assert.AreEqual(default(BigDecimal), UnmarshallJson(BigDecimalUnmarshaller.Instance, "null"));
        }

        [TestMethod]
        [DataRow("\"abc\"")]
        [DataRow("\"NaN\"")]
        [DataRow("\"Infinity\"")]
        public void JsonBigDecimalInvalidTextThrows(string json)
        {
            Assert.ThrowsExactly<FormatException>(() => UnmarshallJson(BigDecimalUnmarshaller.Instance, json));
        }

        [TestMethod]
        public void XmlBigDecimalKeepsDigitsAndScale()
        {
            var value = UnmarshallXml(BigDecimalUnmarshaller.Instance, "-3.14159265358979323846264338327950288419716939937510");
            Assert.AreEqual(BigInteger.Parse("-314159265358979323846264338327950288419716939937510", CultureInfo.InvariantCulture), value.UnscaledValue);
            Assert.AreEqual(50, value.Scale);

            var trailingZeros = UnmarshallXml(BigDecimalUnmarshaller.Instance, "1.500");
            Assert.AreEqual(3, trailingZeros.Scale);

            Assert.AreEqual(
                (BigDecimal?)UnmarshallXml(BigDecimalUnmarshaller.Instance, "12"),
                UnmarshallXml(NullableBigDecimalUnmarshaller.Instance, "<R><V>12</V></R>", "/R"));
        }

        [TestMethod]
        [DataRow("0", "0")]
        [DataRow("1.50", "1.50")]
        [DataRow("-0.001", "-0.001")]
        [DataRow("1E+3", "1E+3")]
        [DataRow("1.23E-10", "1.23E-10")]
        [DataRow("0.000001", "0.000001")]
        [DataRow("0.0000001", "1E-7")]
        [DataRow("3.14159265358979323846264338327950288419716939937510", "3.14159265358979323846264338327950288419716939937510")]
        public void FromBigDecimalWritesSpecificationDecimalText(string value, string expected)
        {
            var parsed = BigDecimal.Parse(value, CultureInfo.InvariantCulture);
            Assert.AreEqual(expected, StringUtils.FromBigDecimal(parsed));
            Assert.AreEqual(expected, StringUtils.FromBigDecimal((BigDecimal?)parsed));
            Assert.IsNull(StringUtils.FromBigDecimal((BigDecimal?)null));
        }

        [TestMethod]
        [DataRow("1.50")]
        [DataRow("-98765432109876543210.98765432109876543210")]
        [DataRow("1E+3")]
        [DataRow("1E-40")]
        public void WriteBigDecimalValueRoundTrips(string text)
        {
            var value = BigDecimal.Parse(text, CultureInfo.InvariantCulture);
            string json;
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    writer.WriteStartArray();
                    StringUtils.WriteBigDecimalValue(writer, value);
                    writer.WriteEndArray();
                }
                json = Encoding.UTF8.GetString(stream.ToArray());
            }

            Assert.AreEqual("[" + StringUtils.FromBigDecimal(value) + "]", json);
            using (var document = JsonDocument.Parse(json))
            {
                Assert.AreEqual(JsonValueKind.Number, document.RootElement[0].ValueKind);
            }

            // Reading back what was written gives the same coefficient and scale. The specification's text form
            // keeps an exponent when the scale is negative, so 1E+3 (unscaled 1, scale -3) no longer comes back
            // flattened to 1000 at scale 0.
            var readBack = UnmarshallJson(BigDecimalUnmarshaller.Instance, json.Substring(1, json.Length - 2));
            Assert.AreEqual(value, readBack);
            Assert.AreEqual(value.UnscaledValue, readBack.UnscaledValue);
            Assert.AreEqual(value.Scale, readBack.Scale);
        }

        [TestMethod]
        public void BigDecimalUsesInvariantCultureUnderOtherCultures()
        {
            foreach (var cultureName in new[] { "nb-NO", "de-DE", "ar-SA" })
            {
                RunInCulture(cultureName, () =>
                {
                    var value = UnmarshallJson(BigDecimalUnmarshaller.Instance, "-1.5");
                    Assert.AreEqual(new BigInteger(-15), value.UnscaledValue);
                    Assert.AreEqual(1, value.Scale);
                    Assert.AreEqual("-1.5", StringUtils.FromBigDecimal(value));
                    Assert.AreEqual(new BigInteger(-15), UnmarshallXml(BigDecimalUnmarshaller.Instance, "-1.5").UnscaledValue);
                });
            }
        }

        private static void RunInCulture(string cultureName, Action action)
        {
            var original = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
                action();
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = original;
            }
        }

        /// <summary>
        /// The conversion digit limit the specification requires every SDK to support by default.
        /// </summary>
        private const int SpecificationDigitLimit = 4300;

        private static string Nines(int count) => new string('9', count);

        /// <summary>
        /// The boundary case the specification names: a negative bigInteger of 4,300 nines, and a bigDecimal
        /// with that coefficient at scale 2, must round-trip exactly under the default limit.
        /// </summary>
        [TestMethod]
        public void ValuesAtTheDefaultDigitLimitRoundTrip()
        {
            var text = "-" + Nines(SpecificationDigitLimit);
            var integer = BigInteger.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);

            Assert.AreEqual(integer, UnmarshallJson(BigIntegerUnmarshaller.Instance, text));
            Assert.AreEqual(integer, UnmarshallXml(BigIntegerUnmarshaller.Instance, text));
            Assert.AreEqual(text, StringUtils.FromBigInteger(integer));

            var decimalValue = new BigDecimal(integer, 2);
            var readBack = UnmarshallJson(BigDecimalUnmarshaller.Instance, StringUtils.FromBigDecimal(decimalValue));
            Assert.AreEqual(integer, readBack.UnscaledValue);
            Assert.AreEqual(2, readBack.Scale);
        }

        [TestMethod]
        public void DigitsBeyondTheDefaultLimitAreRejected()
        {
            var tooMany = Nines(SpecificationDigitLimit + 1);
            var value = BigInteger.Parse(tooMany, NumberStyles.Integer, CultureInfo.InvariantCulture);

            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(BigIntegerUnmarshaller.Instance, tooMany));
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(BigDecimalUnmarshaller.Instance, tooMany));
            Assert.ThrowsExactly<OverflowException>(() => StringUtils.FromBigInteger(value));
            Assert.ThrowsExactly<OverflowException>(() => StringUtils.FromBigDecimal(new BigDecimal(value, 0)));
        }

        /// <summary>
        /// A compact exponent is cheap to store as a bigDecimal scale but expensive to expand into a
        /// bigInteger, so the same six bytes are accepted for one type and rejected for the other.
        /// </summary>
        [TestMethod]
        public void CompactExponentIsRejectedForBigIntegerAndAcceptedForBigDecimal()
        {
            Assert.ThrowsExactly<OverflowException>(() => UnmarshallJson(BigIntegerUnmarshaller.Instance, "1E5000"));

            var value = UnmarshallJson(BigDecimalUnmarshaller.Instance, "1E5000");
            Assert.AreEqual(BigInteger.One, value.UnscaledValue);
            Assert.AreEqual(-5000, value.Scale);
        }

        [TestMethod]
        public void AHigherDigitLimitAllowsLargerValues()
        {
            var text = Nines(SpecificationDigitLimit + 1);
            var expected = BigInteger.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);

            Assert.ThrowsExactly<OverflowException>(() => StringUtils.ParseBigInteger(text, SpecificationDigitLimit));
            Assert.AreEqual(expected, StringUtils.ParseBigInteger(text, SpecificationDigitLimit + 1));

            Assert.ThrowsExactly<OverflowException>(() => StringUtils.ParseBigDecimal(text, SpecificationDigitLimit));
            Assert.AreEqual(expected, StringUtils.ParseBigDecimal(text, SpecificationDigitLimit + 1).UnscaledValue);
        }

        [TestMethod]
        public void MaxNumericConversionDigitsDefaultsToTheSpecificationLimitAndMustBePositive()
        {
            var config = new MockClientConfig();
            Assert.AreEqual(SpecificationDigitLimit, config.MaxNumericConversionDigits);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => config.MaxNumericConversionDigits = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => config.MaxNumericConversionDigits = -1);

            // The specification requires only that the limit stay finite, so a caller may lower it as well as raise it.
            config.MaxNumericConversionDigits = 1;
            Assert.AreEqual(1, config.MaxNumericConversionDigits);
            config.MaxNumericConversionDigits = 1_000_000;
            Assert.AreEqual(1_000_000, config.MaxNumericConversionDigits);
        }

        /// <summary>
        /// A request marshalled outside the pipeline, such as when presigning, has no client to take the limit
        /// from and keeps the default.
        /// </summary>
        [TestMethod]
        public void RequestOverloadsUseTheDefaultLimitOutsideThePipeline()
        {
            var tooMany = BigInteger.Parse(Nines(SpecificationDigitLimit + 1), NumberStyles.Integer, CultureInfo.InvariantCulture);

            Assert.ThrowsExactly<OverflowException>(() => StringUtils.FromBigInteger(tooMany, (Amazon.Runtime.Internal.IRequest)null));
            Assert.ThrowsExactly<OverflowException>(() => StringUtils.FromBigDecimal(new BigDecimal(tooMany, 0), (Amazon.Runtime.Internal.IRequest)null));
        }

        [TestMethod]
        public void UnmarshallerContextDefaultsToTheSpecificationDigitLimit()
        {
            var stream = Utils.CreateStreamFromString("[1]");
            var context = new JsonUnmarshallerContext(stream, false, null);

            Assert.AreEqual(SpecificationDigitLimit, context.MaxNumericConversionDigits);
        }

        private static T UnmarshallJson<T>(IJsonUnmarshaller<T, JsonUnmarshallerContext> unmarshaller, string json)
        {
            var stream = Utils.CreateStreamFromString("[" + json + "]");
            var context = new JsonUnmarshallerContext(stream, false, null);
            var reader = new StreamingUtf8JsonReader(stream);
            context.Read(ref reader);
            return unmarshaller.Unmarshall(context, ref reader);
        }

        /// <summary>
        /// Unmarshalls the text of a single element the way generated XML unmarshallers do:
        /// the context is positioned on the element's start tag before the unmarshaller runs.
        /// </summary>
        private static T UnmarshallXml<T>(IXmlUnmarshaller<T, XmlUnmarshallerContext> unmarshaller, string text)
        {
            return UnmarshallXml(unmarshaller, "<R><V>" + text + "</V></R>", "/R/V");
        }

        private static T UnmarshallXml<T>(IXmlUnmarshaller<T, XmlUnmarshallerContext> unmarshaller, string xml, string path)
        {
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
            using (var context = new XmlUnmarshallerContext(stream, false, null))
            {
                while (context.Read())
                {
                    if (context.IsStartElement && context.CurrentPath == path)
                    {
                        return unmarshaller.Unmarshall(context);
                    }
                }
            }

            throw new InvalidOperationException($"Element {path} not found in {xml}");
        }
    }
}
