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
using System.IO;
using System.Net;
using Amazon.Runtime.Internal.Transform;
using Amazon.S3;
using Amazon.S3.Model.Internal.MarshallTransformations;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// A HEAD 404 has no body. S3FileInfo.Exists and callers like the PowerShell S3 drive catch it as an
    /// AmazonS3Exception with ErrorCode "NotFound", so it must not be unmarshalled as the modeled NotFound.
    /// </summary>
    [TestClass]
    public class HeadNotFoundUnmarshallTests
    {
        [TestMethod]
        [TestCategory("S3")]
        public void GetObjectMetadataNotFoundWithoutBodyIsAmazonS3Exception()
        {
            AssertNotFound(GetObjectMetadataResponseUnmarshaller.Instance);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void HeadBucketNotFoundWithoutBodyIsAmazonS3Exception()
        {
            AssertNotFound(HeadBucketResponseUnmarshaller.Instance);
        }

        private static void AssertNotFound(XmlResponseUnmarshaller unmarshaller)
        {
            var responseData = new WebResponseData
            {
                StatusCode = HttpStatusCode.NotFound,
                IsSuccessStatusCode = false
            };
            responseData.Headers["x-amz-request-id"] = "test-request-id";
            var context = new XmlUnmarshallerContext(new MemoryStream(), false, responseData, isException: true);

            var exception = unmarshaller.UnmarshallException(context, null, HttpStatusCode.NotFound);

            Assert.AreEqual(typeof(AmazonS3Exception), exception.GetType());
            Assert.AreEqual("NotFound", exception.ErrorCode);
            Assert.AreEqual(HttpStatusCode.NotFound, exception.StatusCode);
            Assert.AreEqual("test-request-id", exception.RequestId);
        }
    }
}
