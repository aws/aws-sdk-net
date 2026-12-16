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
#if NETFRAMEWORK
using System;
using Amazon.S3;
using Amazon.S3.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class S3IOSameObjectTests
    {
        // A strict mock with no setups fails on any S3 call, so these tests also prove nothing was sent.
        private static IAmazonS3 Client() => new Mock<IAmazonS3>(MockBehavior.Strict).Object;

        [TestMethod]
        [TestCategory("S3")]
        [DataRow("d", @"d\sub")]
        [DataRow("d", "d")]
        [DataRow(@"d\sub", "d")]
        public void MoveTo_DestinationIsSourceOrInsideIt_Throws(string source, string destination)
        {
            var client = Client();
            Assert.ThrowsExactly<ArgumentException>(() =>
                new S3DirectoryInfo(client, "bucket", source).MoveTo(new S3DirectoryInfo(client, "bucket", destination)));
        }

        [TestMethod]
        [TestCategory("S3")]
        public void Replace_DestinationIsSource_Throws()
        {
            // Same S3 key spelled with different separators, through different client instances.
            Assert.ThrowsExactly<ArgumentException>(() =>
                new S3FileInfo(Client(), "bucket", @"d\x").Replace(new S3FileInfo(Client(), "bucket", "d/x"), null));
        }

        [TestMethod]
        [TestCategory("S3")]
        public void Replace_BackupIsSource_Throws()
        {
            var client = Client();
            Assert.ThrowsExactly<ArgumentException>(() =>
                new S3FileInfo(client, "bucket", @"d\x").Replace(new S3FileInfo(client, "bucket", @"d\y"), new S3FileInfo(client, "bucket", "d/x")));
        }
    }
}
#endif
