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
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.UserAgent;
using Amazon.Runtime.Telemetry;
using Amazon.Runtime.Telemetry.Metrics;
using Amazon.Runtime.Telemetry.Tracing;
using Amazon.Runtime.Telemetry.Metrics.NoOp;
using Amazon.Runtime.Telemetry.Tracing.NoOp;
using Amazon.S3;
using Amazon.S3.Internal;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using Amazon.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class UserAgentTests
    {
        [TestMethod]
        [DataRow("SHA1", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_SUPPORTED, "Z", "b", "X")]
        [DataRow("SHA1", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_REQUIRED, "Z", "c", "X")]
        [DataRow("SHA1", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_SUPPORTED, "a", "b", "")]
        [DataRow("SHA1", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_REQUIRED, "a", "c", "")]

        [DataRow("SHA256", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_SUPPORTED, "Z", "b", "Y")]
        [DataRow("SHA256", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_REQUIRED, "Z", "c", "Y")]
        [DataRow("SHA256", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_SUPPORTED, "a", "b", "")]
        [DataRow("SHA256", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_REQUIRED, "a", "c", "")]

        [DataRow("CRC32", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_SUPPORTED, "Z", "b", "U")]
        [DataRow("CRC32", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_REQUIRED, "Z", "c", "U")]
        [DataRow("CRC32", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_SUPPORTED, "a", "b", "")]
        [DataRow("CRC32", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_REQUIRED, "a", "c", "")]

        [DataRow("CRC32C", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_SUPPORTED, "Z", "b", "V")]
        [DataRow("CRC32C", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_REQUIRED, "Z", "c", "V")]
        [DataRow("CRC32C", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_SUPPORTED, "a", "b", "")]
        [DataRow("CRC32C", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_REQUIRED, "a", "c", "")]

        [DataRow("CRC64NVME", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_SUPPORTED, "Z", "b", "W")]
        [DataRow("CRC64NVME", RequestChecksumCalculation.WHEN_SUPPORTED, ResponseChecksumValidation.WHEN_REQUIRED, "Z", "c", "W")]
        [DataRow("CRC64NVME", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_SUPPORTED, "a", "b", "")]
        [DataRow("CRC64NVME", RequestChecksumCalculation.WHEN_REQUIRED, ResponseChecksumValidation.WHEN_REQUIRED, "a", "c", "")]
        public void Test_AddsFeatureIdsToUserAgent(
            string checksumAlgorithm,
            RequestChecksumCalculation requestChecksumCalculation,
            ResponseChecksumValidation responseChecksumValidation,
            string requestFeatureId,
            string responseFeatureId,
            string selectedChecksumFeatureId
        )
        {
            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
                ChecksumAlgorithm = checksumAlgorithm
            };
            var config = new AmazonS3Config
            {
                RequestChecksumCalculation = requestChecksumCalculation,
                ResponseChecksumValidation = responseChecksumValidation
            };
            var request = RunMockRequest(putObjectRequest, config, PutObjectRequestMarshaller.Instance, PutObjectResponseUnmarshaller.Instance);

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);

            Assert.IsTrue(metricsSection.Contains(requestFeatureId));
            Assert.IsTrue(metricsSection.Contains(responseFeatureId));
            Assert.IsTrue(metricsSection.Contains(selectedChecksumFeatureId));
        }

        [TestMethod]
        public void TestUserAgentRequestAddition()
        {
            var listObjectsV2Request = new ListObjectsV2Request
            {
                BucketName = "test"
            };

            var uaComponent = "testing-component";

            ((IAmazonWebServiceRequest)listObjectsV2Request).UserAgentDetails.AddUserAgentComponent(uaComponent);
            ((IAmazonWebServiceRequest)listObjectsV2Request).UserAgentDetails.AddFeature(UserAgentFeatureId.ACCOUNT_ID_MODE_DISABLED);
            var request = RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            Assert.IsTrue(userAgentHeader.Contains(uaComponent));

            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);
            Assert.IsTrue(metricsSection.Contains(UserAgentFeatureId.ACCOUNT_ID_MODE_DISABLED));

        }

        [TestMethod]
        public void TestUserAgentAdditionForPaginators()
        {
            var listObjectsV2Request = new ListObjectsV2Request
            {
                BucketName = "test"
            };
            PaginatorUtils.SetUserAgentAdditionOnRequest(listObjectsV2Request);
            var request = RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);

            Assert.IsTrue(metricsSection.Contains(UserAgentFeatureId.PAGINATOR.Value));
        }

        [TestMethod]
        public void RunningMultipleRequestsUsingTheSameRequestObject_ShouldntDuplicateTheUserAgentDetails()
        {
            var listObjectsV2Request = new ListObjectsV2Request
            {
                BucketName = "test"
            };

            RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);
            RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);
            var request = RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            Assert.AreEqual(Regex.Matches(userAgentHeader, "md/ClientSync").Count, 1);
            Assert.AreEqual(Regex.Matches(userAgentHeader, "cfg/init-coll#").Count, 1);
        }

        [TestMethod]
        [DataRow(RequestRetryMode.Standard, "E")]
        [DataRow(RequestRetryMode.Adaptive, "F")]
        public void Test_AddsRetryModeToUserAgent(RequestRetryMode retryMode, string expectedRetryModeString)
        {
            var config = new AmazonS3Config { RetryMode = retryMode };

            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };
            var request = RunMockRequest(putObjectRequest, config, new PutObjectRequestMarshaller(), new PutObjectResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);
            Assert.IsTrue(metricsSection.Contains(expectedRetryModeString));
        }

        [TestMethod]
        [DataRow(true, "cfg/init-coll#1")]
        [DataRow(false, "cfg/init-coll#0")]
        public void Test_AddsInitializeCollectionsToUserAgent(bool initializeCollections, string expectedString)
        {
            AWSConfigs.InitializeCollections = initializeCollections;

            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };

            var config = new AmazonS3Config();
            var request = RunMockRequest(putObjectRequest, config, new PutObjectRequestMarshaller(), new PutObjectResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            var userAgentParts = userAgentHeader.Split(' ');

            Assert.IsTrue(userAgentParts.Contains(expectedString));
        }

        [TestMethod]
        public void Test_AddsCustomUserAgentAddition()
        {
            var userAgentAddition = "custom-feature/1.0";
            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };

            ((IAmazonWebServiceRequest)putObjectRequest).UserAgentDetails.AddUserAgentComponent(userAgentAddition);

            var config = new AmazonS3Config();
            var request = RunMockRequest(putObjectRequest, config, new PutObjectRequestMarshaller(), new PutObjectResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            var userAgentParts = userAgentHeader.Split(' ');

            Assert.IsTrue(userAgentParts.Contains(userAgentAddition));
        }

        [TestMethod]
        public void Test_AddsCustomUserAgentAddition_SkipDuplicates()
        {
            var userAgentAddition = "custom-feature/1.0";
            var userAgentAddition2 = "custom-feature/2.0";

            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };

            var userAgentDetails = ((IAmazonWebServiceRequest)putObjectRequest).UserAgentDetails;

            userAgentDetails.AddUserAgentComponent(userAgentAddition);
            userAgentDetails.AddUserAgentComponent(userAgentAddition);

            userAgentDetails.AddUserAgentComponent(userAgentAddition2);
            userAgentDetails.AddUserAgentComponent(userAgentAddition2);
            userAgentDetails.AddUserAgentComponent(userAgentAddition2);

            var config = new AmazonS3Config();
            var request = RunMockRequest(putObjectRequest, config, new PutObjectRequestMarshaller(), new PutObjectResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            var userAgentParts = userAgentHeader.Split(' ');

            Assert.IsTrue(userAgentParts.Contains(userAgentAddition));
            Assert.AreEqual(1, userAgentParts.Count(e => e == userAgentAddition));

            Assert.IsTrue(userAgentParts.Contains(userAgentAddition2));
            Assert.AreEqual(1, userAgentParts.Count(e => e == userAgentAddition2));
        }

        [TestMethod]
        public void ObservabilityFeatureIds_NoInUserAgentByDefault()
        {
            var config = new AmazonS3Config();
            var request = RunMockRequest(new ListBucketsRequest(), config, new ListBucketsRequestMarshaller(), new ListBucketsResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);
            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);

            Assert.IsFalse(metricsSection.Contains(UserAgentFeatureId.OBSERVABILITY_TRACING.Value));
            Assert.IsFalse(metricsSection.Contains(UserAgentFeatureId.OBSERVABILITY_METRICS.Value));
        }

        [TestMethod]
        public void WhenUsingCustomMeterProvider_MetricsFeatureIdAddedToUserAgent()
        {
            var config = new AmazonS3Config();

            config.TelemetryProvider.RegisterMeterProvider(new TempMeterProvider());

            var request = RunMockRequest(new ListBucketsRequest(), config, new ListBucketsRequestMarshaller(), new ListBucketsResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);
            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);

            Assert.IsTrue(metricsSection.Contains(UserAgentFeatureId.OBSERVABILITY_METRICS.Value));
        }

        [TestMethod]
        public void WhenUsingCustomTracerProvider_TracingFeatureIdAddedToUserAgent()
        {
            var config = new AmazonS3Config();
            config.TelemetryProvider.RegisterTracerProvider(new TempTracerProvider());

            var request = RunMockRequest(new ListBucketsRequest(), config, new ListBucketsRequestMarshaller(), new ListBucketsResponseUnmarshaller());

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);
            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);

            Assert.IsTrue(metricsSection.Contains(UserAgentFeatureId.OBSERVABILITY_TRACING.Value));
        }

        [TestMethod]
        [DataRow(false, HeaderKeys.UserAgentHeader)]     // Use standard header
        [DataRow(true, HeaderKeys.XAmzUserAgentHeader)]  // Use alternate header
        public void Test_CorrectUserAgentHeaderKeyIsUsed(bool useAlternateHeader, string expectedHeaderKey)
        {
            var config = new AmazonS3Config { UseAlternateUserAgentHeader = useAlternateHeader };

            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };
            var request = RunMockRequest(putObjectRequest, config, new PutObjectRequestMarshaller(), new PutObjectResponseUnmarshaller());

            // Verify the correct header key is used
            Assert.IsTrue(request.Headers.ContainsKey(expectedHeaderKey));
            Assert.IsFalse(request.Headers.ContainsKey(useAlternateHeader ? HeaderKeys.UserAgentHeader : HeaderKeys.XAmzUserAgentHeader));
        }

        [TestMethod]
        public void AddFeature_ShouldStoreFeatureId()
        {
            var userAgentDetails = new UserAgentDetails();
            userAgentDetails.AddFeature(UserAgentFeatureId.S3_TRANSFER);
            userAgentDetails.AddFeature(UserAgentFeatureId.S3_EXPRESS_BUCKET);

            var trackedFeatures = userAgentDetails.TrackedFeatureIds;
            Assert.IsTrue(trackedFeatures.Contains(UserAgentFeatureId.S3_EXPRESS_BUCKET.Value));
            Assert.IsTrue(trackedFeatures.Contains(UserAgentFeatureId.S3_TRANSFER.Value));
        }

        [TestMethod]
        public void GenerateUserAgentWithMetrics_ShouldContainStoredFeatureIds()
        {
            var userAgentDetails = new UserAgentDetails();
            userAgentDetails.AddFeature(UserAgentFeatureId.RETRY_MODE_ADAPTIVE);
            userAgentDetails.AddFeature(UserAgentFeatureId.PAGINATOR);

            string result = userAgentDetails.GenerateUserAgentWithMetrics();

            Assert.IsTrue(result.Contains(UserAgentFeatureId.RETRY_MODE_ADAPTIVE.Value));
            Assert.IsTrue(result.Contains(UserAgentFeatureId.PAGINATOR.Value));
        }

        [TestMethod]
        public void GenerateUserAgentWithMetrics_ShouldTruncateTo1KB()
        {
            var userAgentDetails = new UserAgentDetails();

            // Generate feature IDs that exceed 1024 bytes
            for (int i = 0; i < 500; i++)
            {
                userAgentDetails.AddFeature(new UserAgentFeatureId(i + "ID"));
            }
            string result = userAgentDetails.GenerateUserAgentWithMetrics();

            // The limit applies to the comma-separated list, not the "m/" prefix
            var featureList = result.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);
            Assert.IsTrue(Encoding.UTF8.GetByteCount(featureList) <= 1024);
            Assert.IsTrue(result.EndsWith("ID")); // Ensure truncation preserves valid feature IDs and does not cut in the middle of an ID
        }

        [TestMethod]
        [DataRow(new[] { 1020, 3 }, 2)]    // List is exactly 1024 bytes
        [DataRow(new[] { 1020, 3, 2 }, 2)] // An ID ending exactly at the limit is kept
        [DataRow(new[] { 1020, 4 }, 1)]    // One byte over drops only the last ID
        [DataRow(new[] { 1025 }, 0)]       // Nothing fits, so there is no metrics section
        public void GenerateUserAgentWithMetrics_LimitsFeatureListTo1024Bytes(int[] idLengths, int expectedIds)
        {
            var ids = idLengths.Select((length, i) => new string((char)('a' + i), length)).ToArray();
            var expected = expectedIds == 0 ? "ua/2.1" : "ua/2.1 m/" + string.Join(",", ids.Take(expectedIds));

            Assert.AreEqual(expected, CreateDetails(new[] { "ua/2.1" }, ids).GenerateUserAgentWithMetrics());
        }

        [TestMethod]
        public void MergeFrom_DeduplicatesEachComponent()
        {
            var details = CreateDetails(new[] { "a/1", "b/1" }, new[] { "E" });
            details.MergeFrom(CreateDetails(new[] { "b/1", "c/1" }, new[] { "E", "b" }));

            Assert.AreEqual("a/1 b/1 c/1 m/E,b", details.GenerateUserAgentWithMetrics());
        }

        [TestMethod]
        public void GenerateUserAgentWithMetrics_ShouldReturnEmptyWhenNoFeatures()
        {
            var userAgentDetails = new UserAgentDetails();
            string result = userAgentDetails.GenerateUserAgentWithMetrics();
            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void Matches_OnlySameComponentsAndFeaturesInOrder()
        {
            var cached = CreateDetails(new[] { "ua/2.1", "md/ClientAsync" }, new[] { "E", "b" }).CreateGeneratedUserAgent();

            Assert.IsTrue(CreateDetails(new[] { "ua/2.1", string.Concat("md/", "ClientAsync") }, new[] { "E", "b" }).Matches(cached));
            Assert.IsFalse(CreateDetails(new[] { "ua/2.1", "md/ClientSync" }, new[] { "E", "b" }).Matches(cached));
            Assert.IsFalse(CreateDetails(new[] { "ua/2.1", "md/ClientAsync" }, new[] { "E", "c" }).Matches(cached));
            Assert.IsFalse(CreateDetails(new[] { "ua/2.1", "md/ClientAsync" }, new[] { "b", "E" }).Matches(cached));
            Assert.IsFalse(CreateDetails(new[] { "ua/2.1", "md/ClientAsync" }, new[] { "E", "b", "Z" }).Matches(cached));
        }

        [TestMethod]
        public void ClientConfig_ReusesUserAgentComponentsUntilSettingsChange()
        {
            var config = new AmazonS3Config { ClientAppId = "one" };
            var sync = config.GetUserAgentComponents(false);
            var async = config.GetUserAgentComponents(true);

            Assert.AreSame(sync, config.GetUserAgentComponents(false));
            Assert.AreSame(async, config.GetUserAgentComponents(true));
            StringAssert.Contains(sync, " app/one md/ClientSync ");
            StringAssert.Contains(async, " app/one md/ClientAsync ");

            config.ClientAppId = "two(2)";
            StringAssert.Contains(config.GetUserAgentComponents(false), " app/two-2- md/ClientSync ");
        }

        [TestMethod]
        public void HttpHandler_ReusesUserAgentPerShape()
        {
            var handler = new HttpHandler<Stream>(new HttpHandlerTests.MockHttpRequestFactory(), new object());
            var shapes = Enumerable.Range(0, 9).Select(i => new[] { "ua/2.1", "md/shape" + i }).ToArray();

            // Up to four shapes are reused; more than that are regenerated but still correct.
            var first = shapes.Take(3).Select(c => handler.GetUserAgent(CreateDetails(c, new[] { "E" }))).ToArray();
            for (int i = 0; i < 3; i++)
                Assert.AreSame(first[i], handler.GetUserAgent(CreateDetails(shapes[i], new[] { "E" })));
            foreach (var components in shapes.Concat(shapes))
                Assert.AreEqual($"{string.Join(" ", components)} m/E", handler.GetUserAgent(CreateDetails(components, new[] { "E" })));
        }

        private static UserAgentDetails CreateDetails(IEnumerable<string> components, IEnumerable<string> featureIds)
        {
            var details = new UserAgentDetails();
            foreach (var c in components)
                details.AddUserAgentComponent(c);
            foreach (var f in featureIds)
                details.AddFeature(new UserAgentFeatureId(f));
            return details;
        }

        [TestMethod]
        public void Test_ReusingRequestObjectDoesNotDuplicateUserAgentComponents()
        {
            var listObjectsV2Request = new ListObjectsV2Request
            {
                BucketName = "test"
            };

            var customComponent = "reuse-test/1.0";
            ((IAmazonWebServiceRequest)listObjectsV2Request).UserAgentDetails.AddUserAgentComponent(customComponent);
            ((IAmazonWebServiceRequest)listObjectsV2Request).UserAgentDetails.AddFeature(UserAgentFeatureId.S3_TRANSFER);

            // Run the same request multiple times
            RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);
            RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);
            var request = RunMockRequest(listObjectsV2Request, new AmazonS3Config(), ListObjectsV2RequestMarshaller.Instance, ListObjectsV2ResponseUnmarshaller.Instance);

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            // Verify custom component appears only once
            Assert.AreEqual(1, Regex.Matches(userAgentHeader, Regex.Escape(customComponent)).Count);

            // Verify feature ID appears only once in metrics section
            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);
            Assert.AreEqual(1, Regex.Matches(metricsSection, UserAgentFeatureId.S3_TRANSFER.Value).Count);
        }

        [TestMethod]
        public void Test_UserAgentHeaderExcludedFromSigning()
        {
            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };

            ((IAmazonWebServiceRequest)putObjectRequest).UserAgentDetails.AddUserAgentComponent("signing-test/1.0");

            var config = new AmazonS3Config();
            var request = RunMockRequest(putObjectRequest, config, PutObjectRequestMarshaller.Instance, PutObjectResponseUnmarshaller.Instance);

            // Verify user agent header is present in request
            Assert.IsTrue(request.Headers.ContainsKey(HeaderKeys.UserAgentHeader));
            Assert.IsTrue(request.Headers.ContainsKey(HeaderKeys.AuthorizationHeader));

            // Verify user agent header was excluded from signing
            var authHeader = request.Headers[HeaderKeys.AuthorizationHeader];

            var signedHeadersList = Regex.Match(authHeader, @"SignedHeaders=([^,\s]+)").Groups[1].Value.Split(';');
            Assert.IsFalse(signedHeadersList.Contains(HeaderKeys.UserAgentHeader.ToLowerInvariant()));
        }



        [TestMethod]
        public void Test_UserAgentPersistsAcrossRetries()
        {
            var putObjectRequest = new PutObjectRequest
            {
                BucketName = "test-bucket",
                Key = "test-key",
                ContentBody = "test-content",
            };

            var customComponent = "retry-test/1.0";
            ((IAmazonWebServiceRequest)putObjectRequest).UserAgentDetails.AddUserAgentComponent(customComponent);
            ((IAmazonWebServiceRequest)putObjectRequest).UserAgentDetails.AddFeature(UserAgentFeatureId.S3_TRANSFER);

            var config = new AmazonS3Config { RetryMode = RequestRetryMode.Standard };
            var requestInspector = new RequestInspectorHandler();
            var factory = new HttpHandlerTests.MockHttpRequestFactory();
            var httpHandler = new RetryingHttpHandler(factory, new object());
            var request = RunMockRequest(putObjectRequest, config, PutObjectRequestMarshaller.Instance, PutObjectResponseUnmarshaller.Instance, httpHandler);

            request.Headers.TryGetValue(HeaderKeys.UserAgentHeader, out string userAgentHeader);
            Assert.IsNotNull(userAgentHeader);

            // Verify custom component appears only once (not duplicated during retries)
            Assert.AreEqual(1, Regex.Matches(userAgentHeader, Regex.Escape(customComponent)).Count);

            // Verify feature IDs appear only once in metrics section
            var metricsSection = userAgentHeader.Split(' ').First(part => part.StartsWith("m/")).Remove(0, 2);
            Assert.AreEqual(1, Regex.Matches(metricsSection, UserAgentFeatureId.S3_TRANSFER.Value).Count);

            // Verify retry mode is added
            Assert.AreEqual(1, Regex.Matches(metricsSection, UserAgentFeatureId.RETRY_MODE_STANDARD.Value).Count);
        }

        private IRequest RunMockRequest(AmazonWebServiceRequest request, AmazonS3Config config,
            IMarshaller<IRequest, AmazonWebServiceRequest> marshaller,
            ResponseUnmarshaller unmarshaller, HttpHandler<Stream> httpHandler = null)
        {
            var requestInspector = new RequestInspectorHandler();

            if (httpHandler == null)
            {
                var factory = new HttpHandlerTests.MockHttpRequestFactory();
                httpHandler = new HttpHandler<Stream>(factory, new object());
            }

            StandardRetryPolicy retryPolicy = null;
            if (config.RetryMode == RequestRetryMode.Adaptive)
                retryPolicy = new AmazonS3AdaptiveRetryPolicy(config);
            else
                retryPolicy = new AmazonS3StandardRetryPolicy(config);

            // No backoff between retries; these tests only inspect the request.
            retryPolicy.MaxBackoffInMilliseconds = 0;

            var retryHandler = new RetryHandler(retryPolicy);

            var pipeline = new RuntimePipeline(new List<IPipelineHandler>
            {
                httpHandler,
                requestInspector,
                new Unmarshaller(true),
                new Signer(),
                retryHandler,
                new ChecksumHandler(),
                new AmazonS3PostMarshallHandler(),
                new AmazonS3EndpointResolver(),
                new AmazonS3AuthSchemeHandler(),
                new Marshaller(),
                new AmazonS3PreMarshallHandler()
            });

            var executionContext = new ExecutionContext(
                new RequestContext(true, new NullSigner())
                {
                    ClientConfig = config,
                    Marshaller = marshaller,
                    OriginalRequest = request,
                    Request = marshaller.Marshall(request),
                    Unmarshaller = unmarshaller,
                    ExplicitAWSCredentials = new BasicAWSCredentials("awsAccessKeyId", "awsSecretAccessKey"),
                },
                new ResponseContext()
            );

            var response = pipeline.InvokeSync(executionContext).Response;

            var lastRequest = requestInspector.LastRequest;
            var userAgentHeaderKey = config.UseAlternateUserAgentHeader ? HeaderKeys.XAmzUserAgentHeader : HeaderKeys.UserAgentHeader;

            lastRequest.Headers.TryGetValue(userAgentHeaderKey, out string requestUserAgentHeader);
            Assert.IsNotNull(requestUserAgentHeader);

            response.ResponseMetadata.Metadata.TryGetValue(userAgentHeaderKey, out string responseMetadataUserAgentHeader);
            Assert.IsNotNull(responseMetadataUserAgentHeader);

            Assert.AreEqual(requestUserAgentHeader, responseMetadataUserAgentHeader);

            return lastRequest;
        }

        public class RequestInspectorHandler : PipelineHandler
        {
            public IRequest LastRequest { get; private set; }

            public override void InvokeSync(IExecutionContext executionContext)
            {
                executionContext.RequestContext.Request.Endpoint = new Uri(@"http://PutObject");
                base.InvokeSync(executionContext);
                LastRequest = executionContext.RequestContext.Request;
            }
        }

        public class TempMeterProvider : MeterProvider
        {
            public override Meter GetMeter(string scope, Attributes attributes = null)
            {
                return new NoOpMeter();
            }
        }

        public class TempTracerProvider : TracerProvider
        {
            public override Tracer GetTracer(string scope)
            {
                return new NoOpTracer();
            }
        }

        public class RetryingHttpHandler : HttpHandler<Stream>
        {
            private int _callCount = 0;

            public RetryingHttpHandler(IHttpRequestFactory<Stream> requestFactory, object callbackSender) : base(requestFactory, callbackSender)
            {
            }

            public override void InvokeSync(IExecutionContext executionContext)
            {
                base.InvokeSync(executionContext);
                _callCount++;
                if (_callCount <= 2)
                {
                    // First call fails to trigger retry
                    throw new AmazonServiceException("Simulated failure", ErrorType.Receiver, "InternalError", "request-id", System.Net.HttpStatusCode.InternalServerError);
                }

                // Third call succeeds
            }

            public override async Task<T> InvokeAsync<T>(IExecutionContext executionContext)
            {
                var results = await base.InvokeAsync<T>(executionContext);
                _callCount++;
                if (_callCount <= 2)
                {
                    // First call fails to trigger retry
                    throw new AmazonServiceException("Simulated failure", ErrorType.Receiver, "InternalError", "request-id", System.Net.HttpStatusCode.InternalServerError);
                }

                // Third call succeeds
                return results;
            }
        }

        [TestMethod]
        public void UserAgentDetails_PreservesOrderDeduplicatesAndHandlesOverflowBeyondFourItems()
        {
            var details = new UserAgentDetails();
            for (int i = 1; i <= 6; i++)
            {
                details.AddUserAgentComponent($"comp/{i}");
                details.AddUserAgentComponent($" comp/{i} "); // duplicate with whitespace
                details.AddFeature(new UserAgentFeatureId($"F{i}"));
                details.AddFeature(new UserAgentFeatureId($"F{i}")); // duplicate
            }

            Assert.AreEqual("comp/1 comp/2 comp/3 comp/4 comp/5 comp/6", details.GetCustomUserAgentComponents());
            CollectionAssert.AreEqual(new[] { "F1", "F2", "F3", "F4", "F5", "F6" }, details.TrackedFeatureIds.ToArray());
            Assert.AreEqual("comp/1 comp/2 comp/3 comp/4 comp/5 comp/6 m/F1,F2,F3,F4,F5,F6", details.GenerateUserAgentWithMetrics());

            var generated = details.CreateGeneratedUserAgent();
            Assert.IsTrue(details.Matches(generated));

            details.AddFeature(new UserAgentFeatureId("F7"));
            Assert.IsFalse(details.Matches(generated));
        }

        [TestMethod]
        public void ReplaceInvalidUserAgentCharacters_FastPathMatchesRegexForValidAndInvalidInputs()
        {
            var valid = "aws-sdk-dotnet-core/4.0 ua/2.1 os/linux#6.8 lang/dotnet#10.0 md/ClientAsync cfg/init-coll#0";
            Assert.AreSame(valid, Amazon.Util.Internal.InternalSDKUtils.ReplaceInvalidUserAgentCharacters(valid));
            Assert.AreEqual("foo-bar-baz", Amazon.Util.Internal.InternalSDKUtils.ReplaceInvalidUserAgentCharacters("foo(bar)baz"));
            Assert.AreEqual("a-b", Amazon.Util.Internal.InternalSDKUtils.ReplaceInvalidUserAgentCharacters("a@b"));
        }
    }
}
