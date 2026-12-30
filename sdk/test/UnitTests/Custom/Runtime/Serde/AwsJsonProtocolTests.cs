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
using System.Net;
using System.Text;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Protocols;
using Amazon.Util;
using AWSSDK_DotNet.UnitTests.TestTools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// What the Smithy protocol tests (JSONRPC10, JsonProtocol, QueryCompatibleJSONRPC10) don't run through the awsJson
    /// protocols: the API version header, HTTP/2, checksums and unsigned payloads, an invalid host label, the awsQuery error
    /// header, a malformed response body, and an output without members. The requests, responses and errors they do run
    /// aren't repeated here.
    /// </summary>
    [TestClass]
    public class AwsJsonProtocolTests
    {
        private static readonly AwsJson10Protocol Protocol = new AwsJson10Protocol();
        private static readonly IClientConfig Config = new Amazon.DynamoDBv2.AmazonDynamoDBConfig();

        private static readonly ServiceSchema Service = new ServiceSchema("Things_20200101", "com.example")
        {
            ServiceName = "Amazon.Things",
            Version = "2020-01-01",
            CreateServiceException = response => new ThingException(response),
        };

        private static readonly ErrorSchema NotFound = new ErrorSchema("ThingNotFound", response => new ThingNotFound(response));

        private static readonly ErrorSchema Busy = new ErrorSchema("ThingBusy", response => new ThingBusy(response))
        {
            Members = [new MemberSchema("Reason", Prelude.String)],
        };

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheRequestCarriesTheServicesApiVersionAndName()
        {
            using (var request = Protocol.Marshall(Operation(), new PutThingRequest()))
            {
                Assert.AreEqual("2020-01-01", request.Headers["x-amz-api-version"]);
                Assert.AreEqual("Amazon.Things", request.ServiceName);
            }
        }

#if NET8_0_OR_GREATER
        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnOperationPinnedToHttp2SendsTheRequestOverHttp2()
        {
            using (var pinned = Protocol.Marshall(Operation(requiresHttp2: true), new PutThingRequest()))
            using (var unpinned = Protocol.Marshall(Operation(), new PutThingRequest()))
            {
                Assert.AreEqual(HttpVersion.Version20, pinned.HttpProtocolVersion);
                Assert.AreNotEqual(HttpVersion.Version20, unpinned.HttpProtocolVersion);
            }
        }
#endif

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnUnsignedPayloadOperationDisablesPayloadSigning()
        {
            using (var signed = Protocol.Marshall(Operation(), new PutThingRequest()))
            using (var unsigned = Protocol.Marshall(Operation(unsignedPayload: true), new PutThingRequest()))
            {
                Assert.IsFalse(signed.DisablePayloadSigning ?? false);
                Assert.IsTrue(unsigned.DisablePayloadSigning);
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnOperationThatRequiresAChecksumAsksForMd5()
        {
            using (var request = Protocol.Marshall(Operation(httpChecksumRequired: true), new PutThingRequest()))
            {
                Assert.IsTrue(request.ChecksumData.IsMD5Checksum);
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ARequiredChecksumWithoutAnAlgorithmMemberAsksForTheDefaultChecksum()
        {
            var operation = Operation(httpChecksum: new HttpChecksumTrait { RequestChecksumRequired = true });

            using (var request = Protocol.Marshall(operation, new PutThingRequest()))
            {
                Assert.IsFalse(request.ChecksumData.IsMD5Checksum);
                Assert.IsTrue(request.ChecksumData.IsRequestChecksumRequired);
                Assert.IsNull(request.ChecksumData.SelectedChecksum);
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheChecksumAlgorithmComesFromItsInputMemberAndIsNotReplacedByMd5()
        {
            var operation = Operation(httpChecksumRequired: true, httpChecksum: new HttpChecksumTrait { RequestAlgorithmMember = PutThingRequest.ChecksumAlgorithmMember });

            using (var request = Protocol.Marshall(operation, new PutThingRequest { ChecksumAlgorithm = "CRC32" }))
            {
                Assert.AreEqual("CRC32", request.ChecksumData.SelectedChecksum);
                Assert.AreEqual("x-amz-sdk-checksum-algorithm", request.ChecksumData.HeaderName);
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AHostLabelThatIsNotAValidDnsLabelThrowsTheServiceException()
        {
            var operation = Operation(hostPrefix: new HostPrefixTrait(["", ".things."], [0]));

            var e = Assert.ThrowsExactly<ThingException>(() => Protocol.Marshall(operation, new PutThingRequest { Name = "not valid!" }));

            StringAssert.Contains(e.Message, "Name can only contain alphanumeric characters and dashes");
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void HostLabelsAreFilledInTemplateOrderAndValidatedInMemberOrder()
        {
            // {ChecksumAlgorithm}-{Name}. names the members in the opposite order to the input's.
            var operation = Operation(hostPrefix: new HostPrefixTrait(["", "-", "."], [1, 0]));

            using (var request = Protocol.Marshall(operation, new PutThingRequest { Name = "a", ChecksumAlgorithm = "b" }))
            {
                Assert.AreEqual("b-a.", request.HostPrefix);
            }

            var e = Assert.ThrowsExactly<ThingException>(() => Protocol.Marshall(operation, new PutThingRequest { Name = "not valid", ChecksumAlgorithm = "also not valid" }));
            StringAssert.StartsWith(e.Message, "Name can only contain");
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ARequestThatDoesNotExposeTheTraitMemberValuesItsOperationReadsThrows()
        {
            var operation = Operation(hostPrefix: new HostPrefixTrait(["", "."], [0]));

            Assert.ThrowsExactly<AmazonClientException>(() => Protocol.Marshall(operation, new PutThingRequestWithoutTraitMemberValues()));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AHostPrefixWithoutLabelsNeedsNoTraitMemberValues()
        {
            var operation = Operation(hostPrefix: new HostPrefixTrait(["data."], []));

            using (var request = Protocol.Marshall(operation, new PutThingRequestWithoutTraitMemberValues()))
            {
                Assert.AreEqual("data.", request.HostPrefix);
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ARequestWithoutASchemaThrows()
        {
            Assert.ThrowsExactly<AmazonClientException>(() => Protocol.Marshall(Operation(), new NoSchemaRequest()));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnInputWithoutMembersSendsAnEmptyObjectInItsOwnByteArray()
        {
            var operation = new OperationSchema("Healthcheck") { Service = Service, Input = EmptyRequest.ShapeSchema };

            using (var first = Protocol.Marshall(operation, new EmptyRequest()))
            using (var second = Protocol.Marshall(operation, new EmptyRequest()))
            {
                CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("{}"), first.Content);
                Assert.AreNotSame(first.Content, second.Content);
            }
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnOutputWithoutMembersDoesNotReadTheBody()
        {
            var operation = Operation(output: EmptyResponse.ShapeSchema);

            var response = Protocol.UnmarshallResponse(operation, Context("not json"), Config);

            Assert.IsInstanceOfType(response, typeof(EmptyResponse));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AMalformedResponseBodyThrowsAnUnmarshallingException()
        {
            var e = Assert.ThrowsExactly<AmazonUnmarshallingException>(() => Protocol.UnmarshallResponse(Operation(), Context("""{"Id":"""), Config));

            Assert.AreEqual("request-1", e.RequestId);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void TheResponseBodyIsReadToTheClientsJsonMaxDepth()
        {
            var config = new Amazon.DynamoDBv2.AmazonDynamoDBConfig { JsonMaxDepth = 2 };

            Assert.ThrowsExactly<AmazonUnmarshallingException>(() => Protocol.UnmarshallResponse(Operation(), Context("""{"Unknown":{"a":{}}}"""), config));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("")]
        [DataRow("null")]
        [DataRow("1")]
        [DataRow("true")]
        public void AResponseBodyThatIsNotAnObjectArrayOrStringThrowsAnUnmarshallingException(string body)
        {
            Assert.ThrowsExactly<AmazonUnmarshallingException>(() => Protocol.UnmarshallResponse(Operation(), Context(body), Config));
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("[1]")]
        [DataRow("\"text\"")]
        public void AResponseBodyThatIsAnArrayOrStringReadsAsAnEmptyResponse(string body)
        {
            var response = Protocol.UnmarshallResponse(Operation(), Context(body), Config);

            Assert.IsInstanceOfType<PutThingResponse>(response);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnAwsQueryCompatibleErrorTakesItsCodeAndTypeFromTheQueryErrorHeader()
        {
            var service = new ServiceSchema("Things_20200101", "com.example")
            {
                CreateServiceException = response => new ThingException(response),
                AwsQueryCompatible = true,
            };
            var operation = Operation(service, errors: [NotFound]);
            var context = ErrorContext("""{"__type":"ThingNotFound","message":"gone"}""", queryError: "Custom.Code;Sender");

            var exception = Protocol.UnmarshallException(operation, context, Config, null);

            // The error class is chosen by the code in the body; the header then replaces the exception's code and type.
            Assert.IsInstanceOfType<ThingNotFound>(exception);
            Assert.AreEqual("Custom.Code", exception.ErrorCode);
            Assert.AreEqual(ErrorType.Sender, exception.ErrorType);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("[1]")]
        [DataRow("\"text\"")]
        [DataRow("")]
        public void AnErrorBodyThatIsNotAnObjectStillGivesTheModeledException(string body)
        {
            var operation = Operation(errors: [Busy]);
            var context = ErrorContext(body, errorType: "ThingBusy");

            var exception = Protocol.UnmarshallException(operation, context, Config, null);

            Assert.IsInstanceOfType<ThingBusy>(exception);
            Assert.IsNull(((ThingBusy)exception).Reason);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AnErrorReadsItsModeledMembersFromTheBody()
        {
            var operation = Operation(errors: [Busy]);
            var context = ErrorContext("""{"Reason":"queue full"}""", errorType: "ThingBusy");

            var exception = Protocol.UnmarshallException(operation, context, Config, null);

            Assert.AreEqual("queue full", ((ThingBusy)exception).Reason);
        }

        private static OperationSchema Operation(ServiceSchema service = null, bool unsignedPayload = false, HostPrefixTrait hostPrefix = null, bool httpChecksumRequired = false, HttpChecksumTrait httpChecksum = null, StructureSchema output = null, bool requiresHttp2 = false, ErrorSchema[] errors = null) =>
            new OperationSchema("PutThing")
            {
                Service = service ?? Service,
                Input = PutThingRequest.ShapeSchema,
                Output = output ?? PutThingResponse.ShapeSchema,
                HostPrefix = hostPrefix,
                UnsignedPayload = unsignedPayload,
                HttpChecksumRequired = httpChecksumRequired,
                HttpChecksum = httpChecksum,
                RequiresHttp2 = requiresHttp2,
                Errors = errors ?? [],
            };

        private static JsonUnmarshallerContext Context(string body) =>
            new JsonUnmarshallerContext(AWSSDK_DotNet.UnitTests.Utils.CreateStreamFromString(body), false, Response(body, HttpStatusCode.OK));

        // A context as the error handler creates one: the whole body kept, marked as an exception.
        private static JsonUnmarshallerContext ErrorContext(string body, string queryError = null, string errorType = null)
        {
            var response = Response(body, HttpStatusCode.BadRequest);
            if (queryError != null)
            {
                response.Headers.Add(HeaderKeys.XAmzQueryError, queryError);
            }
            if (errorType != null)
            {
                response.Headers.Add(HeaderKeys.XAmzErrorType, errorType);
            }
            return new JsonUnmarshallerContext(AWSSDK_DotNet.UnitTests.Utils.CreateStreamFromString(body), true, response, true);
        }

        private static WebResponseData Response(string body, HttpStatusCode status)
        {
            var response = new WebResponseData { StatusCode = status };
            response.Headers.Add(HeaderKeys.RequestIdHeader, "request-1");
            response.Headers.Add("Content-Length", Encoding.UTF8.GetByteCount(body).ToString());
            return response;
        }

        private class ThingException : AmazonServiceException
        {
            public ThingException(ErrorResponse response)
                : base(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode)
            {
            }
        }

        private sealed class ThingNotFound : ThingException
        {
            public ThingNotFound(ErrorResponse response) : base(response) { }
        }

        private sealed class ThingBusy : ThingException, ISerializableStruct
        {
            public ThingBusy(ErrorResponse response) : base(response) { }

            public string Reason { get; private set; }

            StructureSchema ISerializableStruct.Schema => Busy;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0) Reason = reader.ReadString(Busy.Member(0));
            }
        }

        private sealed class PutThingRequest : AmazonWebServiceRequest, ISerializableStruct, ITraitMemberValues
        {
            internal static readonly MemberSchema ChecksumAlgorithmMember = new MemberSchema("ChecksumAlgorithm", Prelude.String) { Http = new() { Header = "x-amz-sdk-checksum-algorithm" } };

            internal static readonly StructureSchema ShapeSchema = new StructureSchema("PutThingInput")
            {
                Create = static () => new PutThingRequest(),
                Members = [new MemberSchema("Name", Prelude.String) { Http = new() { HostLabel = true } }, ChecksumAlgorithmMember],
            };

            public string Name { get; set; }
            public string ChecksumAlgorithm { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer)
            {
                if (Name != null) writer.WriteString(ShapeSchema.Member(0), Name);
                if (ChecksumAlgorithm != null) writer.WriteString(ShapeSchema.Member(1), ChecksumAlgorithm);
            }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }

            string ITraitMemberValues.GetTraitMemberValue(int index) => index == 0 ? Name : index == 1 ? ChecksumAlgorithm : null;
        }

        // The input schema of PutThing, without the member values its host prefix reads.
        private sealed class PutThingRequestWithoutTraitMemberValues : AmazonWebServiceRequest, ISerializableStruct
        {
            StructureSchema ISerializableStruct.Schema => PutThingRequest.ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        private sealed class PutThingResponse : AmazonWebServiceResponse, ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("PutThingOutput")
            {
                Create = static () => new PutThingResponse(),
                Members = [new MemberSchema("Id", Prelude.String)],
            };

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        private sealed class EmptyRequest : AmazonWebServiceRequest, ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("EmptyInput");

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        private sealed class EmptyResponse : AmazonWebServiceResponse, ISerializableStruct
        {
            internal static readonly StructureSchema ShapeSchema = new StructureSchema("EmptyOutput") { Create = static () => new EmptyResponse() };

            StructureSchema ISerializableStruct.Schema => ShapeSchema;

            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        private sealed class NoSchemaRequest : AmazonWebServiceRequest { }
    }
}
