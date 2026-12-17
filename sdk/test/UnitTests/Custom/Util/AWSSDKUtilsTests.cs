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
using Amazon.Runtime.Internal;
using Amazon.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class AWSSDKUtilsTests
    {
        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestUserAgentValue()
        {
            var metadataType = typeof(AWSSDKUtils);
            var fi = metadataType.GetField("_userAgent", BindingFlags.NonPublic | BindingFlags.Static);
            var userAgentValue = fi.GetValue(null) as string;
            Assert.IsNotNull(userAgentValue);

            //The user-agent will have a format similar to one of the following depending on OS and version of .NET:
            //aws-sdk-dotnet-coreclr/ aws-sdk-dotnet-core/3.3.31.8 .NET_Core/4.6.27129.04 OS/Microsoft_Windows_10.0.17134
            var regex = new System.Text.RegularExpressions.Regex("aws-sdk-dotnet-.+md/aws-sdk-dotnet-core#");
            Assert.IsTrue(regex.IsMatch(userAgentValue));
        }

#if NETFRAMEWORK
        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestNewUserAgentValue()
        {
            var metadataType = typeof(AWSSDKUtils);
            var fi = metadataType.GetField("_userAgent", BindingFlags.NonPublic | BindingFlags.Static);
            var userAgentValue = fi.GetValue(null) as string;
            Assert.IsNotNull(userAgentValue);

            //The user-agent will have a format similar to one of the following depending on OS and version of .NET:
            //"aws-sdk-dotnet-45/3.7.300.16 md/aws-sdk-dotnet-core#3.7.300.16 ua/2.0 os/windows#6.2.9200.0 lang/.NET_Runtime#4.0 md/.NET_Framework#4.8.09037"
            var regexStr = @"aws-sdk-dotnet-([^ ]+) +ua/([\d.]+) +os/([^ ]+) +lang/.+#([\d.]+) +md/.NET_Framework#([\d.]+) .+";
            var regex = new System.Text.RegularExpressions.Regex(regexStr);
            Assert.IsTrue(regex.IsMatch(userAgentValue), $"User agent \"{userAgentValue}\" fails regex \"{regexStr}\"");
            Assert.IsTrue(userAgentValue.Contains("md/aws-sdk-dotnet-core#"));
        }
#endif

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [DataRow("qqdglmcdoxtqiwwlucjv      xtehwhfhchtkhgoufyzgtkxvgcmcyvifp  sgseqpnzvaecjcwdjsylcilfkh", "qqdglmcdoxtqiwwlucjv xtehwhfhchtkhgoufyzgtkxvgcmcyvifp sgseqpnzvaecjcwdjsylcilfkh")]
        [DataRow("input \ttext", "input text")]
        [DataRow("input \ntext", "input text")]
        [DataRow("input \r\ntext", "input text")]
        [DataRow("input\ttext", "input text")]
        [DataRow(" input text ", " input text ")]
        [DataRow("input\u00A0text", "input text")]
        [DataRow("input \u3000 text", "input text")]
        [DataRow("input\u2028text", "input text")]
        // Non-ASCII characters that are not whitespace, before and after whitespace to compress.
        [DataRow("caf\u00E9  au\tlait", "caf\u00E9 au lait")]
        [DataRow("a\u200Bb  c\u00E9", "a\u200Bb c\u00E9")]
        // Values longer than one vector width, with the whitespace to compress near the end.
        [DataRow("aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end\tvalue", "aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end value")]
        [DataRow("aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end  value", "aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end value")]
        [DataRow("aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0\u00A0end", "aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end")]
        // Existing behavior: a value that starts with a whitespace character other than ' ' is returned unchanged.
        [DataRow("\tinput  text", "\tinput  text")]
        [DataRow("\u00A0input\ttext", "\u00A0input\ttext")]
        public void CompressSpaces_ReplacesWhitespaceWithSingleSpace_WhenInputContainsVariousWhitespaceCharacters(string inputText, string expected)
        {
            var compressed = AWSSDKUtils.CompressSpaces(inputText);
            Assert.AreEqual(expected, compressed);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [DataRow("input text")]
        [DataRow("aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0")]
        public void CompressSpaces_ReturnsSameString_WhenInputContainsSingleSpaceOnly(string input)
        {
            var compressed = AWSSDKUtils.CompressSpaces(input);
            Assert.AreSame(input, compressed);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [DataRow("  hello world  ", "hello world")]
        [DataRow("  hello   world  ", "hello world")]
        [DataRow("hello world", "hello world")]
        [DataRow(" A  B  C  ", "A B C")]
        [DataRow("   A   B \tC D ", "A B C D")]
        [DataRow("   AB  C D  ", "AB C D")]
        [DataRow("A  B C  D  ", "A B C D")]
        [DataRow("  ", "")]
        [DataRow("hello\u00A0world", "hello world")]
        [DataRow("  \u00A0hello\u2003 world\t", "hello world")]
        [DataRow("aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end\tvalue  ", "aws-sdk-dotnet-coreclr/4.0.0.0 ua/2.0 os/linux lang/.NET_Core#10.0 md/aws-sdk-dotnet-core#4.0.0.0 end value")]
        // Existing behavior: a value that starts with a whitespace character other than ' ' is only trimmed.
        [DataRow("\thello  world", "hello  world")]
        public void CompressSpaces_TrimsLeadingAndTrailing_WhenTrimIsTrue(string inputText, string expected)
        {
            var compressed = AWSSDKUtils.CompressSpaces(inputText, trim: true);
            Assert.AreEqual(expected, compressed);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestIsAbsolutePathBadInput()
        {
            Assert.IsFalse(AWSSDKUtils.IsAbsolutePath(new string(Path.GetInvalidPathChars())));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestIsAbsolutePathEmpty()
        {
            Assert.IsFalse(AWSSDKUtils.IsAbsolutePath(""));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestIsAbsolutePath()
        {
            Assert.IsTrue(AWSSDKUtils.IsAbsolutePath(Directory.GetCurrentDirectory()));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestIsAbsolutePathFailsForRelative()
        {
            Assert.IsFalse(AWSSDKUtils.IsAbsolutePath(Path.Combine(".", "File")));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void TestIsPropertySet()
        {
            var shape = new Amazon.DynamoDBv2.Model.CreateTableRequest();
            Assert.IsFalse(AWSSDKUtils.IsPropertySet(shape, nameof(shape.DeletionProtectionEnabled)));
            Assert.IsFalse(AWSSDKUtils.IsPropertySet(shape, nameof(shape.TableName)));

            shape.DeletionProtectionEnabled = true;
            shape.TableName = "";

            Assert.IsTrue(AWSSDKUtils.IsPropertySet(shape, nameof(shape.DeletionProtectionEnabled)));
            Assert.IsTrue(AWSSDKUtils.IsPropertySet(shape, nameof(shape.TableName)));

            try
            {
                AWSSDKUtils.IsPropertySet(shape, "foo");
                Assert.Fail();
            }
            catch (Exception e)
            {
                //We expect ArgumentException for non existing properties
                Assert.IsInstanceOfType(e, typeof(ArgumentException));
            }

            try
            {
                AWSSDKUtils.IsPropertySet(Amazon.DynamoDBv2.BillingMode.PAY_PER_REQUEST, "foo");
                Assert.Fail();
            }
            catch (Exception e)
            {
                //We expect ArgumentException for classes in non-Model namespaces
                Assert.IsInstanceOfType(e, typeof(ArgumentException));
            }

            var s3Shape = new Amazon.S3.Model.PutObjectTaggingRequest();
            try
            {
                AWSSDKUtils.IsPropertySet(s3Shape, nameof(s3Shape.BucketName));
                Assert.Fail();
            }
            catch (Exception e)
            {
                //We expect ArgumentException for S3 model classes
                Assert.IsInstanceOfType(e, typeof(ArgumentException));
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixEpochSeconds()
        {
            // Sample UTC value: 9/8/2020 18:48:34
            var expectedDateTime = new DateTime(2020, 9, 8, 18, 48, 34, DateTimeKind.Utc);
            var dateTime = AWSSDKUtils.ConvertFromUnixEpochMilliseconds(1599590914000);

            Assert.AreEqual(expectedDateTime, dateTime);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixDoubleEpochSecondsTruncatesToMilliseconds()
        {
            // 1398796238.005 cannot be represented exactly as a double; the result must still be exactly 5 milliseconds.
            var expectedDateTime = new DateTime(2014, 4, 29, 18, 30, 38, 5, DateTimeKind.Utc);
            Assert.AreEqual(expectedDateTime, AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(1398796238.005));
            Assert.AreEqual(expectedDateTime.AddMilliseconds(118), AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(1398796238.123));
            Assert.AreEqual(expectedDateTime.AddMilliseconds(118), AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(1398796238.1239));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixDoubleEpochSecondsMatchesWrittenMilliseconds()
        {
            // Services write epoch seconds with at most millisecond precision. Whatever runtime is used to convert the
            // double to decimal (the cast rounds to 15 significant digits before .NET 11 and is exact starting with
            // .NET 11), the result must be the millisecond that was written, not the one below it.
            var random = new Random(20261110);
            for (int i = 0; i < 100000; i++)
            {
                // Whole seconds up to 2100-01-01 plus 0 to 3 fractional digits.
                decimal written = random.Next(0, int.MaxValue) * 1.9m;
                written = decimal.Truncate(written) + decimal.Round((decimal)random.NextDouble(), random.Next(0, 4));

                var expected = AWSSDKUtils.EPOCH_START.AddMilliseconds((long)(written * 1000));
                var actual = AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds((double)written);
                Assert.AreEqual(expected, actual, $"Input {written.ToString(CultureInfo.InvariantCulture)}");
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixDoubleEpochSecondsKeeps15DigitsBelowPowerOfTen()
        {
            // Math.Log10 returns the next whole number for these values, which would round to 14 significant digits
            // and carry the value up to the next whole second (999.9999999999994 would become 1000).
            Assert.AreEqual(AWSSDKUtils.EPOCH_START.AddMilliseconds(999999), AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(999.9999999999994));
            Assert.AreEqual(AWSSDKUtils.EPOCH_START.AddMilliseconds(99999999), AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(99999.99999999994));
            Assert.AreEqual(AWSSDKUtils.EPOCH_START.AddMilliseconds(999999999), AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(999999.9999999994));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixDecimalEpochSecondsTruncatesToMilliseconds()
        {
            var expectedDateTime = new DateTime(2025, 11, 8, 9, 30, 2, 123, DateTimeKind.Utc);
            Assert.AreEqual(expectedDateTime, AWSSDKUtils.ConvertFromUnixDecimalEpochSeconds(1762594202.123m));
            Assert.AreEqual(expectedDateTime, AWSSDKUtils.ConvertFromUnixDecimalEpochSeconds(1762594202.1239m));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixEpochSecondsOutOfRangeThrows()
        {
            // Epoch milliseconds sent in a seconds field must not wrap into a valid DateTime.
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AWSSDKUtils.ConvertFromUnixDecimalEpochSeconds(1794182400000m));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AWSSDKUtils.ConvertFromUnixDoubleEpochSeconds(1794182400000));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        public void ConvertFromUnixEpochMilliseconds()
        {
            // Sample UTC value: 9/8/2020 18:48:34.970
            var expectedDateTime = new DateTime(2020, 9, 8, 18, 48, 34, DateTimeKind.Utc).AddMilliseconds(970);
            var dateTime = AWSSDKUtils.ConvertFromUnixEpochMilliseconds(1599590914970);

            Assert.AreEqual(expectedDateTime, dateTime);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [DataRow("Hello World", true, "48656c6c6f20576f726c64")]
        [DataRow("Hello World", false, "48656C6C6F20576F726C64")]
        [TestMethod]
        public void ToHex(string input, bool lowercase, string expectedResult)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            var hexString = AWSSDKUtils.ToHex(bytes, lowercase);

            Assert.AreEqual(expectedResult, hexString);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        [DataRow(null, null)]
        [DataRow("no-delimiters-at-all", "")]
        [DataRow("delimiter-end-of-string.", "")]
        [DataRow("relative-path/no-file-extension", "")]
        [DataRow("relative-path\\no-file-extension", "")]
        [DataRow("relative-path:no-file-extension", "")]
        [DataRow("simple-file.pdf", ".pdf")]
        [DataRow("relative-path/with-file-extension.pdf", ".pdf")]
        [DataRow("relative-path.with-dot/with-file-extension.pdf", ".pdf")]
        public void GetExtension(string input, string expected)
        {
            var actual = AWSSDKUtils.GetExtension(input);

            Assert.AreEqual(expected, actual);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void GenerateMemoryStreamFromString_ReturnsReadableStream_WhenInputIsValid()
        {
            var input = "Hello World";
            var expectedBytes = Encoding.UTF8.GetBytes(input);
            using var memoryStream = AWSSDKUtils.GenerateMemoryStreamFromString(input);
            var actualBytes = new byte[memoryStream.Length];
            memoryStream.Read(actualBytes, 0, actualBytes.Length);
            CollectionAssert.AreEqual(expectedBytes, actualBytes);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void DictionariesAreEqual_ReturnsTrue_WhenDictionariesAreEqual()
        {
            var dict1 = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };
            var dict2 = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };
            Assert.IsTrue(AWSSDKUtils.DictionariesAreEqual(dict1, dict2));
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void DictionariesAreEqual_ReturnsFalse_WhenDictionariesAreNotEqual()
        {
            var dict1 = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };
            var dict2 = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "differentValue" }
            };
            Assert.IsFalse(AWSSDKUtils.DictionariesAreEqual(dict1, dict2));
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [DataRow("")]
        [DataRow(null)]
        [DataRow("12345")]
        [TestMethod]
        public void HexStringToBytes_ThrowsArgumentOutOfRangeException_WhenInputIsInvalid(string input)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AWSSDKUtils.HexStringToBytes(input));
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void HexStringToBytes_ThrowsFormatException_WhenInputIsNotValidHexString()
        {
            Assert.ThrowsExactly<FormatException>(() => AWSSDKUtils.HexStringToBytes("123H"));
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [DataRow("48656c6c6f20576f726c64", "Hello World")]
        [DataRow("48656C6C6F20576F726C64", "Hello World")]
        [TestMethod]
        public void HexStringToBytes_ReturnsCorrectBytes_WhenInputIsValidHexString(string hexString, string expectedString)
        {
            var expectedBytes = Encoding.UTF8.GetBytes(expectedString);
            var actualBytes = AWSSDKUtils.HexStringToBytes(hexString);
            CollectionAssert.AreEqual(expectedBytes, actualBytes);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void GenerateChecksumForBytes_ReturnsCorrectChecksum_WhenHexEncodingIsUsed()
        {
            var input = "Hello World";
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var expectedChecksum = "B10A8DB164E0754105B7A99BE72E3FE5";
            var actualChecksum = AWSSDKUtils.GenerateChecksumForBytes(inputBytes, false);
            Assert.AreEqual(expectedChecksum, actualChecksum);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        [DataRow("https://example.com", "POST\nexample.com\n/")]
        [DataRow("https://example.com/", "POST\nexample.com\n/")]
        [DataRow("https://example.com/path", "POST\nexample.com\n/path")]
        public void CalculateStringToSignV2_ShouldReturnStringWithoutTrailingWhitespace_WhenCalledWithEmptyParameterCollection(string serviceUrl, string expectedResult)
        {
            var actualResult = AWSSDKUtils.CalculateStringToSignV2(new ParameterCollection(), serviceUrl);

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void CalculateStringToSignV2_ShouldReturnStringWithSingleParameter_WhenCalledWithParameterCollectionSizedOne()
        {
            var parameters = new ParameterCollection
            {
                { "param1", "value1" }
            };
            var serviceUrl = "https://example.com/path";
            var actualResult = AWSSDKUtils.CalculateStringToSignV2(parameters, serviceUrl);
            var expectedResult = "POST\nexample.com\n/path\nparam1=value1";
            
            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void CalculateStringToSignV2_ShouldReturnStringWithMultipleParameters_WhenCalledWithNonEmptyParameterCollectionSizedTwo()
        {
            var parameters = new ParameterCollection
            {
                { "param1", "value1" },
                { "param2", "value2" }
            };
            var serviceUrl = "https://example.com/path";
            var actualResult = AWSSDKUtils.CalculateStringToSignV2(parameters, serviceUrl);
            var expectedResult = "POST\nexample.com\n/path\nparam1=value1&param2=value2";

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void CalculateStringToSignV2_ShouldReturnSanitizedString_WhenServiceUrlContainsSpecialCharacters()
        {
            var parameters = new ParameterCollection();
            var serviceUrl = "https://example.com/path with spaces";
            var expectedResult = "POST\nexample.com\n/path%2520with%2520spaces";
            var actualResult = AWSSDKUtils.CalculateStringToSignV2(parameters, serviceUrl);
            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void CalculateStringToSignV2_ShouldReturnSanitizedStringWithoutQuery_WhenServiceUrlContainsQuery()
        {
            var parameters = new ParameterCollection();
            var serviceUrl = "https://example.com/path?query=param";
            var expectedResult = "POST\nexample.com\n/path";
            var actualResult = AWSSDKUtils.CalculateStringToSignV2(parameters, serviceUrl);
            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void CalculateStringToSignV2_ShouldReturnSanitizedStringWithEncodedParameters_WhenParametersContainSpecialCharacters()
        {
            var parameters = new ParameterCollection
            {
                { "param1&", "value1=" }
            };
            var serviceUrl = "https://example.com";
            var expectedResult = "POST\nexample.com\n/\nparam1%26=value1%3D";
            var actualResult = AWSSDKUtils.CalculateStringToSignV2(parameters, serviceUrl);
            Assert.AreEqual(expectedResult, actualResult);
        }

        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_PreservesMilliseconds()
        {
            Assert.AreEqual(1756149554.123m, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(
                new DateTime(2025, 8, 25, 19, 19, 14, 123, DateTimeKind.Utc)));
            Assert.AreEqual(1756149554.456m, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(
                new DateTime(2025, 8, 25, 19, 19, 14, 456, DateTimeKind.Utc)));
        }

        /// <summary>
        /// Whole seconds must carry no fractional digits, so the JSON body written for the many
        /// services that only ever send whole seconds stays byte-identical.
        /// </summary>
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_WholeSecondsHaveNoFraction()
        {
            var actual = AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(
                new DateTime(2025, 8, 25, 19, 19, 14, 0, DateTimeKind.Utc));

            Assert.AreEqual(1756149554m, actual);
            Assert.AreEqual("1756149554", actual.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Sub-millisecond ticks round to the nearest millisecond, matching the Java v2 SDK's
        /// DateUtils.formatUnixTimestampInstant, which builds from Instant#toEpochMilli.
        /// </summary>
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_RoundsSubMillisecondTicks()
        {
            // .1234567 -> .123
            Assert.AreEqual(1756149554.123m, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(
                new DateTime(2025, 8, 25, 19, 19, 14, DateTimeKind.Utc).AddTicks(1234567)));

            // .1235000 -> .124 (rounds up, not truncates)
            Assert.AreEqual(1756149554.124m, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(
                new DateTime(2025, 8, 25, 19, 19, 14, DateTimeKind.Utc).AddTicks(1235000)));
        }

        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_HandlesEpochAndPreEpoch()
        {
            Assert.AreEqual(0m, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(Epoch));
            Assert.AreEqual(-0.123m, AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(
                new DateTime(1969, 12, 31, 23, 59, 59, 877, DateTimeKind.Utc)));
        }

        /// <summary>
        /// A non-UTC DateTime is normalized to UTC first, so the same instant expressed in local
        /// time produces the same epoch value.
        /// </summary>
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_NormalizesNonUtcKind()
        {
            var utc = new DateTime(2025, 8, 25, 19, 19, 14, 123, DateTimeKind.Utc);

            Assert.AreEqual(
                AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(utc),
                AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(utc.ToLocalTime()));
        }

        /// <summary>
        /// The reason this returns decimal rather than reusing ConvertToUnixEpochSecondsDouble:
        /// System.Text.Json formats a double shortest-round-trippable only on inbox builds, and with
        /// "G17" on the netstandard2.0 package build used by net472 - so the double would serialize
        /// as 1756149554.1229999 there. decimal represents the value exactly on every target.
        /// </summary>
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_IsExactWhereDoubleIsNot()
        {
            var timestamp = new DateTime(2025, 8, 25, 19, 19, 14, 123, DateTimeKind.Utc);

            Assert.AreEqual("1756149554.123",
                AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(timestamp).ToString(CultureInfo.InvariantCulture));

            // The double form cannot represent the same value exactly.
            Assert.AreNotEqual("1756149554.123",
                AWSSDKUtils.ConvertToUnixEpochSecondsDouble(timestamp).ToString("G17", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// The whole-second value must agree with the pre-existing whole-second helper, so services
        /// that were already correct stay correct.
        /// </summary>
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ConvertToUnixEpochSecondsDecimal_AgreesWithSecondsStringOnWholeSeconds()
        {
            var timestamp = new DateTime(2025, 8, 25, 19, 19, 14, 0, DateTimeKind.Utc);

            Assert.AreEqual(
                AWSSDKUtils.ConvertToUnixEpochSecondsString(timestamp),
                AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(timestamp).ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// ResolveResourcePathV2 must give the same result as SplitResourcePathIntoSegmentsV2 followed by
        /// JoinResourcePathSegmentsV2, which is how it was implemented before it was rewritten as a single pass.
        /// </summary>
        [TestCategory("UnitTest")]
        [TestCategory("Util")]
        [TestMethod]
        public void ResolveResourcePathV2_WithPathResources_MatchesSplitAndJoin()
        {
            var paths = new[]
            {
                "/", "//", "a", "/a/b/c", "a/b/",
                "2015-03-31/functions/{FunctionName}/invocations",
                "{Bucket}/{Key+}", "{Key+}", "/{Key+}", "{Key+}/",
                "prefix/{Id}/{Id}/suffix",
                "literal with space/\u00FCmlaut/%25/+/:/~-._",
                "{NotAKey}/{Id}", "Id/{Id}/ID", "a//{Id}//b",
                "\uD83D\uDE00/{Id}/\uD800",
            };
            var values = new[]
            {
                null, "", "my-function", "photos/2024/summer/beach day.jpg", "/leading/and/trailing/", "//",
                "a+b:c~d!e*f'g(h)i", "\u00FCmlaut/\u65E5\u672C/\uD83D\uDE00", "%2F already/encoded", "\uDC00lone/\uD800",
                new string('x', 300) + "/" + new string('\u00E9', 200),
            };

            foreach (var path in paths)
            {
                foreach (var value in values)
                {
                    var dictionaries = new List<IDictionary<string, string>>
                    {
                        null,
                        new Dictionary<string, string>(StringComparer.Ordinal) { { "{FunctionName}", value }, { "{Bucket}", "x/y z" }, { "{Id}", value } },
                        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "{id}", value }, { "{bucket}", "other" } },
                        new SortedDictionary<string, string>(StringComparer.Ordinal) { { "{Id}", value }, { "{FunctionName}", "other" } },
                        new Dictionary<string, string> { { "Id", value }, { "a", "other" } },
                    };
                    // A null greedy value throws on both paths, so greedy keys only get non-null values here.
                    if (value != null)
                    {
                        dictionaries.Add(new Dictionary<string, string> { { "{Key+}", value }, { "{Bucket}", "x/y z" } });
                        dictionaries.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "{key+}", value } });
                    }

                    foreach (var d in dictionaries)
                    {
                        var expected = AWSSDKUtils.JoinResourcePathSegmentsV2(AWSSDKUtils.SplitResourcePathIntoSegmentsV2(path, d));
                        Assert.AreEqual(expected, AWSSDKUtils.ResolveResourcePathV2(path, d), $"path '{path}'");
                    }
                }
            }
        }
    }
}
