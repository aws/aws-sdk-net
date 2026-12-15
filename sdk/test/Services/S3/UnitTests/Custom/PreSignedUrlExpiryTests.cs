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
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class PreSignedUrlExpiryTests
    {
        // Fixed "now" so the boundary between rounding to 0 and to 1 second does not depend on the real clock.
        private static readonly DateTime Now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static AmazonS3Client CreateClient()
        {
            return new AmazonS3Client(new BasicAWSCredentials("ACCESS", "SECRET"), RegionEndpoint.USEast1);
        }

        private static GetPreSignedUrlRequest CreateRequest(DateTime expires)
        {
            return new GetPreSignedUrlRequest
            {
                BucketName = "bucket",
                Key = "key",
                Verb = HttpVerb.GET,
                Expires = expires
            };
        }

        private static string GetQueryParameter(string url, string name)
        {
            return url.Split('?')[1]
                .Split('&')
                .Single(p => p.StartsWith(name + "=", StringComparison.Ordinal))
                .Substring(name.Length + 1);
        }

        [TestMethod]
        [TestCategory("S3")]
        [DataRow(-3600000, DisplayName = "One hour in the past")]
        [DataRow(-1000, DisplayName = "One second in the past")]
        [DataRow(0, DisplayName = "Exactly now")]
        [DataRow(500, DisplayName = "Half a second in the future, which rounds to zero")]
        public void GetPreSignedURL_ThrowsWhenExpiresIsNotAtLeastOneSecondInTheFuture(int millisecondsFromNow)
        {
            using (new AWSConfigsDateFaker(() => Now))
            {
                var client = CreateClient();
                var request = CreateRequest(Now.AddMilliseconds(millisecondsFromNow));

                Assert.ThrowsExactly<ArgumentException>(() => client.GetPreSignedURL(request));
            }
        }

        [TestMethod]
        [TestCategory("S3")]
        public void GetPreSignedURL_AllowsOneSecondExpiry()
        {
            using (new AWSConfigsDateFaker(() => Now))
            {
                var url = CreateClient().GetPreSignedURL(CreateRequest(Now.AddSeconds(1)));

                Assert.AreEqual("1", GetQueryParameter(url, "X-Amz-Expires"));
            }
        }

        // The expiry is in the future on the caller's clock, but rounds to zero against the
        // endpoint's clock-skew-corrected time, so it must be rejected.
        [TestMethod]
        [TestCategory("S3")]
        public void GetPreSignedURL_ThrowsWhenClockSkewCorrectionRoundsFutureExpiryToZero()
        {
            var skew = TimeSpan.FromHours(1);

            using (new AWSConfigsDateFaker(() => Now))
            {
                var originalCorrection = AWSConfigs.ManualClockCorrection;
                AWSConfigs.ManualClockCorrection = skew;
                try
                {
                    var client = CreateClient();
                    var request = CreateRequest(Now.AddMilliseconds(500) + skew);

                    Assert.ThrowsExactly<ArgumentException>(() => client.GetPreSignedURL(request));
                }
                finally
                {
                    AWSConfigs.ManualClockCorrection = originalCorrection;
                }
            }
        }

        [TestMethod]
        [TestCategory("S3")]
        public async Task GetPreSignedURLAsync_ThrowsWhenExpiresIsInThePast()
        {
            using (new AWSConfigsDateFaker(() => Now))
            {
                var client = CreateClient();
                var request = CreateRequest(Now.AddSeconds(-1));

                await Assert.ThrowsExactlyAsync<ArgumentException>(() => client.GetPreSignedURLAsync(request));
            }
        }
    }
}
