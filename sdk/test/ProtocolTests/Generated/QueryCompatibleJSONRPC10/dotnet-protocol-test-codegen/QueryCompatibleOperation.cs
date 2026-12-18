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

/*
 * Do not modify this file. This file is generated.
 */
using AWSSDK.ProtocolTests;
using AWSSDK.ProtocolTests.Utils;
using AWSSDK_DotNet.UnitTests.TestTools;
using Amazon.QueryCompatibleJSONRPC10;
using Amazon.QueryCompatibleJSONRPC10.Model;
using Amazon.QueryCompatibleJSONRPC10.Model.Internal.MarshallTransformations;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AWSSDK.ProtocolTests.QueryCompatibleJsonRpc10
{
    [TestClass]
    public class QueryCompatibleOperation
    {
        /// <summary>
        /// Clients for query-compatible services MUST send the
        /// x-amzn-query-mode header.
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("RequestTest")]
        [TestCategory("QueryCompatibleJsonRpc10")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task QueryCompatibleAwsJson10CborSendsQueryModeHeaderRequest(bool useGeneratedMarshallers)
        {
            // Arrange
            var request = new QueryCompatibleOperationRequest
            {
            };
            var config = new AmazonQueryCompatibleJSONRPC10Config
            {
              ServiceURL = MockHttpClientUtils.TestServiceUrl,
              MaxErrorRetry = 0,
            };

            using var client = new AmazonQueryCompatibleJSONRPC10Client(MockHttpClientUtils.TestCredentials, config);
            var mockHttp = MockHttpClientUtils.InjectMockHttp(client, new MockHttpResponse
            {
                ContentType = "application/json",
                Body = Encoding.UTF8.GetBytes("{}"),
            }, useGeneratedMarshallers);

            // Act
            await client.QueryCompatibleOperationAsync(request).ConfigureAwait(false);
            var actualRequest = mockHttp.LastCreatedRequest;

            // Assert
            var expectedBody = "{}";
            JsonProtocolUtils.AssertBody(actualRequest.Body, expectedBody);
            Assert.AreEqual("POST", actualRequest.Method);
            Assert.AreEqual("/", ProtocolTestUtils.GetEncodedResourcePathFromOriginalString(actualRequest.RequestUri));
            Assert.AreEqual("application/x-amz-json-1.0".Replace(" ",""), actualRequest.Headers["Content-Type"].Replace(" ",""));
            Assert.AreEqual("QueryCompatibleJsonRpc10.QueryCompatibleOperation".Replace(" ",""), actualRequest.Headers["X-Amz-Target"].Replace(" ",""));
            Assert.AreEqual("true".Replace(" ",""), actualRequest.Headers["x-amzn-query-mode"].Replace(" ",""));
        }

        /// <summary>
        /// Parses simple errors with no query error code
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("ErrorTest")]
        [TestCategory("QueryCompatibleJsonRpc10")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task QueryCompatibleAwsJson10NoCustomCodeErrorErrorResponse(bool useGeneratedMarshallers)
        {
            // Arrange
            var config = new AmazonQueryCompatibleJSONRPC10Config
            {
              ServiceURL = MockHttpClientUtils.TestServiceUrl,
              MaxErrorRetry = 0,
            };

            using var client = new AmazonQueryCompatibleJSONRPC10Client(MockHttpClientUtils.TestCredentials, config);
            var mockResponse = new MockHttpResponse
            {
                StatusCode = (HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 400),
                Body = Encoding.ASCII.GetBytes("{\n    \"__type\": \"aws.protocoltests.json10#NoCustomCodeError\",\n    \"message\": \"Hi\"\n}"),
            };
            mockResponse.Headers["Content-Type"] = "application/x-amz-json-1.0";
            MockHttpClientUtils.InjectMockHttp(client, mockResponse, useGeneratedMarshallers);

            // Act
            var errorResponse = await Assert.ThrowsExactlyAsync<NoCustomCodeErrorException>(() => client.QueryCompatibleOperationAsync(new QueryCompatibleOperationRequest())).ConfigureAwait(false);

            // Assert
            Assert.AreEqual((HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 400), errorResponse.StatusCode);
        }

    }
}
