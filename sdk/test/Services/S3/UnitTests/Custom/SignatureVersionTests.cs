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
using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Util;
using Amazon.S3;
using Amazon.S3.Internal;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using Amazon.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class SignatureVersionTests
    {
        [TestMethod]
        [TestCategory("S3")]
        public void TestS3OutpostsSigner()
        {
            var signer = new S3Signer();
            
            var outpostsArn = "arn:aws:s3-outposts:us-west-2:123456789012:outpost:op-01234567890123456:accesspoint:myaccesspoint";
            var putObjectRequest = new PutObjectRequest()
            {
                BucketName = outpostsArn,
                Key = "foo.txt",
                ContentBody = "data"
            };
            var config = new AmazonS3Config
            {
                UseArnRegion = true,
                RegionEndpoint = RegionEndpoint.USWest2
            };
            var iRequest = S3ArnTestUtils.RunMockRequest(putObjectRequest, PutObjectRequestMarshaller.Instance, config);
            signer.Sign(iRequest, config, new RequestMetrics(), new BasicAWSCredentials("ACCESS", "SECRET"));

            Assert.IsTrue(iRequest.Headers.ContainsKey(HeaderKeys.AuthorizationHeader));
            Assert.IsTrue((iRequest.Headers["Authorization"]).Contains("s3-outposts"));
        }

        [TestMethod]
        [TestCategory("S3")]
        [DataRow(SignatureVersion.SigV4)]
        [DataRow(SignatureVersion.SigV4a)]
        public void TestS3SignerSignatureVersionSigV4(SignatureVersion signatureVersion)
        {
            var signer = new S3Signer();
            var putObjectRequest = new PutObjectRequest();
            var iRequest = new DefaultRequest(putObjectRequest, "s3")
            {
                SignatureVersion = signatureVersion,
                Endpoint = new System.Uri("https://does_not_matter.com")
            };
            var config = new AmazonS3Config
            {
                RegionEndpoint = RegionEndpoint.USWest1
            };

            signer.Sign(iRequest, config, new RequestMetrics(), new BasicAWSCredentials("ACCESS", "SECRET"));
            Assert.IsTrue(iRequest.Headers.ContainsKey(HeaderKeys.AuthorizationHeader));

            if (signatureVersion == SignatureVersion.SigV4a)
            {
                Assert.IsTrue(iRequest.Headers[HeaderKeys.AuthorizationHeader].Contains("AWS4-ECDSA-P256-SHA256"));
                Assert.IsFalse(iRequest.Headers[HeaderKeys.AuthorizationHeader].Contains("AWS4-HMAC-SHA256"));
            }
            else if (signatureVersion == SignatureVersion.SigV4)
            {
                Assert.IsFalse(iRequest.Headers[HeaderKeys.AuthorizationHeader].Contains("AWS4-ECDSA-P256-SHA256"));
                Assert.IsTrue(iRequest.Headers[HeaderKeys.AuthorizationHeader].Contains("AWS4-HMAC-SHA256"));
            }

            //AWS ACCESS is a SigV2 component and it must not exist in the authorization header for SigV4 signatures.
            Assert.IsFalse(iRequest.Headers[HeaderKeys.AuthorizationHeader].Contains("AWS ACCESS"));
        }

        // Expires > 7 days in a SigV2 region + custom parameters would produce a URL with unsigned parameters, so throw.
        [TestMethod]
        [TestCategory("S3")]
        public void GetPreSignedURL_ThrowsWhenSigV2DowngradeWouldLeaveCustomParametersUnsigned()
        {
            var client = new AmazonS3Client(new BasicAWSCredentials("ACCESS", "SECRET"), RegionEndpoint.USEast1);
            var request = new GetPreSignedUrlRequest
            {
                BucketName = "bucket",
                Key = "key",
                Verb = HttpVerb.GET,
                Expires = AWSSDKUtils.CorrectedUtcNow.AddDays(30)
            };
            request.Parameters.Add("tenant_id", "alice");

            Assert.ThrowsExactly<System.InvalidOperationException>(() => client.GetPreSignedURL(request));
        }

        [TestMethod]
        [TestCategory("S3")]
        [DataRow(-3600)]
        [DataRow(0.2)] // Rounds to zero seconds.
        public void GetPreSignedURL_ThrowsWhenExpiryIsNotInTheFuture(double secondsFromNow)
        {
            var client = new AmazonS3Client(new BasicAWSCredentials("ACCESS", "SECRET"), RegionEndpoint.USEast1);
            var request = new GetPreSignedUrlRequest
            {
                BucketName = "bucket",
                Key = "key",
                Verb = HttpVerb.GET,
                Expires = AWSSDKUtils.CorrectedUtcNow.AddSeconds(secondsFromNow)
            };

            Assert.ThrowsExactly<System.ArgumentException>(() => client.GetPreSignedURL(request));
        }

        // Same long expiry without custom parameters still downgrades to SigV2 (legacy behavior preserved).
        [TestMethod]
        [TestCategory("S3")]
        public void GetPreSignedURL_AllowsSigV2DowngradeWithoutCustomParameters()
        {
            var client = new AmazonS3Client(new BasicAWSCredentials("ACCESS", "SECRET"), RegionEndpoint.USEast1);
            var url = client.GetPreSignedURL(new GetPreSignedUrlRequest
            {
                BucketName = "bucket",
                Key = "key",
                Verb = HttpVerb.GET,
                Expires = AWSSDKUtils.CorrectedUtcNow.AddDays(30)
            });

            Assert.IsTrue(url.Contains("AWSAccessKeyId="), "Expected a SigV2 presigned URL.");
        }

        // Expires <= 7 days signs with SigV4, which covers custom parameters, so no throw.
        [TestMethod]
        [TestCategory("S3")]
        public void GetPreSignedURL_AllowsCustomParametersUnderSigV4()
        {
            var client = new AmazonS3Client(new BasicAWSCredentials("ACCESS", "SECRET"), RegionEndpoint.USEast1);
            var request = new GetPreSignedUrlRequest
            {
                BucketName = "bucket",
                Key = "key",
                Verb = HttpVerb.GET,
                Expires = AWSSDKUtils.CorrectedUtcNow.AddHours(1)
            };
            request.Parameters.Add("tenant_id", "alice");

            var url = client.GetPreSignedURL(request);

            Assert.IsTrue(url.Contains("X-Amz-Algorithm=AWS4-HMAC-SHA256"), "Expected a SigV4 presigned URL.");
        }
    }
}