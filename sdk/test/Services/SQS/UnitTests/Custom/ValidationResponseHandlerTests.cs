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
using System.Security.Cryptography;
using System.Text;
using Amazon.SQS;
using Amazon.SQS.Internal;
using Amazon.SQS.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK_DotNet.UnitTests
{
    [TestClass]
    [TestCategory("SQS")]
    public class ValidationResponseHandlerTests
    {
        [TestMethod]
        [DataRow("", "d41d8cd98f00b204e9800998ecf8427e")]
        [DataRow("Hello, world!", "6cd3556deb0da54bca060b4c39479839")]
        [DataRow("héllo 世界 🚀", null)]
        public void CalculateAndCompareMD5_String_MatchesReferenceAndIsCaseInsensitive(string body, string knownMd5)
        {
            var expected = knownMd5 ?? ComputeReferenceMd5(Encoding.UTF8.GetBytes(body));
            var actual = ValidationResponseHandler.CalculateMD5(body);

            Assert.AreEqual(expected, actual);
            Assert.IsTrue(ValidationResponseHandler.CompareMD5(body, expected));
            Assert.IsTrue(ValidationResponseHandler.CompareMD5(body, expected.ToUpperInvariant()));
            Assert.IsFalse(ValidationResponseHandler.CompareMD5(body, "00000000000000000000000000000000"));
            Assert.IsFalse(ValidationResponseHandler.CompareMD5(body, "short"));
            Assert.IsFalse(ValidationResponseHandler.CompareMD5(body, null));
        }

        [TestMethod]
        public void CalculateAndCompareMD5_LargeStringAboveStackAllocThreshold_MatchesReference()
        {
            var largeBody = new string('x', 4096) + "🚀";
            var expected = ComputeReferenceMd5(Encoding.UTF8.GetBytes(largeBody));

            Assert.AreEqual(expected, ValidationResponseHandler.CalculateMD5(largeBody));
            Assert.IsTrue(ValidationResponseHandler.CompareMD5(largeBody, expected));
        }

        [TestMethod]
        public void CalculateAndCompareMD5_MessageAttributes_AllTypesAndOrdinalSort_MatchesSpec()
        {
            var binaryPayload = new byte[] { 0x01, 0x02, 0xFF, 0x00, 0xAB };
            // Non-exposable MemoryStream exercises the ToArray fallback path.
            var nonExposableMs = new MemoryStream(binaryPayload, 0, binaryPayload.Length, writable: false, publiclyVisible: false);

            var attrs = new Dictionary<string, MessageAttributeValue>
            {
                ["z-attr"] = new MessageAttributeValue { DataType = "String", StringValue = "héllo" },
                ["A-attr"] = new MessageAttributeValue { DataType = "Binary", BinaryValue = new MemoryStream(binaryPayload) },
                ["m-attr"] = new MessageAttributeValue { DataType = "Binary.Custom", BinaryValue = nonExposableMs },
                ["b-list"] = new MessageAttributeValue { DataType = "String.List", StringListValues = new List<string> { "one", "two" } },
                ["c-binlist"] = new MessageAttributeValue
                {
                    DataType = "Binary.List",
                    BinaryListValues = new List<MemoryStream> { new MemoryStream(new byte[] { 1, 2 }), new MemoryStream(new byte[] { 3 }) }
                },
            };

            // Build reference byte stream per SQS MD5 attribute specification (ordinal sort: A-attr, b-list, c-binlist, m-attr, z-attr).
            using (var expectedStream = new MemoryStream())
            {
                WriteSpecString(expectedStream, "A-attr");
                WriteSpecString(expectedStream, "Binary");
                expectedStream.WriteByte(2);
                WriteSpecBytes(expectedStream, binaryPayload);

                WriteSpecString(expectedStream, "b-list");
                WriteSpecString(expectedStream, "String.List");
                expectedStream.WriteByte(3);
                WriteSpecString(expectedStream, "one");
                WriteSpecString(expectedStream, "two");

                WriteSpecString(expectedStream, "c-binlist");
                WriteSpecString(expectedStream, "Binary.List");
                expectedStream.WriteByte(4);
                WriteSpecBytes(expectedStream, new byte[] { 1, 2 });
                WriteSpecBytes(expectedStream, new byte[] { 3 });

                WriteSpecString(expectedStream, "m-attr");
                WriteSpecString(expectedStream, "Binary.Custom");
                expectedStream.WriteByte(2);
                WriteSpecBytes(expectedStream, binaryPayload);

                WriteSpecString(expectedStream, "z-attr");
                WriteSpecString(expectedStream, "String");
                expectedStream.WriteByte(1);
                WriteSpecString(expectedStream, "héllo");

                var expectedMd5 = ComputeReferenceMd5(expectedStream.ToArray());
                var actualMd5 = ValidationResponseHandler.CalculateMD5(attrs);

                Assert.AreEqual(expectedMd5, actualMd5);
                Assert.IsTrue(ValidationResponseHandler.CompareMD5(attrs, expectedMd5));
                Assert.IsTrue(ValidationResponseHandler.CompareMD5(attrs, expectedMd5.ToUpperInvariant()));
                Assert.IsFalse(ValidationResponseHandler.CompareMD5(attrs, "00000000000000000000000000000000"));
            }
        }

        [TestMethod]
        public void ValidateSendMessageAndBatch_OutOfOrderResults_ValidatesAndThrowsOnMismatch()
        {
            var attrs = new Dictionary<string, MessageAttributeValue>
            {
                ["k1"] = new MessageAttributeValue { DataType = "String", StringValue = new string('a', 600) }
            };
            var body1 = "body-one";
            var body2 = "body-two";
            var md5Body1 = ValidationResponseHandler.CalculateMD5(body1);
            var md5Body2 = ValidationResponseHandler.CalculateMD5(body2);
            var md5Attrs = ValidationResponseHandler.CalculateMD5(attrs);

            var sendReq = new SendMessageRequest { MessageBody = body1, MessageAttributes = attrs };
            var sendResp = new SendMessageResponse { MD5OfMessageBody = md5Body1, MD5OfMessageAttributes = md5Attrs };
            ValidationResponseHandler.ValidateSendMessage(sendReq, sendResp);

            var badSendResp = new SendMessageResponse { MD5OfMessageBody = md5Body1, MD5OfMessageAttributes = "00000000000000000000000000000000" };
            Assert.ThrowsExactly<AmazonSQSException>(() => ValidationResponseHandler.ValidateSendMessage(sendReq, badSendResp));

            var batchReq = new SendMessageBatchRequest
            {
                Entries = new List<SendMessageBatchRequestEntry>
                {
                    new SendMessageBatchRequestEntry { Id = "id1", MessageBody = body1, MessageAttributes = attrs },
                    new SendMessageBatchRequestEntry { Id = "id2", MessageBody = body2 }
                }
            };
            var batchResp = new SendMessageBatchResponse
            {
                Successful = new List<SendMessageBatchResultEntry>
                {
                    // Reversed order to exercise non-hint scan path.
                    new SendMessageBatchResultEntry { Id = "id2", MessageId = "m2", MD5OfMessageBody = md5Body2 },
                    new SendMessageBatchResultEntry { Id = "id1", MessageId = "m1", MD5OfMessageBody = md5Body1, MD5OfMessageAttributes = md5Attrs }
                }
            };
            ValidationResponseHandler.ValidateSendMessageBatch(batchReq, batchResp);
        }

        private static string ComputeReferenceMd5(byte[] bytes)
        {
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(bytes);
                var sb = new StringBuilder(32);
                for (int i = 0; i < hash.Length; i++)
                    sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        private static void WriteSpecString(Stream s, string value)
        {
            WriteSpecBytes(s, Encoding.UTF8.GetBytes(value));
        }

        private static void WriteSpecBytes(Stream s, byte[] bytes)
        {
            int len = bytes.Length;
            s.WriteByte((byte)(len >> 24));
            s.WriteByte((byte)(len >> 16));
            s.WriteByte((byte)(len >> 8));
            s.WriteByte((byte)len);
            s.Write(bytes, 0, bytes.Length);
        }
    }
}
