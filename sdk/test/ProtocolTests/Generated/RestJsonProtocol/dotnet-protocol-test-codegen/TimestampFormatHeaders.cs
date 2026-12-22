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
    public class TimestampFormatHeaders
    {
        /// <summary>
        /// Tests how timestamp request headers are serialized
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("RequestTest")]
        [TestCategory("RestJson")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RestJsonTimestampFormatHeadersRequest(bool useGeneratedMarshallers)
        {
            // Arrange
            var request = new TimestampFormatHeadersRequest
            {
                MemberEpochSeconds = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                MemberHttpDate = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                MemberDateTime = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                DefaultFormat = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                TargetEpochSeconds = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                TargetHttpDate = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                TargetDateTime = ProtocolTestConstants.epoch.AddSeconds(1576540098),
            };
            var config = new AmazonRestJsonProtocolConfig
            {
              ServiceURL = MockHttpClientUtils.TestServiceUrl,
              MaxErrorRetry = 0,
            };

            using var client = new AmazonRestJsonProtocolClient(MockHttpClientUtils.TestCredentials, config);
            var mockHttp = MockHttpClientUtils.InjectMockHttp(client, new MockHttpResponse
            {
                ContentType = "application/json",
                Body = Encoding.UTF8.GetBytes("{}"),
            }, useGeneratedMarshallers);

            // Act
            await client.TimestampFormatHeadersAsync(request).ConfigureAwait(false);
            var actualRequest = mockHttp.LastCreatedRequest;

            // Assert
            Assert.AreEqual("POST", actualRequest.Method);
            Assert.AreEqual("/TimestampFormatHeaders", ProtocolTestUtils.GetEncodedResourcePathFromOriginalString(actualRequest.RequestUri));
            Assert.AreEqual("Mon, 16 Dec 2019 23:48:18 GMT".Replace(" ",""), actualRequest.Headers["X-defaultFormat"].Replace(" ",""));
            Assert.AreEqual("2019-12-16T23:48:18Z".Replace(" ",""), actualRequest.Headers["X-memberDateTime"].Replace(" ",""));
            Assert.AreEqual("1576540098".Replace(" ",""), actualRequest.Headers["X-memberEpochSeconds"].Replace(" ",""));
            Assert.AreEqual("Mon, 16 Dec 2019 23:48:18 GMT".Replace(" ",""), actualRequest.Headers["X-memberHttpDate"].Replace(" ",""));
            Assert.AreEqual("2019-12-16T23:48:18Z".Replace(" ",""), actualRequest.Headers["X-targetDateTime"].Replace(" ",""));
            Assert.AreEqual("1576540098".Replace(" ",""), actualRequest.Headers["X-targetEpochSeconds"].Replace(" ",""));
            Assert.AreEqual("Mon, 16 Dec 2019 23:48:18 GMT".Replace(" ",""), actualRequest.Headers["X-targetHttpDate"].Replace(" ",""));
        }

        /// <summary>
        /// Tests how timestamp response headers are serialized
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("ResponseTest")]
        [TestCategory("RestJson")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RestJsonTimestampFormatHeadersResponse(bool useGeneratedMarshallers)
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
                StatusCode = (HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 200),
                Body = Encoding.ASCII.GetBytes(""),
            };
            mockResponse.Headers["X-defaultFormat"] = "Mon, 16 Dec 2019 23:48:18 GMT";
            mockResponse.Headers["X-memberDateTime"] = "2019-12-16T23:48:18Z";
            mockResponse.Headers["X-memberEpochSeconds"] = "1576540098";
            mockResponse.Headers["X-memberHttpDate"] = "Mon, 16 Dec 2019 23:48:18 GMT";
            mockResponse.Headers["X-targetDateTime"] = "2019-12-16T23:48:18Z";
            mockResponse.Headers["X-targetEpochSeconds"] = "1576540098";
            mockResponse.Headers["X-targetHttpDate"] = "Mon, 16 Dec 2019 23:48:18 GMT";
            MockHttpClientUtils.InjectMockHttp(client, mockResponse, useGeneratedMarshallers);

            // Act
            var actualResponse = await client.TimestampFormatHeadersAsync(new TimestampFormatHeadersRequest()).ConfigureAwait(false);
            var expectedResponse = new TimestampFormatHeadersResponse
            {
                MemberEpochSeconds = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                MemberHttpDate = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                MemberDateTime = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                DefaultFormat = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                TargetEpochSeconds = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                TargetHttpDate = ProtocolTestConstants.epoch.AddSeconds(1576540098),
                TargetDateTime = ProtocolTestConstants.epoch.AddSeconds(1576540098),
            };

            // Assert
            Comparer.CompareObjects<TimestampFormatHeadersResponse>(expectedResponse,actualResponse);
            Assert.AreEqual((HttpStatusCode)Enum.ToObject(typeof(HttpStatusCode), 200), actualResponse.HttpStatusCode);
        }

    }
}
