using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Telemetry;
using Amazon.Runtime.Telemetry.Metrics;
using Amazon.Runtime.Telemetry.Metrics.NoOp;
using Amazon.Runtime.Telemetry.Tracing;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using AWSSDK_DotNet.UnitTests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AWSSDK.UnitTests
{
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Runtime")]

    public class HttpHandlerTests
    {
        static object callbackSender = new object();

        [TestMethod]
#if !NETFRAMEWORK
        [Ignore]
#endif
        public void TestSuccessfulCall()
        {
            var factory = new MockHttpRequestFactory();
            var httpHandler = new HttpHandler<Stream>(factory, callbackSender);
            _ = new RuntimePipeline(httpHandler);
            
            var executionContext = CreateExecutionContextForListBuckets();     
            httpHandler.InvokeSync(executionContext);

            Assert.IsNotNull(executionContext.ResponseContext.HttpResponse);
            var httpRequest = factory.LastCreatedRequest;
            Assert.AreEqual("GET",httpRequest.Method);
            Assert.IsTrue(httpRequest.IsConfigureRequestCalled);
            Assert.IsTrue(httpRequest.IsSetRequestHeadersCalled);
            Assert.IsTrue(httpRequest.IsDisposed);
            Assert.IsFalse(httpRequest.IsAborted);
        }

        [TestMethod]
#if !NETFRAMEWORK
        [Ignore]
#endif
        public void TestErrorCall()
        {
            var factory = new MockHttpRequestFactory
            {
                GetResponseAction = () => { throw new IOException(); }
            };
            var httpHandler = new HttpHandler<Stream>(factory, callbackSender);
            _ = new RuntimePipeline(httpHandler);
            
            var executionContext = CreateExecutionContextForListBuckets();
            Utils.AssertExceptionExpected(() =>
            {
                httpHandler.InvokeSync(executionContext);
            }, typeof(IOException));
            
            var httpRequest = factory.LastCreatedRequest;
            Assert.AreEqual("GET", httpRequest.Method);
            Assert.IsTrue(httpRequest.IsConfigureRequestCalled);
            Assert.IsTrue(httpRequest.IsSetRequestHeadersCalled);
            Assert.IsTrue(httpRequest.IsDisposed);
        }

#if NETFRAMEWORK
        [TestMethod]
        [TestCategory(@"Runtime\AsyncNetFramework")]
        public async Task TestSuccessfulAsyncCall()
        {
            var factory = new MockHttpRequestFactory();
            var httpHandler = new HttpHandler<Stream>(factory, callbackSender);
            _ = new RuntimePipeline(httpHandler);
            
            var executionContext = CreateExecutionContextForListBuckets();
            await httpHandler.InvokeAsync<ListBucketsResponse>(executionContext);

            Assert.IsNotNull(executionContext.ResponseContext.HttpResponse);
            var httpRequest = factory.LastCreatedRequest;
            Assert.AreEqual("GET", httpRequest.Method);
            Assert.IsTrue(httpRequest.IsConfigureRequestCalled);
            Assert.IsTrue(httpRequest.IsSetRequestHeadersCalled);
            Assert.IsTrue(httpRequest.IsDisposed);
            Assert.IsFalse(httpRequest.IsAborted); 
        }

        [TestMethod]
        [TestCategory(@"Runtime\AsyncNetFramework")]
        public async Task TestErrorAsyncCall()
        {
            var factory = new MockHttpRequestFactory
            {
                GetResponseAction = () => { throw new IOException(); }
            };
            var httpHandler = new HttpHandler<Stream>(factory, callbackSender);
            _ = new RuntimePipeline(httpHandler);
            
            var executionContext = CreateExecutionContextForListBuckets();
            await Assert.ThrowsExactlyAsync<IOException>(() => httpHandler.InvokeAsync<AmazonWebServiceResponse>(executionContext));
            
            var httpRequest = factory.LastCreatedRequest;
            Assert.AreEqual("GET", httpRequest.Method);
            Assert.IsTrue(httpRequest.IsConfigureRequestCalled);
            Assert.IsTrue(httpRequest.IsSetRequestHeadersCalled);
            Assert.IsTrue(httpRequest.IsDisposed);
        }

        [TestMethod]
        public void TestStoringContextAttributes()
        {
            var requestContext = new RequestContext(true, new NullSigner());

            requestContext.ContextAttributes["foo"] = "bar";
            Assert.AreEqual("bar", requestContext.ContextAttributes["foo"]);
        }
#endif

        [TestMethod]
        public void ComposeRequestUrl_MatchesComposeUrlAndReusesUnchangedUri()
        {
            var withPathResource = CreateRequest("https://bucket.s3.amazonaws.com", "/{Key+}");
            withPathResource.AddPathResource("{Key+}", "a/b+c:d");
            var withSubResource = CreateRequest("https://bucket.s3.amazonaws.com", "/key");
            withSubResource.AddSubResource("versionId", "v1");
            withSubResource.AddSubResource("acl");
            var requests = new[]
            {
                CreateRequest("https://dynamodb.us-east-1.amazonaws.com", "/"),
                CreateRequest("https://dynamodb.us-east-1.amazonaws.com", "/"),
                CreateRequest("https://dynamodb.us-west-2.amazonaws.com", "/"),
                withPathResource,
                withSubResource,
            };

            var handler = new HttpHandler<Stream>(new MockHttpRequestFactory(), callbackSender);
            Uri previous = null;
            foreach (var request in requests)
            {
                var expected = AmazonServiceClient.ComposeUrl(request);
                var actual = handler.ComposeRequestUrl(request);
                Assert.AreEqual(expected.OriginalString, actual.OriginalString);
                Assert.AreEqual(expected.AbsoluteUri, actual.AbsoluteUri);
#if !NETFRAMEWORK
                Assert.AreEqual(previous?.OriginalString == expected.OriginalString, ReferenceEquals(previous, actual));
#endif
                previous = actual;
            }
        }

#if NET8_0_OR_GREATER
        [TestMethod]
        public void ComposeRequestUrl_HonorsCanonicalizationSettingChanges()
        {
            var original = AWSConfigs.DisableDangerousDisablePathAndQueryCanonicalization;
            try
            {
                var handler = new HttpHandler<Stream>(new MockHttpRequestFactory(), callbackSender);
                var request = CreateRequest("https://bucket.s3.amazonaws.com", "/foo/../bar.txt");
                foreach (var disable in new[] { false, true, false })
                {
                    AWSConfigs.DisableDangerousDisablePathAndQueryCanonicalization = disable;
                    Assert.AreEqual(disable ? "/bar.txt" : "/foo/../bar.txt", handler.ComposeRequestUrl(request).AbsolutePath);
                }

                // The flag read for the cache key is the one used to parse, even if the setting changes in between.
                AWSConfigs.DisableDangerousDisablePathAndQueryCanonicalization = true;
                Assert.AreEqual("/foo/../bar.txt", AmazonServiceClient.CreateRequestUri("https://bucket.s3.amazonaws.com/foo/../bar.txt", false).AbsolutePath);
            }
            finally
            {
                AWSConfigs.DisableDangerousDisablePathAndQueryCanonicalization = original;
            }
        }
#endif

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void RecordsRequestSizeOnlyWhenRequestMetricsEnabled(bool enableMetrics)
        {
            var httpHandler = new HttpHandler<Stream>(CreateListBucketsFactory(), callbackSender);
            _ = new RuntimePipeline(httpHandler);
            var executionContext = CreateExecutionContextForListBuckets(enableMetrics: enableMetrics);
            executionContext.RequestContext.Request.HttpMethod = "PUT";
            executionContext.RequestContext.Request.Content = Encoding.UTF8.GetBytes("payload");
            httpHandler.InvokeSync(executionContext);

            var properties = executionContext.RequestContext.Metrics.Properties;
            Assert.AreEqual(enableMetrics, properties.ContainsKey(Metric.RequestSize));
            if (enableMetrics)
                Assert.AreEqual(7, properties[Metric.RequestSize].Single());
        }

        [TestMethod]
        [DataRow(true, false)]
        [DataRow(false, true)]
        public void RecordsHttpTelemetryUnlessBothProvidersAreNoOp(bool customMeter, bool customTracer)
        {
            var meterProvider = new RecordingMeterProvider();
            var tracerProvider = new RecordingTracerProvider();
            var config = new AmazonS3Config { TelemetryProvider = new DefaultTelemetryProvider() };
            if (customMeter)
                config.TelemetryProvider.RegisterMeterProvider(meterProvider);
            if (customTracer)
                config.TelemetryProvider.RegisterTracerProvider(tracerProvider);

            var httpHandler = new HttpHandler<Stream>(CreateListBucketsFactory(), callbackSender);
            _ = new RuntimePipeline(httpHandler);
            var executionContext = CreateExecutionContextForListBuckets(config);
            httpHandler.InvokeSync(executionContext);

            CollectionAssert.AreEqual(customMeter ? new[] { 25L } : new long[0], meterProvider.BytesReceived);
            if (customTracer)
            {
                var span = tracerProvider.Spans.Single(s => s.Name == TelemetryConstants.HTTPRequestSpanName);
                Assert.AreEqual(200, span.Attributes[TelemetryConstants.HTTPStatusCodeAttributeKey]);
                Assert.AreEqual(25L, span.Attributes[TelemetryConstants.HTTPResponseContentLengthAttributeKey]);
            }
        }

        // Pins what MetricsHandler records on the call span when a request fails with a real tracer,
        // and that the failure reaches the caller unchanged.
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task MetricsHandler_RecordingTracer_CallSpanGetsExceptionDetails(bool async)
        {
            var tracerProvider = new RecordingTracerProvider();
            var config = new AmazonS3Config { TelemetryProvider = new DefaultTelemetryProvider() };
            config.TelemetryProvider.RegisterTracerProvider(tracerProvider);
            var expected = new AmazonServiceException("The conditional request failed", ErrorType.Sender, "ConditionalCheckFailedException", "REQ123", HttpStatusCode.BadRequest);
            try
            {
                throw expected;
            }
            catch (AmazonServiceException)
            {
                // Thrown once so StackTrace is populated, as it is for a real failure.
            }
            var handler = new MetricsHandler
            {
                InnerHandler = new ThrowingHandler { Exception = expected },
                Logger = Amazon.Runtime.Internal.Util.Logger.EmptyLogger,
            };
            var executionContext = CreateExecutionContextForListBuckets(config);

            Exception actual = null;
            try
            {
                if (async) await handler.InvokeAsync<AmazonWebServiceResponse>(executionContext);
                else handler.InvokeSync(executionContext);
            }
            catch (Exception e)
            {
                actual = e;
            }

            Assert.AreSame(expected, actual);
            var span = tracerProvider.Spans.Single();
            CollectionAssert.AreEqual(new Exception[] { expected }, span.RecordedExceptions);
            Assert.AreEqual(typeof(AmazonServiceException).ToString(), span.Attributes[TelemetryConstants.ExceptionTypeAttributeKey]);
            Assert.AreEqual(expected.Message, span.Attributes[TelemetryConstants.ExceptionMessageAttributeKey]);
            Assert.IsFalse(string.IsNullOrEmpty((string)span.Attributes[TelemetryConstants.ExceptionStackTraceAttributeKey]));
            Assert.AreEqual("ConditionalCheckFailedException", span.Attributes[TelemetryConstants.AWSErrorCodeAttributeKey]);
            Assert.AreEqual(400, span.Attributes[TelemetryConstants.HTTPStatusCodeAttributeKey]);
            Assert.AreEqual("REQ123", span.Attributes[TelemetryConstants.RequestIdAttributeKey]);
        }

#if !NETFRAMEWORK
        [TestMethod]
        public void HttpClientResponseData_CopiesFirstValueOfEachHeader()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Encoding.UTF8.GetBytes("{\"a\":1}")) };
            response.Headers.TryAddWithoutValidation("x-amzn-RequestId", "request-id-1");
            response.Headers.TryAddWithoutValidation("x-multi", new[] { "first", "second" });
            response.Headers.TryAddWithoutValidation("x-empty", "");
            response.Headers.TryAddWithoutValidation("Cache-Control", "no-cache,   max-age=0");
            response.Headers.TryAddWithoutValidation("Age", "not-a-number");
            response.Headers.TryAddWithoutValidation("x-amz-dup", "from-response");
            response.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json; charset=utf-8");
            response.Content.Headers.TryAddWithoutValidation("Last-Modified", "garbage");
            response.Content.Headers.TryAddWithoutValidation("X-Amz-Dup", "from-content");

            var data = new HttpClientResponseData(response);

            var expected = new[]
            {
                ("x-amzn-RequestId", "request-id-1"),
                ("x-multi", "first"),
                ("x-empty", ""),
                ("Cache-Control", "no-cache, max-age=0"),
                ("Age", "not-a-number"),
                ("x-amz-dup", "from-response"),
                ("Content-Type", "application/json; charset=utf-8"),
                ("Last-Modified", "garbage"),
                ("Content-Length", "7"),
            };
            var names = data.GetHeaderNames();
            CollectionAssert.AreEqual(expected.Select(h => h.Item1).ToArray(), names);
            Assert.AreSame(names, data.GetHeaderNames());
            foreach (var (name, value) in expected)
            {
                Assert.AreEqual(value, data.GetHeaderValue(name.ToUpperInvariant()), name);
                Assert.IsTrue(data.IsHeaderPresent(name.ToLowerInvariant()), name);
            }
            Assert.AreEqual("application/json", data.ContentType);
            Assert.AreEqual(7, data.ContentLength);
            Assert.AreEqual(string.Empty, data.GetHeaderValue("x-missing"));
            Assert.IsFalse(data.IsHeaderPresent("x-missing"));
            Assert.IsFalse(data.IsHeaderPresent(null));
        }

        [TestMethod]
        public void HttpClientResponseData_EventStreamConstructorHasNoHeaders()
        {
            var data = new HttpClientResponseData(new Dictionary<string, Amazon.Runtime.EventStreams.IEventStreamHeader>());
            Assert.IsNull(data.GetHeaderNames());
            Assert.AreEqual(string.Empty, data.GetHeaderValue("x-amzn-RequestId"));
            Assert.IsFalse(data.IsHeaderPresent("x-amzn-RequestId"));
        }

        [TestMethod]
        public void HttpClientResponseData_Over16Headers_UsesDictionaryFallbackPreservingOrder()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Encoding.UTF8.GetBytes("ok")) };
            for (int i = 0; i < 20; i++)
            {
                response.Headers.TryAddWithoutValidation($"x-hdr-{i:D2}", $"val-{i:D2}");
            }
            response.Content.Headers.TryAddWithoutValidation("x-hdr-00", "content-dup");
            response.Content.Headers.TryAddWithoutValidation("Content-Type", "text/plain");

            var data = new HttpClientResponseData(response);
            var names = data.GetHeaderNames();
            Assert.AreEqual(22, names.Length); // 20 response headers + Content-Type + Content-Length
            Assert.AreEqual("x-hdr-00", names[0]);
            Assert.AreEqual("val-00", data.GetHeaderValue("X-HDR-00"));
            Assert.AreEqual("val-19", data.GetHeaderValue("x-hdr-19"));
            Assert.IsTrue(data.IsHeaderPresent("Content-Type"));
            Assert.IsFalse(data.IsHeaderPresent("x-missing"));
        }

        [TestMethod]
        public void HttpWebRequestMessage_GetRequestContentAsync_CachesNullTaskAndSetsContentType()
        {
            using (var message = new HttpWebRequestMessage(new HttpClient(), new Uri("https://example.com"), new MockClientConfig()))
            {
                Assert.AreSame(message.GetRequestContentAsync(), message.GetRequestContentAsync());

                var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Content-Type"] = "application/x-www-form-urlencoded; charset=utf-8",
                    ["X-Amz-Target"] = "AmazonSQS.SendMessage"
                };
                message.SetRequestHeaders(headers);
                message.WriteToRequestBody(null, Encoding.UTF8.GetBytes("Action=Publish"), headers);

                Assert.IsTrue(message.Request.Headers.Contains("X-Amz-Target"));
                Assert.AreEqual("application/x-www-form-urlencoded", message.Request.Content.Headers.ContentType.MediaType);
                Assert.AreEqual("utf-8", message.Request.Content.Headers.ContentType.CharSet);
            }
        }

        [TestMethod]
        public void HttpWebRequestMessage_ReusesStandardHttpMethods()
        {
            foreach (var method in new[] { HttpMethod.Get, HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Head, HttpMethod.Options })
                Assert.AreSame(method, HttpWebRequestMessage.GetHttpMethod(method.Method));
            foreach (var method in new[] { "PATCH", "get" })
                Assert.AreEqual(new HttpMethod(method).Method, HttpWebRequestMessage.GetHttpMethod(method).Method);

            using (var message = new HttpWebRequestMessage(new HttpClient(), new Uri("https://example.com"), new MockClientConfig()))
            {
                message.Method = "POST";
                Assert.AreSame(HttpMethod.Post, message.Request.Method);
                Assert.AreEqual("POST", message.Method);
            }
        }
