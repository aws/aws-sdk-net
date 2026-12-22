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

using AWSSDK.ProtocolTests.Utils;
using Amazon.JSONRPC10;
using Amazon.JsonProtocol;
using Amazon.QueryCompatibleJSONRPC10;
using Amazon.RestJsonProtocol;
using Amazon.Runtime;
using Amazon.Runtime.Serde.Protocols;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.ProtocolTests
{
    /// <summary>
    /// The services listed for schema serde default to their schema protocol, and the generated protocol tests that
    /// pass <c>useGeneratedMarshallers</c> clear it.
    /// </summary>
    [TestClass]
    public class SerdeModeTests
    {
        [TestMethod]
        [TestCategory("ProtocolTest")]
        public void ClientsOfListedServicesDefaultToTheirSchemaProtocol()
        {
            AssertProtocol<AwsJson10Protocol>(new AmazonJSONRPC10Client(MockHttpClientUtils.TestCredentials, new AmazonJSONRPC10Config { ServiceURL = MockHttpClientUtils.TestServiceUrl }));
            AssertProtocol<AwsJson11Protocol>(new AmazonJsonProtocolClient(MockHttpClientUtils.TestCredentials, new AmazonJsonProtocolConfig { ServiceURL = MockHttpClientUtils.TestServiceUrl }));
            AssertProtocol<AwsJson10Protocol>(new AmazonQueryCompatibleJSONRPC10Client(MockHttpClientUtils.TestCredentials, new AmazonQueryCompatibleJSONRPC10Config { ServiceURL = MockHttpClientUtils.TestServiceUrl }));
            AssertProtocol<RestJson1Protocol>(new AmazonRestJsonProtocolClient(MockHttpClientUtils.TestCredentials, new AmazonRestJsonProtocolConfig { ServiceURL = MockHttpClientUtils.TestServiceUrl }));
        }

        [TestMethod]
        [TestCategory("ProtocolTest")]
        public void UsingTheGeneratedMarshallersClearsTheProtocol()
        {
            using (var client = new AmazonJSONRPC10Client(MockHttpClientUtils.TestCredentials, new AmazonJSONRPC10Config { ServiceURL = MockHttpClientUtils.TestServiceUrl }))
            {
                MockHttpClientUtils.InjectMockHttp(client, new MockHttpResponse(), useGeneratedMarshallers: true);

                Assert.IsNull(client.Config.Protocol);
            }
        }

        private static void AssertProtocol<TProtocol>(AmazonServiceClient client) where TProtocol : ClientProtocol
        {
            using (client)
            {
                Assert.IsInstanceOfType(client.Config.Protocol, typeof(TProtocol));
            }
        }
    }
}
