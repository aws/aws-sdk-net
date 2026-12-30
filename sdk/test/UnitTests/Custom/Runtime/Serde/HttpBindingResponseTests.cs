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
using System.IO;
using System.Net;
using System.Text;
using AWSSDK_DotNet.UnitTests.TestTools;
using Amazon.Runtime;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Codecs;
using Amazon.Runtime.Serde.Codecs.Json;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Protocols;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The response side of <see cref="RestJson1Protocol"/> on hand-built schemas: the members bound to headers, prefix
    /// headers and the status code, the body members and each payload kind, bodies that aren't an object, and errors with
    /// bound members. The Smithy protocol tests (RestJsonProtocol) run the common cases.
    /// </summary>
    [TestClass]
    public class HttpBindingResponseTests
    {
        private static readonly RestJson1Protocol Protocol = new RestJson1Protocol();
        private static readonly IClientConfig Config = new Amazon.DynamoDBv2.AmazonDynamoDBConfig();

        private static readonly ServiceSchema Service = new ServiceSchema("TestService", "com.example")
        {
            Version = "2020-01-01",
            ServiceName = "Amazon.TestService",
            CreateServiceException = response => new TestServiceException(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode),
        };

        private sealed class TestServiceException : AmazonServiceException
        {
            public TestServiceException(string message, Exception innerException, ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode)
                : base(message, innerException, errorType, errorCode, requestId, statusCode)
            {
            }
        }

        // A response whose members are the generic bag below; the schema decides what is read where.
        private sealed class Output : AmazonWebServiceResponse, ISerializableStruct
        {
            private readonly StructureSchema _schema;

            public Output(StructureSchema schema) { _schema = schema; }

            public Dictionary<string, object> Values { get; } = new Dictionary<string, object>();

            StructureSchema ISerializableStruct.Schema => _schema;
            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader) => Values[_schema.Member(index).Name] = Read(_schema.Member(index), reader);
        }

        private sealed class TestError : AmazonServiceException, ISerializableStruct
        {
            public static readonly ErrorSchema ShapeSchema = new ErrorSchema("TestError", response => new TestError(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode))
            {
                Members =
                [
                    new MemberSchema("Detail", Prelude.String),
                    new MemberSchema("Header", Prelude.String) { Http = new() { Header = "x-detail" } },
                    new MemberSchema("Status", Prelude.Integer) { Http = new() { ResponseCode = true } },
                ],
            };

            public TestError(string message, Exception innerException, ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode)
                : base(message, innerException, errorType, errorCode, requestId, statusCode)
            {
            }

            public Dictionary<string, object> Values { get; } = new Dictionary<string, object>();

            StructureSchema ISerializableStruct.Schema => ShapeSchema;
            void ISerializableStruct.Write(ShapeWriter writer) { }
            void ISerializableStruct.ReadMember(int index, ShapeReader reader) => Values[ShapeSchema.Member(index).Name] = Read(ShapeSchema.Member(index), reader);
        }

        // What the model's ReadMember does for the member's type.
        private static object Read(MemberSchema member, ShapeReader reader)
        {
            switch (member.Target.Type)
            {
                case ShapeType.String: return reader.ReadString(member);
                case ShapeType.Integer: return reader.ReadInteger(member);
                case ShapeType.Document: return reader.ReadDocument(member);
                case ShapeType.Blob: return reader.ReadStream(member);
                case ShapeType.Structure: return reader.ReadStruct<Nested>(member);
                case ShapeType.Map: return reader.ReadMap<string>(member);
                default: throw new NotSupportedException(member.Target.Type.ToString());
            }
        }

        private sealed class Nested : ISerializableStruct
        {
            // Tag carries httpHeader, which only applies to a top-level structure.
            public static readonly StructureSchema ShapeSchema = new StructureSchema("Nested")
            {
                Create = static () => new Nested(),
                Members = [new MemberSchema("A", Prelude.String), new MemberSchema("Tag", Prelude.String) { Http = new() { Header = "x-tag" } }],
            };

            public string A { get; set; }

            public string Tag { get; set; }

            StructureSchema ISerializableStruct.Schema => ShapeSchema;
            void ISerializableStruct.Write(ShapeWriter writer) { }

            void ISerializableStruct.ReadMember(int index, ShapeReader reader)
            {
                if (index == 0)
                    A = reader.ReadString(ShapeSchema.Member(index));
                else
                    Tag = reader.ReadString(ShapeSchema.Member(index));
            }
        }

        private static OperationSchema Operation(StructureSchema output, params ErrorSchema[] errors)
        {
            output = output ?? throw new ArgumentNullException(nameof(output));
            return new OperationSchema("TestOperation")
            {
                Service = Service,
                Input = new StructureSchema("Input"),
                Output = output,
                Http = new HttpTrait("GET", "/x"),
                Errors = errors,
            };
        }

        private static StructureSchema OutputShape(params MemberSchema[] members)
        {
            StructureSchema shape = null;
            shape = new StructureSchema("Output") { Members = members, Create = () => new Output(shape) };
            return shape;
        }

        private static Output Unmarshall(StructureSchema shape, string body, Action<WebResponseData> configure = null, HttpStatusCode status = HttpStatusCode.OK)
        {
            return (Output)UnmarshallStream(shape, new MemoryStream(Encoding.UTF8.GetBytes(body ?? "")), configure, status);
        }

        private static AmazonWebServiceResponse UnmarshallStream(StructureSchema shape, Stream body, Action<WebResponseData> configure = null, HttpStatusCode status = HttpStatusCode.OK)
        {
            var data = new WebResponseData { StatusCode = status, ContentLength = body.CanSeek ? body.Length : -1 };
            configure?.Invoke(data);
            var context = new JsonUnmarshallerContext(body, false, data);
            return Protocol.UnmarshallResponse(Operation(shape), context, Config);
        }

        // Headers, prefix headers and the status code

        [TestMethod]
        public void AHeaderMemberThatIsAbsentIsLeftUnset()
        {
            var shape = OutputShape(
                new MemberSchema("Present", Prelude.String) { Http = new() { Header = "x-present" } },
                new MemberSchema("Absent", Prelude.String) { Http = new() { Header = "x-absent" } });

            var output = Unmarshall(shape, "", data => data.Headers["x-present"] = "p");

            Assert.AreEqual("p", output.Values["Present"]);
            Assert.IsFalse(output.Values.ContainsKey("Absent"));
        }

        [TestMethod]
        public void APrefixHeadersMemberIsLeftUnsetWhenNoHeaderHasThePrefix()
        {
            var shape = OutputShape(
                new MemberSchema("Matching", new MapSchema<string>("Matching", Prelude.String)) { Http = new() { PrefixHeaders = "x-pre-" } },
                new MemberSchema("Other", new MapSchema<string>("Other", Prelude.String)) { Http = new() { PrefixHeaders = "x-none-" } });

            var output = Unmarshall(shape, "", data => data.Headers["x-pre-a"] = "1");

            var matching = (Dictionary<string, string>)output.Values["Matching"];
            Assert.AreEqual(1, matching.Count);
            Assert.AreEqual("1", matching["a"]);
            Assert.IsFalse(output.Values.ContainsKey("Other"));
        }

