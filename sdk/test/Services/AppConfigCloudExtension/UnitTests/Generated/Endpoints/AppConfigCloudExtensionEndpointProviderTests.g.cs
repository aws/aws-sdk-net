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
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Amazon.Runtime;
using Amazon.AppConfigCloudExtension.Endpoints;
using Amazon.AppConfigCloudExtension.Internal;

namespace AWSSDK_DotNet.UnitTests.Endpoints
{
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Endpoints")]
    [TestCategory("AppConfigCloudExtension")]
    public partial class AppConfigCloudExtensionEndpointsTests
    {
        [TestMethod]
        [Description("Defaults to the local runtime on its default port")]
        public void Defaults_to_the_local_runtime_on_its_default_port_Test()
        {
            var parameters = new AppConfigCloudExtensionEndpointParameters();
            var endpoint = new AmazonAppConfigCloudExtensionEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("http://localhost:5333/appconfig", endpoint.URL);
        }

        [TestMethod]
        [Description("Uses the endpoint the caller set")]
        public void Uses_the_endpoint_the_caller_set_Test()
        {
            var parameters = new AppConfigCloudExtensionEndpointParameters();
            parameters["Endpoint"] = "http://localhost:6000/appconfig-dev";
            var endpoint = new AmazonAppConfigCloudExtensionEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("http://localhost:6000/appconfig-dev", endpoint.URL);
        }
    }
}
