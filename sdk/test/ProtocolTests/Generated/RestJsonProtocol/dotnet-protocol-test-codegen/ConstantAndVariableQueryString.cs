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
using System.Text;
using System.Threading.Tasks;

namespace AWSSDK.ProtocolTests.RestJson
{
    [TestClass]
    public class ConstantAndVariableQueryString
    {
        /// <summary>
        /// Mixes constant and variable query string parameters
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("RequestTest")]
        [TestCategory("RestJson")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RestJsonConstantAndVariableQueryStringMissingOneValueRequest(bool useGeneratedMarshallers)
        {
            // Arrange
            var request = new ConstantAndVariableQueryStringRequest
            {
                Baz = "bam",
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
            await client.ConstantAndVariableQueryStringAsync(request).ConfigureAwait(false);
            var actualRequest = mockHttp.LastCreatedRequest;

            // Assert
            Assert.AreEqual("GET", actualRequest.Method);
            Assert.AreEqual("/ConstantAndVariableQueryString", ProtocolTestUtils.GetEncodedResourcePathFromOriginalString(actualRequest.RequestUri));
            var actualQuerySegments = ProtocolTestUtils.GetQuerySegmentsFromOriginalString(actualRequest.RequestUri);
            Assert.IsTrue(actualQuerySegments.Contains("foo=bar"));
            Assert.IsTrue(actualQuerySegments.Contains("baz=bam"));
            Assert.IsFalse(actualQuerySegments.Contains("maybeSet"));
        }

        /// <summary>
        /// Mixes constant and variable query string parameters
        /// </summary>
        [TestMethod]
        [TestCategory("ProtocolTest")]
        [TestCategory("RequestTest")]
        [TestCategory("RestJson")]
        [DataRow(false)]
        [DataRow(true)]
        public async Task RestJsonConstantAndVariableQueryStringAllValuesRequest(bool useGeneratedMarshallers)
        {
            // Arrange
            var request = new ConstantAndVariableQueryStringRequest
            {
                Baz = "bam",
                MaybeSet = "yes",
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
            await client.ConstantAndVariableQueryStringAsync(request).ConfigureAwait(false);
            var actualRequest = mockHttp.LastCreatedRequest;

            // Assert
            Assert.AreEqual("GET", actualRequest.Method);
            Assert.AreEqual("/ConstantAndVariableQueryString", ProtocolTestUtils.GetEncodedResourcePathFromOriginalString(actualRequest.RequestUri));
            var actualQuerySegments = ProtocolTestUtils.GetQuerySegmentsFromOriginalString(actualRequest.RequestUri);
            Assert.IsTrue(actualQuerySegments.Contains("foo=bar"));
            Assert.IsTrue(actualQuerySegments.Contains("baz=bam"));
            Assert.IsTrue(actualQuerySegments.Contains("maybeSet=yes"));
        }

    }
}