#if !NETFRAMEWORK
        [TestMethod]
        public void AnHttpClientResponseReadsHeaderAndPrefixHeaderMembersByCaseInsensitiveName()
        {
            var shape = OutputShape(
                new MemberSchema("Present", Prelude.String) { Http = new() { Header = "x-present" } },
                new MemberSchema("Absent", Prelude.String) { Http = new() { Header = "x-absent" } },
                new MemberSchema("Matching", new MapSchema<string>("Matching", Prelude.String)) { Http = new() { PrefixHeaders = "x-pre-" } });
            var message = new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK) { Content = new System.Net.Http.ByteArrayContent(Array.Empty<byte>()) };
            message.Headers.TryAddWithoutValidation("X-Present", "p");
            message.Headers.TryAddWithoutValidation("X-Pre-A", "1");
            var context = new JsonUnmarshallerContext(new MemoryStream(), false, new HttpClientResponseData(message));

            var output = (Output)Protocol.UnmarshallResponse(Operation(shape), context, Config);

            Assert.AreEqual("p", output.Values["Present"]);
            Assert.IsFalse(output.Values.ContainsKey("Absent"));
            var matching = (Dictionary<string, string>)output.Values["Matching"];
            Assert.AreEqual(1, matching.Count);
            Assert.AreEqual("1", matching["A"]);
        }
