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
using System.Text.RegularExpressions;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// Covers the "part" query marker that routes a pre-signed url to the GetPart operation.
    /// GetPart is selected implicitly: a GET carrying both UploadId and PartNumber targets a part of
    /// an in-progress multipart upload, so the marker is added. Every other combination must keep the
    /// url it produced before GetPart existed.
    /// </summary>
    [TestClass]
    public class GetPartPreSignedUrlTests
    {
        // Matches "part" only as a standalone, valueless query string token. The anchoring carries
        // weight here: "part" is a prefix of "partNumber", so an unanchored match would fire on any
        // url that merely carries a part number, including the ones asserted below to have no marker.
        private static readonly Regex GetPartMarker = new Regex(@"(?:\?|&)part(?:&|$)");

        private static string PreSign(HttpVerb verb, string uploadId, int? partNumber)
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = "test-bucket",
                Key = "test/key.txt",
                Expires = DateTime.UtcNow.AddMinutes(15),
                Verb = verb,
                UploadId = uploadId,
                PartNumber = partNumber
            };

            var config = new AmazonS3Config { RegionEndpoint = RegionEndpoint.USEast1 };
            using (var client = new AmazonS3Client("access", "secret", config))
            {
                return client.GetPreSignedURL(request);
            }
        }

        [TestMethod]
        [TestCategory("S3")]
        public void GetWithUploadIdAndPartNumber_AddsGetPartMarker()
        {
            var url = PreSign(HttpVerb.GET, "test-upload-id", 1);
            var query = new Uri(url).Query;

            Assert.IsTrue(GetPartMarker.IsMatch(query), "Expected a valueless part marker in: " + query);
            Assert.IsTrue(query.Contains("uploadId=test-upload-id"), query);
            Assert.IsTrue(query.Contains("partNumber=1"), query);
            Assert.IsTrue(query.Contains("X-Amz-Signature="), query);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void GetPartMarkerHasNoValue()
        {
            var query = new Uri(PreSign(HttpVerb.GET, "test-upload-id", 1)).Query;

            // "part=" would be a distinct resource to S3, and "part=true" doubly so. Anchored so that
            // "partNumber=1" cannot be misread as the marker having been given a value.
            Assert.IsFalse(Regex.IsMatch(query, @"(?:\?|&)part="), query);
        }

        [TestMethod]
        [TestCategory("S3")]
        [DataRow(HttpVerb.PUT, "test-upload-id", 1, DisplayName = "UploadPart keeps its url")]
        [DataRow(HttpVerb.DELETE, "test-upload-id", 1, DisplayName = "DELETE is not GetPart")]
        [DataRow(HttpVerb.HEAD, "test-upload-id", 1, DisplayName = "HEAD is not GetPart")]
        public void NonGetVerbs_DoNotAddGetPartMarker(HttpVerb verb, string uploadId, int partNumber)
        {
            var query = new Uri(PreSign(verb, uploadId, partNumber)).Query;

            Assert.IsFalse(GetPartMarker.IsMatch(query), "Unexpected part marker in: " + query);
            Assert.IsTrue(query.Contains("uploadId=" + uploadId), query);
            Assert.IsTrue(query.Contains("partNumber=" + partNumber), query);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void GetWithUploadIdOnly_DoesNotAddGetPartMarker()
        {
            var query = new Uri(PreSign(HttpVerb.GET, "test-upload-id", null)).Query;

            Assert.IsFalse(GetPartMarker.IsMatch(query), "Unexpected part marker in: " + query);
            Assert.IsTrue(query.Contains("uploadId=test-upload-id"), query);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void GetWithPartNumberOnly_DoesNotAddGetPartMarker()
        {
            // A GET with partNumber but no uploadId is a ranged GetObject read of a completed object.
            var query = new Uri(PreSign(HttpVerb.GET, null, 1)).Query;

            Assert.IsFalse(GetPartMarker.IsMatch(query), "Unexpected part marker in: " + query);
            Assert.IsTrue(query.Contains("partNumber=1"), query);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void PlainGetObject_DoesNotAddGetPartMarker()
        {
            var query = new Uri(PreSign(HttpVerb.GET, null, null)).Query;

            Assert.IsFalse(GetPartMarker.IsMatch(query), "Unexpected part marker in: " + query);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void PreSignedUrlMatchesTheGeneratedGetPartOperation()
        {
            // The pre-signed url is hand-assembled while the operation is marshalled from the model.
            // They have to agree on the marker, or a pre-signed url would reach a different resource
            // than the SDK call it is meant to stand in for.
            var marshalled = S3ArnTestUtils.RunMockRequest(
                new GetPartRequest
                {
                    BucketName = "test-bucket",
                    Key = "test/key.txt",
                    UploadId = "test-upload-id",
                    PartNumber = 1
                },
                GetPartRequestMarshaller.Instance);

            Assert.IsTrue(marshalled.SubResources.ContainsKey("part"), "Marshaller dropped the part marker.");
            Assert.IsNull(marshalled.SubResources["part"], "The part marker must be valueless.");
            Assert.AreEqual("GET", marshalled.HttpMethod);

            var query = new Uri(PreSign(HttpVerb.GET, "test-upload-id", 1)).Query;
            Assert.IsTrue(GetPartMarker.IsMatch(query), query);
        }

        [TestMethod]
        [TestCategory("S3")]
        public void GetPartMarkerCoexistsWithRequestPayer()
        {
            // RequestPayer is the only other parameter GetPart accepts that GetPreSignedUrlRequest
            // can set. VersionId is deliberately not exercised here: GetPart reads a part of an
            // upload that is still in progress, which has no object version yet, so GetPartRequest
            // has no VersionId member and neither does any other multipart operation.
            var request = new GetPreSignedUrlRequest
            {
                BucketName = "test-bucket",
                Key = "test/key.txt",
                Expires = DateTime.UtcNow.AddMinutes(15),
                Verb = HttpVerb.GET,
                UploadId = "test-upload-id",
                PartNumber = 2,
                RequestPayer = RequestPayer.Requester
            };

            var config = new AmazonS3Config { RegionEndpoint = RegionEndpoint.USEast1 };
            using (var client = new AmazonS3Client("access", "secret", config))
            {
                var query = new Uri(client.GetPreSignedURL(request)).Query;

                Assert.IsTrue(GetPartMarker.IsMatch(query), "Expected a part marker in: " + query);
                Assert.IsTrue(query.Contains("x-amz-request-payer=requester"), query);
                Assert.IsTrue(query.Contains("partNumber=2"), query);
            }
        }

        [TestMethod]
        [TestCategory("S3")]
        public void VersionedGetObject_KeepsVersionIdAndAddsNoMarker()
        {
            // versionId is the sub-resource emitted immediately before the part marker block, so it is
            // the one most exposed to being displaced by it. A versioned GetObject is the shape that
            // legitimately carries versionId, which makes it the right place to pin that.
            var request = new GetPreSignedUrlRequest
            {
                BucketName = "test-bucket",
                Key = "test/key.txt",
                Expires = DateTime.UtcNow.AddMinutes(15),
                Verb = HttpVerb.GET,
                VersionId = "test-version-id"
            };

            var config = new AmazonS3Config { RegionEndpoint = RegionEndpoint.USEast1 };
            using (var client = new AmazonS3Client("access", "secret", config))
            {
                var query = new Uri(client.GetPreSignedURL(request)).Query;

                Assert.IsTrue(query.Contains("versionId=test-version-id"), query);
                Assert.IsFalse(GetPartMarker.IsMatch(query), "Unexpected part marker in: " + query);
            }
        }
    }
}
