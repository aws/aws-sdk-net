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
using Amazon.KiroAdmin.Endpoints;
using Amazon.KiroAdmin.Internal;

namespace AWSSDK_DotNet.UnitTests.Endpoints
{
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Endpoints")]
    [TestCategory("KiroAdmin")]
    public partial class KiroAdminEndpointsTests
    {
        [TestMethod]
        [Description("us-east-1 resolves to the regional endpoint")]
        public void Useast1_resolves_to_the_regional_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-east-1";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://management.us-east-1.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("eu-central-1 resolves to the regional endpoint")]
        public void Eucentral1_resolves_to_the_regional_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "eu-central-1";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://management.eu-central-1.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("UseDualStack false keeps the regional endpoint")]
        public void UseDualStack_false_keeps_the_regional_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://management.us-east-1.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("us-east-1 with UseDualStack resolves to the dual-stack endpoint")]
        public void Useast1_with_UseDualStack_resolves_to_the_dualstack_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://dualstack.management.us-east-1.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("eu-central-1 with UseDualStack resolves to the dual-stack endpoint")]
        public void Eucentral1_with_UseDualStack_resolves_to_the_dualstack_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "eu-central-1";
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://dualstack.management.eu-central-1.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("us-west-2 with UseDualStack is an error")]
        public void Uswest2_with_UseDualStack_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseDualStack"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"DualStack is enabled but is not supported in this Region", exception.Message);
        }

        [TestMethod]
        [Description("us-gov-west-1 with UseDualStack is an error")]
        public void Usgovwest1_with_UseDualStack_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseDualStack"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"DualStack is enabled but is not supported in this Region", exception.Message);
        }

        [TestMethod]
        [Description("us-west-2 without UseDualStack resolves to the regional endpoint")]
        public void Uswest2_without_UseDualStack_resolves_to_the_regional_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://management.us-west-2.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("An explicit endpoint with UseDualStack is an error")]
        public void An_explicit_endpoint_with_UseDualStack_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseDualStack"] = true;
            parameters["Endpoint"] = "https://example.com";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Dualstack and custom endpoint are not supported", exception.Message);
        }

        [TestMethod]
        [Description("An explicit endpoint without a Region is used as given")]
        public void An_explicit_endpoint_without_a_Region_is_used_as_given_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("An explicit endpoint with UseDualStack false is used as given")]
        public void An_explicit_endpoint_with_UseDualStack_false_is_used_as_given_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseDualStack"] = false;
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("UseDualStack false without a Region is an error")]
        public void UseDualStack_false_without_a_Region_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["UseDualStack"] = false;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Missing Region", exception.Message);
        }

        [TestMethod]
        [Description("UseDualStack without a Region is an error")]
        public void UseDualStack_without_a_Region_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["UseDualStack"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Missing Region", exception.Message);
        }

        [TestMethod]
        [Description("An explicit endpoint overrides the Region")]
        public void An_explicit_endpoint_overrides_the_Region_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("eusc-de-east-1 is an error because Kiro is not available in the European Sovereign Cloud")]
        public void Euscdeeast1_is_an_error_because_Kiro_is_not_available_in_the_European_Sovereign_Cloud_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Kiro Admin is not available in the aws-eusc partition", exception.Message);
        }

        [TestMethod]
        [Description("eusc-de-east-1 with UseDualStack is an error because Kiro is not available in the European Sovereign Cloud")]
        public void Euscdeeast1_with_UseDualStack_is_an_error_because_Kiro_is_not_available_in_the_European_Sovereign_Cloud_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            parameters["UseDualStack"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Kiro Admin is not available in the aws-eusc partition", exception.Message);
        }

        [TestMethod]
        [Description("An explicit endpoint is used as given in the aws-eusc partition")]
        public void An_explicit_endpoint_is_used_as_given_in_the_awseusc_partition_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("An explicit endpoint with UseDualStack in the aws-eusc partition is an error")]
        public void An_explicit_endpoint_with_UseDualStack_in_the_awseusc_partition_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            parameters["UseDualStack"] = true;
            parameters["Endpoint"] = "https://example.com";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Dualstack and custom endpoint are not supported", exception.Message);
        }

        [TestMethod]
        [Description("us-gov-west-1 resolves to the regional endpoint")]
        public void Usgovwest1_resolves_to_the_regional_endpoint_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            var endpoint = new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://management.us-gov-west-1.kiro.dev", endpoint.URL);
        }

        [TestMethod]
        [Description("Missing Region and endpoint is an error")]
        public void Missing_Region_and_endpoint_is_an_error_Test()
        {
            var parameters = new KiroAdminEndpointParameters();
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonKiroAdminEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Missing Region", exception.Message);
        }
    }
}
