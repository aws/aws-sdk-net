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
using System.Text;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// CopyObject, CopyPart and CompleteMultipartUpload can report an error in the body of an HTTP 200 response.
    /// A 200 response whose body has no root XML element is therefore not a successful response for these operations.
    /// </summary>
    [TestClass]
    public class S3MissingRootElement200ResponseTests
    {
        private const string XmlDeclaration = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>";
        private const string RequestId = "test-request-id";

        [TestMethod]
        [TestCategory("S3")]
        public void CopyObject_Empty200Body_ThrowsAmazonS3Exception()
        {
            AssertThrows(CopyObjectResponseUnmarshaller.Instance, string.Empty, contentLengthZero: true);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyObject_XmlDeclarationOnly200Body_ThrowsAmazonS3Exception()
        {
            AssertThrows(CopyObjectResponseUnmarshaller.Instance, XmlDeclaration, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyPart_Empty200Body_ThrowsAmazonS3Exception()
        {
            AssertThrows(CopyPartResponseUnmarshaller.Instance, string.Empty, contentLengthZero: true);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyPart_XmlDeclarationOnly200Body_ThrowsAmazonS3Exception()
        {
            AssertThrows(CopyPartResponseUnmarshaller.Instance, XmlDeclaration, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CompleteMultipartUpload_Empty200Body_ThrowsAmazonS3Exception()
        {
            AssertThrows(CompleteMultipartUploadResponseUnmarshaller.Instance, string.Empty, contentLengthZero: true);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CompleteMultipartUpload_XmlDeclarationOnly200Body_ThrowsAmazonS3Exception()
        {
            AssertThrows(CompleteMultipartUploadResponseUnmarshaller.Instance, XmlDeclaration, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyObject_Empty200BodyWithoutContentLength_ThrowsAmazonS3Exception()
        {
            AssertThrows(CopyObjectResponseUnmarshaller.Instance, string.Empty, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyPart_Empty200BodyWithoutContentLength_ThrowsAmazonS3Exception()
        {
            AssertThrows(CopyPartResponseUnmarshaller.Instance, string.Empty, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CompleteMultipartUpload_Empty200BodyWithoutContentLength_ThrowsAmazonS3Exception()
        {
            AssertThrows(CompleteMultipartUploadResponseUnmarshaller.Instance, string.Empty, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyObject_Empty200Body_ThrowsAmazonS3ExceptionFromPipelineContext()
        {
            AssertThrowsFromPipelineContext(CopyObjectResponseUnmarshaller.Instance, string.Empty, contentLengthZero: true);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyPart_XmlDeclarationOnly200Body_ThrowsAmazonS3ExceptionFromPipelineContext()
        {
            AssertThrowsFromPipelineContext(CopyPartResponseUnmarshaller.Instance, XmlDeclaration, contentLengthZero: false);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CompleteMultipartUpload_Empty200Body_ThrowsAmazonS3ExceptionFromPipelineContext()
        {
            AssertThrowsFromPipelineContext(CompleteMultipartUploadResponseUnmarshaller.Instance, string.Empty, contentLengthZero: true);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void PutObject_Empty200Body_ReturnsResponse()
        {
            // PutObject has no response body, so an empty 200 response must keep being accepted.
            var responseData = CreateResponseData(string.Empty, contentLengthZero: true);
            using (var context = PutObjectResponseUnmarshaller.Instance.CreateContext(responseData, false, ToStream(string.Empty), new RequestMetrics(), false))
            {
                var response = PutObjectResponseUnmarshaller.Instance.UnmarshallResponse(context);

                Assert.IsNotNull(response);
            }
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyObject_Valid200Body_ReturnsResponse()
        {
            const string body = "<CopyObjectResult><ETag>\"etag\"</ETag><LastModified>2024-01-01T00:00:00.000Z</LastModified></CopyObjectResult>";
            using (var context = new S3UnmarshallerContext(ToStream(body), false, CreateResponseData(body, contentLengthZero: false), false))
            {
                var response = (CopyObjectResponse)CopyObjectResponseUnmarshaller.Instance.Unmarshall(context);

                Assert.AreEqual("\"etag\"", response.ETag);
            }
        }

        [TestMethod]
        [TestCategory("S3")]
        public void CopyObject_200BodyWithError_ThrowsAmazonS3Exception()
        {
            const string body = "<Error><Code>InternalError</Code><Message>boom</Message></Error>";
            using (var context = new S3UnmarshallerContext(ToStream(body), false, CreateResponseData(body, contentLengthZero: false), false))
            {
                var exception = Assert.ThrowsExactly<AmazonS3Exception>(() => CopyObjectResponseUnmarshaller.Instance.Unmarshall(context));

                Assert.AreEqual("InternalError", exception.ErrorCode);
                Assert.AreEqual("boom", exception.Message);
            }
        }

        private static void AssertThrows(XmlResponseUnmarshaller unmarshaller, string body, bool contentLengthZero)
        {
            using (var context = new S3UnmarshallerContext(ToStream(body), false, CreateResponseData(body, contentLengthZero), false))
            {
                var exception = Assert.ThrowsExactly<AmazonS3Exception>(() => unmarshaller.Unmarshall(context));

                Assert.AreEqual(HttpStatusCode.OK, exception.StatusCode);
                Assert.AreEqual(RequestId, exception.RequestId);
            }
        }

        private static void AssertThrowsFromPipelineContext(XmlResponseUnmarshaller unmarshaller, string body, bool contentLengthZero)
        {
            var responseData = CreateResponseData(body, contentLengthZero);
            using (var context = unmarshaller.CreateContext(responseData, false, ToStream(body), new RequestMetrics(), false))
            {
                Assert.ThrowsExactly<AmazonS3Exception>(() => unmarshaller.UnmarshallResponse(context));
            }
        }

        private static WebResponseData CreateResponseData(string body, bool contentLengthZero)
        {
            var responseData = new WebResponseData
            {
                StatusCode = HttpStatusCode.OK,
                IsSuccessStatusCode = true
            };
            responseData.Headers["x-amz-request-id"] = RequestId;
            if (contentLengthZero)
                responseData.Headers["Content-Length"] = "0";

            return responseData;
        }

        private static MemoryStream ToStream(string body)
        {
            return new MemoryStream(Encoding.UTF8.GetBytes(body));
        }
    }
}
