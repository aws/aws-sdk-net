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
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Amazon.Runtime.Internal.Transform;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class S3UnmarshallerTests
    {
        [DataRow("2034-01-01T00:00:00Z", true)]
        [DataRow("2023-11-02 08:43:04 -0400", true)]
        [DataRow("Invalid Date", false)]
        [DataRow("access plus 1 month", false)]
        [DataRow("2023-10-12 23:00:00 UTC", false)]
        [DataRow("Thu, 01 Jan 1970 00:00:00 UTC", false)]
        [DataRow("Tue, 15 Apr 2014 07:17:09 UTC", false)]
        [DataRow("10/21/2018", true)]
        [DataRow("Expires: Thu, 9 Sep 2013 14:19:41 GMT", false)]
        [DataRow("01 dec 2100", true)]
        [DataRow("Sun, 31 Aug 2031 20:56:53 GMT+00:00", false)]
        [DataRow("Sun, 22 Oct 23 00:45:02 UTC", false)]
        [DataRow("{ts '2023-10-10 09:27:14'}", false)]
        [DataRow("Tue, 01 Jan 2014 12:00:00 GMT", false)]
        [DataRow("Sat, 10 Jan 2049 00:00:00 GMT", false)]
        [DataRow("Thu, 31 Dec 2057 23:55:55 GMT", false)]
        [TestMethod]
        [TestCategory("S3")]
        public void GetObjectMetadataUnmarshallHandleInvalidDates(string expiresValue, bool isValidDate)
        {
            var responseData = new WebResponseData()
            {
                Headers = new Dictionary<string, string>
                {
                    { "Expires", expiresValue },
                    { "x-amzn-RequestId", "test-request-id" }
                }
            };

            var context = new XmlUnmarshallerContext(new MemoryStream(), false, responseData);
            var response = (GetObjectMetadataResponse)
                GetObjectMetadataResponseUnmarshaller.Instance.UnmarshallResponse(context);

            Assert.AreEqual(response.ExpiresString, expiresValue);
        }

        // A HEAD 404 has no body. S3FileInfo.Exists and callers like the PowerShell S3 drive catch it as an
        // AmazonS3Exception with ErrorCode "NotFound", so it must not be unmarshalled as the modeled NotFound.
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

        // https://github.com/aws/aws-sdk-net/issues/4627
        [TestMethod]
        [TestCategory("S3")]
        public void ListVersions_NameAfterVersions_SetsBucketName()
        {
            var context = XmlContext("<ListVersionsResult><Version/><Name>my-bucket</Name></ListVersionsResult>");
            var response = (ListVersionsResponse)ListVersionsResponseUnmarshaller.Instance.Unmarshall(context);
            Assert.AreEqual("my-bucket", response.Versions[0].BucketName);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void ListObjects_NameAfterContents_SetsBucketName()
        {
            var context = XmlContext("<ListBucketResult><Contents/><Name>my-bucket</Name></ListBucketResult>");
            var response = (ListObjectsResponse)ListObjectsResponseUnmarshaller.Instance.Unmarshall(context);
            Assert.AreEqual("my-bucket", response.S3Objects[0].BucketName);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void ListObjectsV2_NameAfterContents_SetsBucketName()
        {
            var context = XmlContext("<ListBucketResult><Contents/><Name>my-bucket</Name><KeyCount>1</KeyCount></ListBucketResult>");
            var response = (ListObjectsV2Response)ListObjectsV2ResponseUnmarshaller.Instance.Unmarshall(context);
            Assert.AreEqual("my-bucket", response.S3Objects[0].BucketName);
        }

        private static XmlUnmarshallerContext XmlContext(string xml) => new XmlUnmarshallerContext(new MemoryStream(Encoding.UTF8.GetBytes(xml)), false, new WebResponseData());
    }
}
