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
using System.Collections.Generic;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Protocols;
using Amazon.S3.Model;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// How the marshaller, unmarshaller and error handler choose between <see cref="ClientConfig.Protocol"/> and the
    /// generated request marshaller and response unmarshaller.
    /// </summary>
    [TestClass]
    public class ProtocolSwitchTests : RuntimePipelineTestBase
    {
        private static readonly OperationSchema Operation = new OperationSchema("Op")
        {
            Service = new ServiceSchema("Svc", "com.example"),
            Input = new StructureSchema("OpInput"),
            Output = new StructureSchema("OpOutput") { Create = static () => new OpResponse() },
        };

        private static readonly OperationSchema StreamingOperation = new OperationSchema("Op")
        {
            Service = Operation.Service,
            Input = new StructureSchema("OpInput"),
            Output = new StructureSchema("OpOutput")
            {
                Create = static () => new OpResponse(),
                Members = [new MemberSchema("Body", Prelude.Blob) { Streaming = new() { IsStreaming = true } }],
            },
        };

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheProtocolPathNeedsBothAnOperationSchemaAndAProtocol()
        {
            var protocol = new RecordingProtocol();

            Assert.IsTrue(ClientProtocol.TryGet(Context(protocol, Operation).RequestContext, out var found, out var operation));
            Assert.AreSame(protocol, found);
            Assert.AreSame(Operation, operation);

            Assert.IsFalse(ClientProtocol.TryGet(Context(null, Operation).RequestContext, out _, out _));
            Assert.IsFalse(ClientProtocol.TryGet(Context(protocol, null).RequestContext, out _, out _));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheMarshallerBuildsTheRequestWithTheProtocol()
        {
            var protocol = new RecordingProtocol();
            var context = Context(protocol, Operation);

            Pipeline(new Marshaller()).InvokeSync(context);

            CollectionAssert.AreEqual(new[] { "Marshall" }, protocol.Calls);
            Assert.AreSame(protocol.LastRequest, context.RequestContext.Request);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheMarshallerBuildsTheRequestWithTheRequestMarshallerWithoutAProtocol()
        {
            var context = Context(null, Operation);
            var marshaller = new RecordingMarshaller();
            ((RequestContext)context.RequestContext).Marshaller = marshaller;

            Pipeline(new Marshaller()).InvokeSync(context);

            Assert.AreSame(marshaller.LastRequest, context.RequestContext.Request);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheMarshallerThrowsWithoutAProtocolOrARequestMarshaller()
        {
            var context = Context(null, Operation);
            var thrown = Assert.ThrowsExactly<AmazonClientException>(() => Pipeline(new Marshaller()).InvokeSync(context));
            StringAssert.Contains(thrown.Message, "ClientConfig.Protocol set to null");
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow(false)]
        [DataRow(true)]
        public void TheUnmarshallerReadsTheResponseWithTheProtocol(bool streaming)
        {
            var protocol = new RecordingProtocol();
            var context = Context(protocol, streaming ? StreamingOperation : Operation);

            Pipeline(new Unmarshaller(false)).InvokeSync(context);

            CollectionAssert.AreEqual(new[] { "Unmarshall" }, protocol.Calls);
            Assert.IsInstanceOfType(context.ResponseContext.Response, typeof(OpResponse));
            // The caller reads a streaming output, so the body stays open.
            Assert.AreEqual(streaming, protocol.LastBody.CanRead);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheUnmarshallerReadsTheResponseWithTheResponseUnmarshallerWithoutAProtocol()
        {
            var context = Context(null, Operation);

            Pipeline(new Unmarshaller(false)).InvokeSync(context);

            Assert.IsInstanceOfType(context.ResponseContext.Response, typeof(PutObjectResponse));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheErrorHandlerThrowsTheExceptionTheProtocolReads()
        {
            var protocol = new RecordingProtocol();
            var context = Context(protocol, Operation);
            var handler = new HttpErrorResponseExceptionHandler(Logger.GetLogger(GetType()));
            var error = new WebResponseData { StatusCode = HttpStatusCode.BadRequest, IsSuccessStatusCode = false };

            var thrown = Assert.ThrowsExactly<AmazonServiceException>(() => handler.Handle(context, new HttpErrorResponseException(error)));

            Assert.AreSame(protocol.Exception, thrown);
            CollectionAssert.AreEqual(new[] { "UnmarshallException" }, protocol.Calls);
        }

        private IExecutionContext Context(ClientProtocol protocol, OperationSchema operation)
        {
            var config = new Amazon.S3.AmazonS3Config { RegionEndpoint = Amazon.RegionEndpoint.USEast1, Protocol = protocol };
            var context = CreateTestContext(null, null, config);
            ((RequestContext)context.RequestContext).Options = new InvokeOptions { OperationSchema = operation };
            return context;
        }

        private static RuntimePipeline Pipeline(IPipelineHandler handler)
        {
            var pipeline = new RuntimePipeline(new MockActionHandler());
            pipeline.AddHandler(handler);
            return pipeline;
        }

        private static IRequest NewRequest(AmazonWebServiceRequest request) => new DefaultRequest(request, "Svc") { Endpoint = new Uri("https://example.com") };

        private sealed class RecordingProtocol : ClientProtocol
        {
            public List<string> Calls { get; } = new List<string>();
            public IRequest LastRequest { get; private set; }
            public System.IO.Stream LastBody { get; private set; }
            public AmazonServiceException Exception { get; } = new AmazonServiceException("from the protocol");

            public override string Id => "test#protocol";

            internal override IRequest Marshall(OperationSchema operation, AmazonWebServiceRequest request)
            {
                Calls.Add("Marshall");
                return LastRequest = NewRequest(request);
            }

            internal override UnmarshallerContext CreateUnmarshallerContext(IWebResponseData response, bool readEntireResponse, System.IO.Stream stream, bool isException, IRequestContext requestContext) =>
                new JsonUnmarshallerContext(stream, readEntireResponse, response, isException, requestContext);

            internal override void Unmarshall(OperationSchema operation, UnmarshallerContext context, IClientConfig config, AmazonWebServiceResponse response)
            {
                Calls.Add("Unmarshall");
                LastBody = ((JsonUnmarshallerContext)context).Stream;
            }

            internal override AmazonServiceException UnmarshallException(OperationSchema operation, UnmarshallerContext context, IClientConfig config, Exception innerException)
            {
                Calls.Add("UnmarshallException");
                return Exception;
            }
        }

        private sealed class RecordingMarshaller : IMarshaller<IRequest, AmazonWebServiceRequest>
        {
            public IRequest LastRequest { get; private set; }

            public IRequest Marshall(AmazonWebServiceRequest input) => LastRequest = NewRequest(input);
        }

        private sealed class OpResponse : AmazonWebServiceResponse, ISerializableStruct
        {
            StructureSchema ISerializableStruct.Schema => Operation.Output;
            void ISerializableStruct.Write(ShapeWriter writer) { }
            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }
    }
}