#endif

        [TestMethod]
        public void ABodyKeyNamedLikeAHeaderMemberLeavesItUnset()
        {
            var shape = OutputShape(
                new MemberSchema("Name", Prelude.String),
                new MemberSchema("Header", Prelude.String) { Http = new() { Header = "x-header" } },
                new MemberSchema("Status", Prelude.Integer) { Http = new() { ResponseCode = true } });

            var output = Unmarshall(shape, """{"Name":"n","Header":"from body","Status":1}""");

            Assert.AreEqual("n", output.Values["Name"]);
            Assert.IsFalse(output.Values.ContainsKey("Header"));
            Assert.AreEqual(200, output.Values["Status"]);
        }

        [TestMethod]
        public void AHeaderMemberOfANestedStructureIsReadFromTheBody()
        {
            var shape = OutputShape(new MemberSchema("Nested", Nested.ShapeSchema));

            var output = Unmarshall(shape, """{"Nested":{"A":"a","Tag":"from body"}}""", data => data.Headers["x-tag"] = "from header");

            Assert.AreEqual("from body", ((Nested)output.Values["Nested"]).Tag);
        }

        [TestMethod]
        public void AHeaderMemberOfAStructurePayloadIsReadFromTheBody()
        {
            var shape = OutputShape(new MemberSchema("Nested", Nested.ShapeSchema) { Http = new() { Payload = true } });

            var output = Unmarshall(shape, """{"A":"a","Tag":"from body"}""", data => data.Headers["x-tag"] = "from header");

            Assert.AreEqual("from body", ((Nested)output.Values["Nested"]).Tag);
        }

        // The body

        [TestMethod]
        [DataRow("")]
        [DataRow("null")]
        [DataRow("1 ")]
        [DataRow("true")]
        [DataRow("{\"Name\":")]
        public void AnEmptyNullScalarOrTruncatedBodyIsAnUnmarshallingExceptionWhenThereAreBodyMembers(string body)
        {
            var shape = OutputShape(new MemberSchema("Name", Prelude.String), new MemberSchema("Foo", Prelude.String) { Http = new() { Header = "x-foo" } });

            Assert.ThrowsExactly<AmazonUnmarshallingException>(() => Unmarshall(shape, body, data => data.Headers["x-foo"] = "h"));
        }

        [TestMethod]
        [DataRow("[1]")]
        [DataRow("\"text\"")]
        public void AnArrayOrStringBodyLeavesTheBodyMembersUnset(string body)
        {
            var shape = OutputShape(new MemberSchema("Name", Prelude.String), new MemberSchema("Foo", Prelude.String) { Http = new() { Header = "x-foo" } });

            var output = Unmarshall(shape, body, data => data.Headers["x-foo"] = "h");

            Assert.AreEqual(1, output.Values.Count);
            Assert.AreEqual("h", output.Values["Foo"]);
        }

        [TestMethod]
        public void AnOutputOfOnlyBoundMembersDoesNotReadTheBody()
        {
            var shape = OutputShape(new MemberSchema("Foo", Prelude.String) { Http = new() { Header = "x-foo" } });

            // Not JSON, and ignored.
            var output = Unmarshall(shape, "<not json", data => data.Headers["x-foo"] = "h");

            Assert.AreEqual("h", output.Values["Foo"]);
        }

        // Payloads

        [TestMethod]
        public void AnEmptyTextPayloadIsAnEmptyString()
        {
            var shape = OutputShape(new MemberSchema("Body", Prelude.String) { MediaType = "text/plain", Http = new() { Payload = true } });

            Assert.AreEqual("", Unmarshall(shape, "").Values["Body"]);
        }

        [TestMethod]
        public void ANullBodyForAStructureOrDocumentPayloadIsAnUnmarshallingException()
        {
            var structure = OutputShape(new MemberSchema("Nested", Nested.ShapeSchema) { Http = new() { Payload = true } });
            var document = OutputShape(new MemberSchema("Doc", Prelude.Document) { Http = new() { Payload = true } });

            Assert.ThrowsExactly<AmazonUnmarshallingException>(() => Unmarshall(structure, "null"));
            Assert.ThrowsExactly<AmazonUnmarshallingException>(() => Unmarshall(document, "null"));
        }

        [TestMethod]
        public void ABlobPayloadIsBufferedAtItsContentLength()
        {
            var shape = OutputShape(new MemberSchema("Blob", Prelude.Blob) { Http = new() { Payload = true } });
            var body = new byte[20000];
            var data = new WebResponseData { ContentLength = body.Length };
            // Keeping the response body makes the context read the stream in chunks, as a network stream is read.
            var context = new JsonUnmarshallerContext(new MemoryStream(body), true, data);

            var output = (Output)Protocol.UnmarshallResponse(Operation(shape), context, Config);

            var blob = (MemoryStream)output.Values["Blob"];
            CollectionAssert.AreEqual(body, blob.ToArray());
            Assert.AreEqual(body.Length, blob.Capacity);
        }

        [TestMethod]
        public void AStreamingBlobPayloadIsTheResponseStreamItself()
        {
            var shape = OutputShape(new MemberSchema("Stream", Prelude.Blob) { Http = new() { Payload = true }, Streaming = new() { IsStreaming = true } });
            var body = new MemoryStream(Encoding.UTF8.GetBytes("streamed"));
            var data = new WebResponseData { ContentLength = body.Length };
            var context = new JsonUnmarshallerContext(body, false, data);

            var output = (Output)Protocol.UnmarshallResponse(Operation(shape), context, Config);

            var stream = (Stream)output.Values["Stream"];
            using (var reader = new StreamReader(stream))
            {
                Assert.AreEqual("streamed", reader.ReadToEnd());
            }
        }

        // Errors

        private static AmazonServiceException UnmarshallError(string body, Action<WebResponseData> configure, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            var data = new WebResponseData { StatusCode = status, ContentLength = body.Length };
            configure?.Invoke(data);
            var context = new JsonUnmarshallerContext(new MemoryStream(Encoding.UTF8.GetBytes(body)), false, data, isException: true);
            var operation = Operation(OutputShape(), TestError.ShapeSchema);
            return Protocol.UnmarshallException(operation, context, Config, null);
        }

        [TestMethod]
        public void AnErrorIsTheExceptionOfItsSchemaWithBodyAndHeaderMembersRead()
        {
            var error = (TestError)UnmarshallError("{\"__type\":\"com.example#TestError\",\"message\":\"boom\",\"Detail\":\"d\"}", data =>
            {
                data.Headers["x-detail"] = "from header";
                data.Headers["x-amzn-RequestId"] = "req-1";
            });

            Assert.AreEqual("boom", error.Message);
            Assert.AreEqual("TestError", error.ErrorCode);
            Assert.AreEqual("req-1", error.RequestId);
            Assert.AreEqual(HttpStatusCode.BadRequest, error.StatusCode);
            Assert.AreEqual("d", error.Values["Detail"]);
            Assert.AreEqual("from header", error.Values["Header"]);
            Assert.AreEqual(400, error.Values["Status"]);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("[1]")]
        [DataRow("\"text\"")]
        public void AnErrorWithAnEmptyArrayOrStringBodyStillGivesItsExceptionWithItsBoundMembers(string body)
        {
            var error = (TestError)UnmarshallError(body, data =>
            {
                data.Headers["x-amzn-ErrorType"] = "TestError";
                data.Headers["x-detail"] = "from header";
            });

            Assert.IsFalse(error.Values.ContainsKey("Detail"));
            Assert.AreEqual("from header", error.Values["Header"]);
            Assert.AreEqual(400, error.Values["Status"]);
        }

        [TestMethod]
        public void AnErrorBodyKeyNamedLikeAHeaderMemberLeavesItUnset()
        {
            var error = (TestError)UnmarshallError("""{"__type":"TestError","Detail":"d","Header":"from body"}""", null);

            Assert.AreEqual("d", error.Values["Detail"]);
            Assert.IsFalse(error.Values.ContainsKey("Header"));
        }
    }
}