#endif

        private static IRequest CreateRequest(string endpoint, string resourcePath)
        {
            return new DefaultRequest(new MockAmazonWebServiceRequest(), "TestService")
            {
                Endpoint = new Uri(endpoint),
                ResourcePath = resourcePath
            };
        }

        private static MockHttpRequestFactory CreateListBucketsFactory()
        {
            return new MockHttpRequestFactory
            {
#if NETFRAMEWORK
                ResponseCreator = _ => MockWebResponse.Create(HttpStatusCode.OK, new Dictionary<string, string> { { "Content-Length", "25" } }, "<ListAllMyBucketsResult/>")
#else
                ResponseCreator = _ => new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(Encoding.UTF8.GetBytes("<ListAllMyBucketsResult/>"))
                }
#endif
            };
        }

        private class ThrowingHandler : PipelineHandler
        {
            public Exception Exception { get; set; }

            public override void InvokeSync(IExecutionContext executionContext) => throw Exception;

            public override async Task<T> InvokeAsync<T>(IExecutionContext executionContext)
            {
                await Task.Yield();
                throw Exception;
            }
        }

        private class RecordingMeterProvider : MeterProvider
        {
            public List<long> BytesReceived { get; } = new List<long>();
            public override Meter GetMeter(string scope, Attributes attributes = null) => new RecordingMeter(this);

            private class RecordingMeter : NoOpMeter
            {
                private readonly RecordingMeterProvider _provider;
                public RecordingMeter(RecordingMeterProvider provider) { _provider = provider; }
                public override MonotonicCounter<T> CreateMonotonicCounter<T>(string name, string units = null, string description = null)
                    => name == TelemetryConstants.HTTPBytesReceivedMetricName ? new Counter<T>(_provider) : base.CreateMonotonicCounter<T>(name, units, description);
            }

            private class Counter<T> : MonotonicCounter<T> where T : struct
            {
                private readonly RecordingMeterProvider _provider;
                public Counter(RecordingMeterProvider provider) { _provider = provider; }
                public override void Add(T value, Attributes attributes = null) => _provider.BytesReceived.Add(Convert.ToInt64(value));
            }
        }

        private class RecordingTracerProvider : TracerProvider
        {
            public List<RecordingSpan> Spans { get; } = new List<RecordingSpan>();
            public override Tracer GetTracer(string scope) => new RecordingTracer(Spans);

            private class RecordingTracer : Tracer
            {
                private readonly List<RecordingSpan> _spans;
                public RecordingTracer(List<RecordingSpan> spans) { _spans = spans; }
                public override TraceSpan CreateSpan(string name, Attributes initialAttributes = null, SpanKind spanKind = SpanKind.INTERNAL, SpanContext parentContext = null)
                {
                    var span = new RecordingSpan(name);
                    _spans.Add(span);
                    return span;
                }
            }
        }

        private class RecordingSpan : TraceSpan
        {
            public RecordingSpan(string name) { Name = name; }
            public Dictionary<string, object> Attributes { get; } = new Dictionary<string, object>();
            public override void SetAttribute(string key, object value) => Attributes[key] = value;
            public override void EmitEvent(string name, Attributes attributes = null) { }
            public override void SetStatus(SpanStatus status) { }
            public List<Exception> RecordedExceptions { get; } = new List<Exception>();
            public override void RecordException(Exception exception, Attributes attributes = null) => RecordedExceptions.Add(exception);
            public override void End() { }
        }

        private ExecutionContext CreateExecutionContextForListBuckets(IClientConfig config = null, bool enableMetrics = true)
        {
            var listBucketsRequest = new ListBucketsRequest();       
            var executionContext = new ExecutionContext(
                new RequestContext(enableMetrics, new NullSigner())
                {
                    ClientConfig = config ?? new AmazonS3Config(),
                    Marshaller = new ListBucketsRequestMarshaller(),
                    OriginalRequest = listBucketsRequest,
                    Request = new ListBucketsRequestMarshaller().Marshall(listBucketsRequest),
                    Unmarshaller = new ListBucketsResponseUnmarshaller()
                },
                new ResponseContext()
            );

            // Create and set the internal ServiceMetadata via reflection
            var serviceMetaData = Assembly.GetAssembly(executionContext.GetType()).CreateInstance("Amazon.Runtime.Internal.ServiceMetadata");
            executionContext.RequestContext.GetType().GetProperty("ServiceMetaData").SetValue(executionContext.RequestContext, serviceMetaData);

            executionContext.RequestContext.Request.Endpoint = new Uri(@"http://ListBuckets");
            return executionContext;
        }

        /// <summary>
        /// Not thread safe, initialize once for each test.
        /// </summary>
        public class MockHttpRequestFactory : IHttpRequestFactory<Stream>
        {    
            public Action GetResponseAction { get; set; }

#if NETFRAMEWORK
            public Func<MockHttpRequest, HttpWebResponse> ResponseCreator { get; set; }
#else
            public Func<MockHttpRequest, HttpResponseMessage> ResponseCreator { get; set; }
#endif

            public MockHttpRequest LastCreatedRequest { get; private set; }

            public IHttpRequest<Stream> CreateHttpRequest(Uri requestUri)
            {
                this.LastCreatedRequest = new MockHttpRequest(requestUri, this.GetResponseAction, this.ResponseCreator);
                return this.LastCreatedRequest;
            }

            public void Dispose()
            {        
            }
        }

        public class MockHttpRequest : IHttpRequest<Stream>
        {
            private Stream requestStream = null;

            public bool IsDisposed { get; set; }

            public bool IsAborted { get; set; }

            public bool IsConfigureRequestCalled { get; set; }

            public bool IsSetRequestHeadersCalled { get; set; }

            public bool IsGetRequestContentCalled { get; set; }
            
            public string Method { get; set; }

            public Uri RequestUri { get; set; }

            public Action GetResponseAction { get; set; }

            public Version HttpProtocolVersion { get; set; }

#if NETFRAMEWORK
            public Func<MockHttpRequest, HttpWebResponse> ResponseCreator { get; set; }

            public MockHttpRequest(Uri requestUri, Action action, Func<MockHttpRequest, HttpWebResponse> responseCreator = null)
#else
            public Func<MockHttpRequest, HttpResponseMessage> ResponseCreator { get; set; }

            public MockHttpRequest(Uri requestUri, Action action, Func<MockHttpRequest, HttpResponseMessage> responseCreator = null)
#endif
            {
                this.RequestUri = requestUri;
                this.GetResponseAction = action;
                this.ResponseCreator = responseCreator ?? CreateResponse;
            }

#if NETFRAMEWORK
            private HttpWebResponse CreateResponse(MockHttpRequest request)
#else
            private HttpResponseMessage CreateResponse(MockHttpRequest request)
#endif
            {
                // Extract the last segment of the URI, this is the custom URI 
                // sent by the unit tests.
                var resourceName = request.RequestUri.Host.Split('.').Last();
                var response =  MockWebResponse.CreateFromResource(resourceName);

                if (response.StatusCode >= HttpStatusCode.OK && response.StatusCode <= (HttpStatusCode)299)
                    return response;
                else                
#if NETFRAMEWORK
                    throw new HttpErrorResponseException(new HttpWebRequestResponseData(response));
#else
                {
                    var instance = Activator.CreateInstance(
                               typeof(HttpClientResponseData),
                               BindingFlags.Instance | BindingFlags.NonPublic,
                               binder: null,
                               args: new[] { response },
                               culture: null
                           );
                    throw new HttpErrorResponseException(instance as HttpClientResponseData);
                }
#endif
            }

            public void ConfigureRequest(IRequestContext requestContext)
            {
                this.IsConfigureRequestCalled = true;
            }

            public void SetRequestHeaders(IDictionary<string, string> headers)
            {
                this.IsSetRequestHeadersCalled = true;
            }

            public Stream GetRequestContent()
            {
                this.IsGetRequestContentCalled = true;
                requestStream = new MemoryStream();
                return requestStream;
            }

            public Amazon.Runtime.Internal.Transform.IWebResponseData GetResponse()
            {
                if (this.GetResponseAction!=null)                
                    this.GetResponseAction();

                var response = ResponseCreator(this);
#if NETFRAMEWORK
                return new HttpWebRequestResponseData(response);
#else
                var instance = Activator.CreateInstance(
                               typeof(HttpClientResponseData),
                               BindingFlags.Instance | BindingFlags.NonPublic,
                               binder: null,
                               args: new[] { response },
                               culture: null
                           );
                return instance as HttpClientResponseData;
#endif
            }

            /// <inheritdoc/>
            public IHttpRequestStreamHandle SetupHttpRequestStreamPublisher(IDictionary<string, string> contentHeaders, IHttpRequestStreamPublisher publisher)
            {
                throw new NotImplementedException();
            }

            public void WriteToRequestBody(Stream requestContent, Stream contentStream, 
                IDictionary<string, string> contentHeaders, IRequestContext requestContext)
            {
                Assert.IsNotNull(requestContent);
                Assert.IsNotNull(contentStream);
                Assert.IsNotNull(contentHeaders);
                Assert.IsNotNull(requestContext);
            }

            public void WriteToRequestBody(Stream requestContent, byte[] content, IDictionary<string, string> contentHeaders)
            {
                Assert.IsNotNull(requestContent);
                Assert.IsNotNull(content);
                Assert.IsNotNull(contentHeaders);
            }

#if !NETFRAMEWORK
            public void WriteToRequestBody(Stream requestContent, ReadOnlyMemory<byte> content, IDictionary<string, string> contentHeaders)
            {
                Assert.IsNotNull(requestContent);
                Assert.IsFalse(content.IsEmpty);
                Assert.IsNotNull(contentHeaders);
            }
#endif

            public void Abort()
            {
                this.IsAborted = true;
            }

#if NETFRAMEWORK
            public Task WriteToRequestBodyAsync(Stream requestContent, Stream contentStream,
                       IDictionary<string, string> contentHeaders, IRequestContext requestContext)
            {
                Assert.IsNotNull(requestContent);
                Assert.IsNotNull(contentStream);
                Assert.IsNotNull(contentHeaders);
                Assert.IsNotNull(requestContext);

                return Task.FromResult(0);
            }

            public Task WriteToRequestBodyAsync(Stream requestContent, byte[] content, IDictionary<string, string> contentHeaders, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
            {
                Assert.IsNotNull(requestContent);
                Assert.IsNotNull(content);
                Assert.IsNotNull(contentHeaders);

                return Task.FromResult(0);
            }

            public Task<Stream> GetRequestContentAsync()
            {
                return GetRequestContentAsync(System.Threading.CancellationToken.None);
            }

            public Task<Stream> GetRequestContentAsync(System.Threading.CancellationToken cancellationToken)
            {
                return Task.FromResult<Stream>(new MemoryStream());
            }

            public Task<IWebResponseData> GetResponseAsync(System.Threading.CancellationToken cancellationToken)
            {
                if (this.GetResponseAction != null)
                    this.GetResponseAction();

                return Task.FromResult<IWebResponseData>(new HttpWebRequestResponseData(
                    MockWebResponse.CreateFromResource(this.RequestUri.Host)
                    as HttpWebResponse));
            }
#endif

            public void Dispose()
            {
                this.IsDisposed = true;
            }

            public Stream SetupProgressListeners(Stream originalStream, long progressUpdateInterval, object sender, EventHandler<StreamTransferProgressArgs> callback)
            {
                return originalStream;
            }

#if !NETFRAMEWORK
            public Task<Stream> GetRequestContentAsync()
            {
                throw new NotImplementedException();
            }

            public Task<IWebResponseData> GetResponseAsync(System.Threading.CancellationToken cancellationToken)
            {
                throw new NotImplementedException();
            }
#endif
        }
    }
}
