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
using Amazon.RestJsonProtocol;
using Amazon.RestJsonProtocol.Model;
using Amazon.RestJsonProtocol.Model.Internal.MarshallTransformations;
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

namespace AWSSDK.ProtocolTests.RestJson
{
    [TestClass]
    public class HttpResponseCode
    {
        /// <summary>
        /// Binds the http response code to an output structure. Note that
        /// even though all members are bound outside of the payload, an
        /// empty JSON object is serialized in the response. However, clients
        /// should be able to handle an empty JSON object or an empty payload
        /// without failing to deserialize a response.
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("ResponseTest")]
        [TestCategory("RestJson")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RestJsonHttpResponseCodeResponse(bool useGeneratedMarshallers)
        {
            // Arrange
            var config = new AmazonRestJsonProtocolConfig
            {
              ServiceURL = MockHttpClientUtils.TestServiceUrl,
              MaxErrorRetry = 0,
            };

            using var client = new AmazonRestJsonProtocolClient(MockHttpClientUtils.TestCredentials, config);
            var mockResponse = new MockHttpResponse
            {
                StatusCode = (HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 201),
                Body = Encoding.ASCII.GetBytes("{}"),
            };
            mockResponse.Headers["Content-Type"] = "application/json";
            MockHttpClientUtils.InjectMockHttp(client, mockResponse, useGeneratedMarshallers);

            // Act
            var actualResponse = await client.HttpResponseCodeAsync(new HttpResponseCodeRequest()).ConfigureAwait(false);
            var expectedResponse = new HttpResponseCodeResponse
            {
                Status = 201,
            };

            // Assert
            Comparer.CompareObjects<HttpResponseCodeResponse>(expectedResponse,actualResponse);
            Assert.AreEqual((HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 201), actualResponse.HttpStatusCode);
        }

        /// <summary>
        /// This test ensures that clients gracefully handle cases where the
        /// service responds with no payload rather than an empty JSON
        /// object.
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("ResponseTest")]
        [TestCategory("RestJson")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RestJsonHttpResponseCodeWithNoPayloadResponse(bool useGeneratedMarshallers)
        {
            // Arrange
            var config = new AmazonRestJsonProtocolConfig
            {
              ServiceURL = MockHttpClientUtils.TestServiceUrl,
              MaxErrorRetry = 0,
            };

            using var client = new AmazonRestJsonProtocolClient(MockHttpClientUtils.TestCredentials, config);
            var mockResponse = new MockHttpResponse
            {
                StatusCode = (HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 201),
                Body = Encoding.ASCII.GetBytes(""),
            };
            MockHttpClientUtils.InjectMockHttp(client, mockResponse, useGeneratedMarshallers);

            // Act
            var actualResponse = await client.HttpResponseCodeAsync(new HttpResponseCodeRequest()).ConfigureAwait(false);
            var expectedResponse = new HttpResponseCodeResponse
            {
                Status = 201,
            };

            // Assert
            Comparer.CompareObjects<HttpResponseCodeResponse>(expectedResponse,actualResponse);
            Assert.AreEqual((HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 201), actualResponse.HttpStatusCode);
        }

    }
}
