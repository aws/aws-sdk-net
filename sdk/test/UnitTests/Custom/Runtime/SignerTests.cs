using Amazon;
using Amazon.S3;
using Amazon.SecurityToken;
using Amazon.SecurityToken.Internal;
using Amazon.SecurityToken.Model;
using Amazon.SecurityToken.Model.Internal.MarshallTransformations;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Util;
using Amazon.Util;
using AWSSDK_DotNet.IntegrationTests.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AWSSDK.UnitTests
{
    [TestClass()]
    public class SignerTests : RuntimePipelineTestBase
    {
        [TestMethod][TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestSignerWithAnonymousCredentials()
        {            
            var pipeline = new RuntimePipeline(new MockHandler());
            pipeline.AddHandler(new Signer());

            var signer = new MockSigner();
            var context = CreateTestContext(signer);
            context.RequestContext.Identity = new AnonymousAWSCredentials();
            pipeline.InvokeSync(context);

            Assert.IsTrue(context.RequestContext.IsSigned);
            Assert.AreEqual(1, signer.SignCount);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestSignerWithRegionAndCustomServiceURLSetViaEnvVariables()
        {
            var savedEndpoint = Environment.GetEnvironmentVariable("AWS_ENDPOINT_URL");
            var savedRegion = Environment.GetEnvironmentVariable("AWS_REGION");
            try
            {
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "https://non-aws-endpoint.com");
                Environment.SetEnvironmentVariable("AWS_REGION", "us-east-2");
                FallbackRegionFactory.Reset();

                var config = new AmazonSecurityTokenServiceConfig();

                var getCallerIdentityRequest = new GetCallerIdentityRequest();
                var marshaller = new GetCallerIdentityRequestMarshaller();
                var marshalledRequest = marshaller.Marshall(getCallerIdentityRequest);

                var signer = new AWS4Signer();
                var requestContext = new RequestContext(true, signer)
                {
                    ClientConfig = config,
                    OriginalRequest = getCallerIdentityRequest,
                    Request = marshalledRequest,
                    Identity = new BasicAWSCredentials("accessKey", "secretKey")
                };

                var executionContext = new ExecutionContext(requestContext, new ResponseContext());

                var pipeline = new RuntimePipeline(new MockHandler());
                pipeline.AddHandler(new Signer());
                pipeline.AddHandler(new AmazonSecurityTokenServiceEndpointResolver());

                pipeline.InvokeSync(executionContext);

                var authHeader = executionContext.RequestContext.Request.Headers[HeaderKeys.AuthorizationHeader];
                // When both region and serviceURL are set via env variables, the region env variable should be respected.
                Assert.IsTrue(authHeader.Contains("us-east-2/sts/aws4_request"),
                    $"Expected Authorization header to contain 'us-east-2/sts/aws4_request' but got: {authHeader}");
            }
            finally
            {
                Environment.SetEnvironmentVariable("AWS_REGION", savedRegion);
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", savedEndpoint);
                FallbackRegionFactory.Reset();
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestSignerWithRegionAndAWSServiceURLSetViaEnvVariables()
        {
            var savedRegion = Environment.GetEnvironmentVariable("AWS_REGION");
            var savedEndpoint = Environment.GetEnvironmentVariable("AWS_ENDPOINT_URL");
            try
            {
                Environment.SetEnvironmentVariable("AWS_REGION", "us-east-2");
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "http://s3.amazonaws.com");
                FallbackRegionFactory.Reset();

                var config = new AmazonSecurityTokenServiceConfig();

                var getCallerIdentityRequest = new GetCallerIdentityRequest();
                var marshaller = new GetCallerIdentityRequestMarshaller();
                var marshalledRequest = marshaller.Marshall(getCallerIdentityRequest);

                var signer = new AWS4Signer();
                var requestContext = new RequestContext(true, signer)
                {
                    ClientConfig = config,
                    OriginalRequest = getCallerIdentityRequest,
                    Request = marshalledRequest,
                    Identity = new BasicAWSCredentials("accessKey", "secretKey")
                };

                var executionContext = new ExecutionContext(requestContext, new ResponseContext());

                var pipeline = new RuntimePipeline(new MockHandler());
                pipeline.AddHandler(new Signer());
                pipeline.AddHandler(new AmazonSecurityTokenServiceEndpointResolver());

                pipeline.InvokeSync(executionContext);

                var authHeader = executionContext.RequestContext.Request.Headers[HeaderKeys.AuthorizationHeader];
                // for aws endpoints, the global region is used as a default, even if one is provided via AWS_REGION 
                // to preserve backwards compatibility.
                Assert.IsTrue(authHeader.Contains("us-east-1/sts/aws4_request"),
                    $"Expected Authorization header to contain 'us-east-1/sts/aws4_request' but got: {authHeader}");
            }
            finally
            {
                Environment.SetEnvironmentVariable("AWS_REGION", savedRegion);
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", savedEndpoint);
                FallbackRegionFactory.Reset();
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestAuthenticationRegionOverridesRegionSetViaEnvVariable()
        {
            var savedRegion = Environment.GetEnvironmentVariable("AWS_REGION");
            var savedEndpoint = Environment.GetEnvironmentVariable("AWS_ENDPOINT_URL");
            try
            {
                Environment.SetEnvironmentVariable("AWS_REGION", "us-east-1");
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "http://testEndpoint.com/443");
                FallbackRegionFactory.Reset();

                var config = new AmazonSecurityTokenServiceConfig();
                config.AuthenticationRegion = "us-east-2";

                var getCallerIdentityRequest = new GetCallerIdentityRequest();
                var marshaller = new GetCallerIdentityRequestMarshaller();
                var marshalledRequest = marshaller.Marshall(getCallerIdentityRequest);

                var signer = new AWS4Signer();
                var requestContext = new RequestContext(true, signer)
                {
                    ClientConfig = config,
                    OriginalRequest = getCallerIdentityRequest,
                    Request = marshalledRequest,
                    Identity = new BasicAWSCredentials("accessKey", "secretKey")
                };

                var executionContext = new ExecutionContext(requestContext, new ResponseContext());

                var pipeline = new RuntimePipeline(new MockHandler());
                pipeline.AddHandler(new Signer());
                pipeline.AddHandler(new AmazonSecurityTokenServiceEndpointResolver());

                pipeline.InvokeSync(executionContext);

                var authHeader = executionContext.RequestContext.Request.Headers[HeaderKeys.AuthorizationHeader];
                Assert.IsTrue(authHeader.Contains($"us-east-2/sts/aws4_request"),
                    $"Expected Authorization header to contain 'us-east-2/sts/aws4_request' but got: {authHeader}");
            }
            finally
            {
                Environment.SetEnvironmentVariable("AWS_REGION", savedRegion);
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", savedEndpoint);
                FallbackRegionFactory.Reset();
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestSignerWithNoServiceURLAndNoRegionEnvVariableRespectsClientConfig()
        {
            var savedRegion = Environment.GetEnvironmentVariable("AWS_REGION");
            var savedEndpoint = Environment.GetEnvironmentVariable("AWS_ENDPOINT_URL");
            try
            {
                Environment.SetEnvironmentVariable("AWS_REGION", null);
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", null);
                FallbackRegionFactory.Reset();

                var config = new AmazonSecurityTokenServiceConfig();
                config.RegionEndpoint = RegionEndpoint.USWest2;

                var getCallerIdentityRequest = new GetCallerIdentityRequest();
                var marshaller = new GetCallerIdentityRequestMarshaller();
                var marshalledRequest = marshaller.Marshall(getCallerIdentityRequest);

                var signer = new AWS4Signer();
                var requestContext = new RequestContext(true, signer)
                {
                    ClientConfig = config,
                    OriginalRequest = getCallerIdentityRequest,
                    Request = marshalledRequest,
                    Identity = new BasicAWSCredentials("accessKey", "secretKey")
                };

                var executionContext = new ExecutionContext(requestContext, new ResponseContext());

                var pipeline = new RuntimePipeline(new MockHandler());
                pipeline.AddHandler(new Signer());
                pipeline.AddHandler(new AmazonSecurityTokenServiceEndpointResolver());

                pipeline.InvokeSync(executionContext);
              
                var authHeader = executionContext.RequestContext.Request.Headers[HeaderKeys.AuthorizationHeader];
                // When no region is explicitly set via env var, the SDK falls back to profile/default region
                Assert.IsTrue(authHeader.Contains($"us-west-2"),
                    $"Expected Authorization header to contain 'us-west-2/sts/aws4_request' but got: {authHeader}");
            }
            finally
            {
                Environment.SetEnvironmentVariable("AWS_REGION", savedRegion);
                Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", savedEndpoint);
                FallbackRegionFactory.Reset();
            }
        }

        [TestMethod][TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestSignerWithBasicCredentials()
        {
            var pipeline = new RuntimePipeline(new MockHandler());
            pipeline.AddHandler(new Signer());

            var signer = new MockSigner();
            var context = CreateTestContext(signer);
            context.RequestContext.Identity = new BasicAWSCredentials("accessKey", "secretKey");
            pipeline.InvokeSync(context);

            Assert.IsTrue(context.RequestContext.IsSigned);
            Assert.AreEqual(1, signer.SignCount);
        }

        [TestMethod][TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestSignerWithMutableHeader()
        {
            var pipeline = new RuntimePipeline(new MockHandler());           
            pipeline.AddHandler(new Signer());

            var signer = new AWS4Signer();
            var context = CreateTestContext(signer);
            context.RequestContext.Identity = new BasicAWSCredentials("accessKey", "secretKey");

            // inject a mutable header that the signer should strip out
            context.RequestContext.Request.Headers[HeaderKeys.XAmznTraceIdHeader] = "stuff";
            pipeline.InvokeSync(context);

            // verify that the header is not in the signature
            var t = context.RequestContext.Request.Headers[HeaderKeys.AuthorizationHeader];
            Assert.IsFalse(t.Contains(HeaderKeys.XAmznTraceIdHeader));

            Assert.IsTrue(context.RequestContext.Request.Headers.ContainsKey(HeaderKeys.XAmznTraceIdHeader));
        }

        private static IEnumerable<object[]> TestSignerScopeCases =>
            new List<object[]>
            {
                // Real region, partition defaults
                new object[]
                {
                    new AmazonS3Config { RegionEndpoint = RegionEndpoint.GetBySystemName("us-east-1") },
                    "us-east-1",
                    "s3"
                },
                // FIPS pseudoregion normalized to real region
                new object[]
                {
                    new AmazonS3Config { RegionEndpoint = RegionEndpoint.GetBySystemName("fips-us-east-1") },
                    "us-east-1", 
                    "s3" 
                },
                // Non-FIPS pseudoregion
                new object[]
                {
                    new AmazonS3Config { RegionEndpoint = RegionEndpoint.GetBySystemName("aws-global") },
                    "aws-global",
                    "s3"
                },
            };

        /// <summary>
        /// Tests that the signer selects the correct signing region and service
        /// </summary>
        /// <param name="config">Service client config with intended request region</param>
        /// <param name="expectedAuthRegion">Expected region name to be used for signing</param>
        /// <param name="expectedAuthService">Expected service name to be used for signing</param>
        [TestMethod]
        [DynamicData(nameof(TestSignerScopeCases))]
        public void TestSignerScope(IClientConfig config, string expectedAuthRegion, string expectedAuthService)
        {
            var signer = new AWS4Signer();
            var mock = new Moq.Mock<IRequest>().SetupAllProperties();
            var requestMock = new Moq.Mock<AmazonWebServiceRequest>().SetupAllProperties();
            var request = mock.Object;

            mock.SetupGet(x => x.Headers).Returns(new Dictionary<string, string>());
            mock.SetupGet(x => x.OriginalRequest).Returns(requestMock.Object);
            request.Endpoint = EndpointResolver.DetermineEndpoint(config, request);

            var result = signer.SignRequest(request, config, null, "accessKey", "secretKey");

            var scopePieces = result.Scope.Split('/'); // expected to be date/region/service/aws4_request
            Assert.AreEqual(expectedAuthRegion, scopePieces[1]);
            Assert.AreEqual(expectedAuthService, scopePieces[2]);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestDetermineRegionFromURL()
        {
            Assert.AreEqual("eu-west-1", AWSSDKUtils.DetermineRegion("https://autoscaling.eu-west-1.amazonaws.com/"));
            Assert.AreEqual("eu-west-1", AWSSDKUtils.DetermineRegion("https://cognito-identity.eu-west-1.amazonaws.com/"));
            Assert.AreEqual("us-east-1", AWSSDKUtils.DetermineRegion("https://route53.amazonaws.com/"));
            Assert.AreEqual("us-east-1", AWSSDKUtils.DetermineRegion("https://s3.amazonaws.com/"));
            Assert.AreEqual("us-east-1", AWSSDKUtils.DetermineRegion("https://s3-external-1.amazonaws.com/"));
            Assert.AreEqual("eu-central-1", AWSSDKUtils.DetermineRegion("https://s3-eu-central-1.amazonaws.com/"));
            Assert.AreEqual("eu-central-1", AWSSDKUtils.DetermineRegion("https://s3.eu-central-1.amazonaws.com/"));
            Assert.AreEqual("us-west-2", AWSSDKUtils.DetermineRegion("https://streams.dynamodb.us-west-2.amazonaws.com/"));
            Assert.AreEqual("us-west-2", AWSSDKUtils.DetermineRegion("https://s3-control.us-west-2.amazonaws.com/"));
            Assert.AreEqual(null, AWSSDKUtils.DetermineRegion("https://bucket-name.s3-accelerate.amazonaws.com/"));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathSingleEncoded()
        {
            Assert.AreEqual("/", AWSSDKUtils.CanonicalizeResourcePathV2(null, null, false, null));
            Assert.AreEqual("/", AWSSDKUtils.CanonicalizeResourcePathV2(null, string.Empty, false, null));
            Assert.AreEqual("/", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://ec2.us-west-1.amazonaws.com"), null, false, null));
            Assert.AreEqual("/", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://ec2.us-west-1.amazonaws.com"), string.Empty, false, null));
            Assert.AreEqual("/custompath", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/custompath"), null, false, null));
            Assert.AreEqual("/custompath", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/custompath"), string.Empty, false, null));

            Assert.AreEqual(
                "/vx_folder/1.0%5Cdatafiles%5Cfile.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://s3-eu-west-1.amazonaws.com/"), @"/{a}/{b}", false, new Dictionary<string, string> { {"{a}", "vx_folder" },{ "{b}", @"1.0\datafiles\file.json" } }));

            Assert.AreEqual(
                "/custompath/vx_folder/1.0%5Cdatafiles%5Cfile.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/custompath"), @"/{a}/{b}", false, new Dictionary<string, string> { { "{a}", "vx_folder" }, { "{b}", @"1.0\datafiles\file.json" } }));

            Assert.AreEqual("/%40%23%24%3A%21.json",
                    AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost"), @"/{a}", false, new Dictionary<string, string> { { "{a}", "@#$:!.json" } }));

            Assert.AreEqual("/$custompath/%40%23%24%3A%21.json",
                    AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/$custompath"), @"/{a}", false, new Dictionary<string, string> { { "{a}", "@#$:!.json" } }));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathDoubleEncoded()
        {
            Assert.AreEqual("/", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://ec2.us-west-1.amazonaws.com"), null, true, null));
            Assert.AreEqual("/", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://ec2.us-west-1.amazonaws.com"), string.Empty, true, null));
            Assert.AreEqual("/custompath", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/custompath"), null, true, null));
            Assert.AreEqual("/custompath", AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/custompath"), string.Empty, true, null));

            // exception because the URI is necessary to decide whether or not to pre URL encode
            AssertExtensions.ExpectException(() => AWSSDKUtils.CanonicalizeResourcePathV2(null, "doesn't matter", true, null), typeof(ArgumentNullException));

            // In the new signer path, if it's s3, we pass in false for double encoding
            Assert.AreEqual(
                "/vx_folder/1.0%5Cdatafiles%5Cfile.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://s3-eu-west-1.amazonaws.com/"), @"/{a}/{b}", false, new Dictionary<string, string> { { "{a}", "vx_folder" }, { "{b}", @"1.0\datafiles\file.json" } }));

            // should be double URL encoded because it's not S3
            Assert.AreEqual(
                "/custompath/vx_folder/1.0%255Cdatafiles%255Cfile.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/custompath"), @"/{a}/{b}", true, new Dictionary<string, string> { { "{a}", "vx_folder" }, { "{b}", @"1.0\datafiles\file.json" } }));
            // some services like apiagatewaymanagementapi allow special characters to be in the configured endpoint's resource path, in this case the endpoint's resource path is single encoded 
            // and the resource path from the request is double encoded. Since $ is the only special character allowed in the endpoint, we test for this case
            Assert.AreEqual(
                "/$custompath/vx_folder/1.0%255Cdatafiles%255Cfile.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/$custompath"), @"/{a}/{b}", true, new Dictionary<string, string> { { "{a}", "vx_folder" }, { "{b}", @"1.0\datafiles\file.json" } }));

            Assert.AreEqual("/$custompath/%2540%2523%2524%253A%2521.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/$custompath"), @"/{a}", true, new Dictionary<string, string> { { "{a}", "@#$:!.json" } }));
            
            Assert.AreEqual("/%2540%2523%2524%253A%2521.json",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost"), @"/{a}", true, new Dictionary<string, string> { { "{a}", "@#$:!.json" } }));
            
            Assert.AreEqual("/$custompath/nospecialcharacters",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://customhost/$custompath"), @"/{a}", true, new Dictionary<string, string> { { "{a}", "nospecialcharacters" } }));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathS3DecodedKeySinglePass()
        {
            // The standalone SigV4 signer feeds S3 the DECODED object key as a greedy {Path+} label with a
            // single encode pass (encode = false). This is how the generated S3 client signs a key, and it
            // reproduces S3's own canonical path — S3 decodes the wire path before signing, so the canonical
            // form is one URL-encode of the decoded key. This is the behavior that replaced the old zero-pass
            // "already encoded" mode.

            // A decoded space encodes to "%20" (one pass), matching what S3 canonicalizes.
            Assert.AreEqual(
                "/hello%20world",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://bucket.s3.us-east-1.amazonaws.com"), "/{Path+}", false, new Dictionary<string, string> { { "{Path+}", "hello world" } }));

            // Decoded sub-delims '+' and '=' get strict-encoded by the Label encoder to "%2B"/"%3D".
            Assert.AreEqual(
                "/a%2Bb%3Dc",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://bucket.s3.us-east-1.amazonaws.com"), "/{Path+}", false, new Dictionary<string, string> { { "{Path+}", "a+b=c" } }));

            // A key that literally contains a slash is a DECODED "/". Because {Path+} is greedy the slash stays
            // a segment boundary, so the canonical path is "/a/b" — exactly what S3 computes when a caller sends
            // the wire path "/a%2Fb" (S3 decodes "%2F" to "/"). The facade decodes the wire path before binding
            // it here, so an encoded slash and a real slash canonicalize identically, as S3 requires.
            Assert.AreEqual(
                "/a/b",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://bucket.s3.us-east-1.amazonaws.com"), "/{Path+}", false, new Dictionary<string, string> { { "{Path+}", "a/b" } }));

            // Decoded unicode is UTF-8 percent-encoded in one pass.
            Assert.AreEqual(
                "/hello%20world/caf%C3%A9-%E2%98%83.txt",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://bucket.s3.us-east-1.amazonaws.com"), "/{Path+}", false, new Dictionary<string, string> { { "{Path+}", "hello world/café-☃.txt" } }));

            // Contrast the non-S3 path: the facade feeds the ENCODED wire path (not decoded), so the single pass
            // double-encodes it. For wire "/a%2Fb" the {Path+} value is the encoded "a%2Fb", which becomes
            // "/a%252Fb" — matching what execute-api canonicalizes. This is the S3-vs-non-S3 divergence.
            Assert.AreEqual(
                "/a%252Fb",
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://example.amazonaws.com"), "/{Path+}", false, new Dictionary<string, string> { { "{Path+}", "a%2Fb" } }));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/", false, "/")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/", true, "/")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/a/b/c", true, "/a/b/c")]
        // Empty segments are kept.
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "//a//b//", false, "//a//b//")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/reports/2026/Q4 summary (final).pdf", false, "/reports/2026/Q4%20summary%20(final).pdf")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/reports/2026/Q4 summary (final).pdf", true, "/reports/2026/Q4%2520summary%2520(final).pdf")]
        [DataRow(null, "/reports/2026/Q4 summary (final).pdf", false, "/reports/2026/Q4%20summary%20(final).pdf")]
        // A '%' in the resource path is encoded again.
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/already%2Fencoded/x%20y", false, "/already%252Fencoded/x%2520y")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/already%2Fencoded/x%20y", true, "/already%25252Fencoded/x%252520y")]
        // An endpoint path that ends with '/' is joined to the resource path with a second '/'.
        [DataRow("https://customhost/$custom%20path/", "/", false, "/$custom%2520path/")]
        [DataRow("https://customhost/$custom%20path/", "/a/b/c", false, "/$custom%2520path//a/b/c")]
        [DataRow("https://customhost/$custom%20path/", "/a/b/c", true, "/$custom%252520path//a/b/c")]
        public void TestCanonicalizeResourcePathWithoutPathResources(string endpoint, string resourcePath, bool encode, string expected)
        {
            var endpointUri = endpoint == null ? null : new Uri(endpoint);
            Assert.AreEqual(expected, AWSSDKUtils.CanonicalizeResourcePathV2(endpointUri, resourcePath, encode, null));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("https://lambda.us-west-2.amazonaws.com/", "/2015-03-31/functions/{FunctionName}/invocations", false, new[] { "{FunctionName}", "my-function:prod" }, "/2015-03-31/functions/my-function%3Aprod/invocations")]
        [DataRow("https://lambda.us-west-2.amazonaws.com/", "/2015-03-31/functions/{FunctionName}/invocations", true, new[] { "{FunctionName}", "my-function:prod" }, "/2015-03-31/functions/my-function%253Aprod/invocations")]
        // A '/' in a non-greedy label is encoded.
        [DataRow("https://lambda.us-west-2.amazonaws.com/", "/2015-03-31/functions/{FunctionName}/invocations", false, new[] { "{FunctionName}", "arn:aws:lambda:us-west-2:123456789012:function:f/x" }, "/2015-03-31/functions/arn%3Aaws%3Alambda%3Aus-west-2%3A123456789012%3Afunction%3Af%2Fx/invocations")]
        [DataRow("https://lambda.us-west-2.amazonaws.com/", "/2015-03-31/functions/{FunctionName}/invocations", true, new[] { "{FunctionName}", "arn:aws:lambda:us-west-2:123456789012:function:f/x" }, "/2015-03-31/functions/arn%253Aaws%253Alambda%253Aus-west-2%253A123456789012%253Afunction%253Af%252Fx/invocations")]
        // A '/' in a greedy label stays a segment boundary, including leading, trailing and repeated ones.
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Key+}", false, new[] { "{Key+}", "photos/2026/11/20/IMG 0001 (copy).jpg" }, "/photos/2026/11/20/IMG%200001%20%28copy%29.jpg")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Key+}", true, new[] { "{Key+}", "photos/2026/11/20/IMG 0001 (copy).jpg" }, "/photos/2026/11/20/IMG%25200001%2520%2528copy%2529.jpg")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Key+}", false, new[] { "{Key+}", "/leading/and/trailing/" }, "//leading/and/trailing/")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Key+}", true, new[] { "{Key+}", "a//b" }, "/a//b")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Key+}", false, new[] { "{Key+}", "" }, "/")]
        [DataRow("https://customhost/$custom%20path/", "/{Key+}", true, new[] { "{Key+}", "" }, "/$custom%252520path//")]
        // Reserved characters, '%', and multi-byte UTF-8 in a greedy label.
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Bucket}/{Key+}", false, new[] { "{Bucket}", "b", "{Key+}", "100%/\u00E9/\uD83D\uDE00/~*'()!$&+,;=:@" }, "/b/100%25/%C3%A9/%F0%9F%98%80/~%2A%27%28%29%21%24%26%2B%2C%3B%3D%3A%40")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{Bucket}/{Key+}", true, new[] { "{Bucket}", "b", "{Key+}", "100%/\u00E9/\uD83D\uDE00/~*'()!$&+,;=:@" }, "/b/100%2525/%25C3%25A9/%25F0%259F%2598%2580/~%252A%2527%2528%2529%2521%2524%2526%252B%252C%253B%253D%253A%2540")]
        // A null label value produces an empty segment.
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{a}", false, new[] { "{a}", null }, "/")]
        // A repeated label is replaced each time. A label with no value, or a greedy label whose key is not
        // in the dictionary, is encoded as literal text.
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{a}/{a}/{missing}", false, new[] { "{a}", "x y" }, "/x%20y/x%20y/%7Bmissing%7D")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{a}/{a}/{missing}", true, new[] { "{a}", "x y" }, "/x%2520y/x%2520y/%257Bmissing%257D")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{a+}", false, new[] { "{a}", "not/greedy" }, "/%7Ba+%7D")]
        [DataRow("https://my-bucket.s3.us-west-2.amazonaws.com", "/{a}/b", true, new string[0], "/%257Ba%257D/b")]
        [DataRow(null, "/{a}/{Key+}", false, new[] { "{a}", "s v", "{Key+}", "k/v w" }, "/s%20v/k/v%20w")]
        public void TestCanonicalizeResourcePathWithPathResources(string endpoint, string resourcePath, bool encode, string[] pathResourceKeysAndValues, string expected)
        {
            var pathResources = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int i = 0; i < pathResourceKeysAndValues.Length; i += 2)
                pathResources[pathResourceKeysAndValues[i]] = pathResourceKeysAndValues[i + 1];

            var endpointUri = endpoint == null ? null : new Uri(endpoint);
            Assert.AreEqual(expected, AWSSDKUtils.CanonicalizeResourcePathV2(endpointUri, resourcePath, encode, pathResources));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathWithOtherPathResourceDictionaries()
        {
            var endpoint = new Uri("https://my-bucket.s3.us-west-2.amazonaws.com");

            // Label lookup goes through the dictionary's own comparer.
            var caseInsensitive = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "{a}", "ci/value" } };
            Assert.AreEqual("/ci%2Fvalue/ci%2Fvalue", AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/{A}/{a}", false, caseInsensitive));
            Assert.AreEqual("/ci%252Fvalue/ci%252Fvalue", AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/{A}/{a}", true, caseInsensitive));

            // An IDictionary that is not a Dictionary<string, string>.
            var sorted = new SortedDictionary<string, string>(StringComparer.Ordinal) { { "{a}", "s v" }, { "{Key+}", "k/v w" } };
            Assert.AreEqual("/s%20v/k/v%20w", AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/{a}/{Key+}", false, sorted));
            Assert.AreEqual("/s%2520v/k/v%2520w", AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/{a}/{Key+}", true, sorted));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathLoneSurrogates()
        {
            // Lone surrogates are encoded as U+FFFD (EF BF BD).
            var endpoint = new Uri("https://my-bucket.s3.us-west-2.amazonaws.com");
            var pathResources = new Dictionary<string, string> { { "{a}", "\uDC00x" } };
            Assert.AreEqual("/lone%EF%BF%BDsurrogate/%EF%BF%BDx", AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/lone\uD800surrogate/{a}", false, pathResources));
            Assert.AreEqual("/lone%25EF%25BF%25BDsurrogate/%25EF%25BF%25BDx", AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/lone\uD800surrogate/{a}", true, pathResources));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathLongSegments()
        {
            // Segments longer than the stack scratch buffer, so the pooled-buffer path runs.
            const string unit = "seg ment/\u00E9%";
            var longValue = string.Concat(Enumerable.Repeat(unit, 60));
            var s3Endpoint = new Uri("https://my-bucket.s3.us-west-2.amazonaws.com");

            Assert.AreEqual(
                "/" + string.Concat(Enumerable.Repeat("seg%2520ment/%25C3%25A9%2525", 60)),
                AWSSDKUtils.CanonicalizeResourcePathV2(s3Endpoint, "/" + longValue, true, null));
            Assert.AreEqual(
                "/" + string.Concat(Enumerable.Repeat("seg%20ment%C3%A9%25", 60)),
                AWSSDKUtils.CanonicalizeResourcePathV2(s3Endpoint, "/" + longValue.Replace("/", ""), false, null));
            Assert.AreEqual(
                "/" + string.Concat(Enumerable.Repeat("seg%20ment/%C3%A9%25", 60)),
                AWSSDKUtils.CanonicalizeResourcePathV2(s3Endpoint, "/{Key+}", false, new Dictionary<string, string> { { "{Key+}", longValue } }));
            Assert.AreEqual(
                "/x/" + string.Concat(Enumerable.Repeat("seg%2520ment%252F%25C3%25A9%2525", 60)),
                AWSSDKUtils.CanonicalizeResourcePathV2(new Uri("https://lambda.us-west-2.amazonaws.com/"), "/x/{a}", true, new Dictionary<string, string> { { "{a}", longValue } }));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TestCanonicalizeResourcePathInvalidArguments()
        {
            var endpoint = new Uri("https://my-bucket.s3.us-west-2.amazonaws.com");

            // The endpoint is required when encoding, with or without path resources.
            Assert.ThrowsExactly<ArgumentNullException>(() => AWSSDKUtils.CanonicalizeResourcePathV2(null, "/{a}", true, new Dictionary<string, string> { { "{a}", "x" } }));

            // Existing behavior: a null value for a greedy label throws NullReferenceException.
            var nullGreedy = new Dictionary<string, string> { { "{Key+}", null } };
            Assert.ThrowsExactly<NullReferenceException>(() => AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/{Key+}", false, nullGreedy));
            Assert.ThrowsExactly<NullReferenceException>(() => AWSSDKUtils.CanonicalizeResourcePathV2(endpoint, "/{Key+}", true, nullGreedy));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public async Task TestSignerWithBasicCredentialsAsync()
        {
            var pipeline = new RuntimePipeline(new MockHandler());            
            pipeline.AddHandler(new Signer());

            var signer = new MockSigner();
            var context = CreateTestContext(signer);
            context.RequestContext.Identity = new BasicAWSCredentials("accessKey", "secretKey");
            await pipeline.InvokeAsync<AmazonWebServiceResponse>(context);

            Assert.IsTrue(context.RequestContext.IsSigned);
            Assert.AreEqual(1, signer.SignCount);
        }

        [TestMethod]
        [TestCategory("Runtime")]
        [TestCategory("Signer")]
        public void TestV4SignerHandlesAnonymousCredentials()
        {
            var mock = new Moq.Mock<IRequest>().SetupAllProperties();
            var requestMock = new Moq.Mock<AmazonWebServiceRequest>().SetupAllProperties();
            var request = mock.Object;
            var config = new AmazonS3Config { RegionEndpoint = RegionEndpoint.USEast1 };

            mock.SetupGet(x => x.Headers).Returns(new Dictionary<string, string>());
            mock.SetupGet(x => x.OriginalRequest).Returns(requestMock.Object);
            request.Endpoint = EndpointResolver.DetermineEndpoint(config, request);

            var signer = new AWS4Signer();
            var credentials = new AnonymousAWSCredentials();

            // After the SRA changes, the signers were updated to retrieve credentials themselves (instead of
            // relying on a pipeline handler to place the value in the request context). One miss from the original
            // implementation is that customers may call the signer indirectly with anonymous credentials (for example, if
            // their environment is set to assume a role with web identity).
            signer.Sign(request, config, new RequestMetrics(), credentials);

            // This test verifies the signer does not fail with a null reference exception, but doesn't add the authorization
            // header either.
            Assert.IsFalse(request.Headers.ContainsKey(HeaderKeys.AuthorizationHeader));
        }
    }
}
