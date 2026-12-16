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
using Amazon.CertificateManager.Endpoints;
using Amazon.CertificateManager.Internal;

namespace AWSSDK_DotNet.UnitTests.Endpoints
{
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Endpoints")]
    [TestCategory("CertificateManager")]
    public partial class CertificateManagerEndpointsTests
    {
        [TestMethod]
        [Description("For region af-south-1 with FIPS disabled and DualStack disabled")]
        public void For_region_afsouth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "af-south-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.af-south-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_apeast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-northeast-1 with FIPS disabled and DualStack disabled")]
        public void For_region_apnortheast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-northeast-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-northeast-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-northeast-2 with FIPS disabled and DualStack disabled")]
        public void For_region_apnortheast2_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-northeast-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-northeast-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-northeast-3 with FIPS disabled and DualStack disabled")]
        public void For_region_apnortheast3_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-northeast-3";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-northeast-3.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-south-1 with FIPS disabled and DualStack disabled")]
        public void For_region_apsouth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-south-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-south-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-southeast-1 with FIPS disabled and DualStack disabled")]
        public void For_region_apsoutheast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-southeast-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-southeast-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-southeast-2 with FIPS disabled and DualStack disabled")]
        public void For_region_apsoutheast2_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-southeast-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-southeast-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ap-southeast-3 with FIPS disabled and DualStack disabled")]
        public void For_region_apsoutheast3_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ap-southeast-3";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ap-southeast-3.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ca-central-1 with FIPS disabled and DualStack disabled")]
        public void For_region_cacentral1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ca-central-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.ca-central-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-central-1 with FIPS disabled and DualStack disabled")]
        public void For_region_eucentral1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eu-central-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.eu-central-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-north-1 with FIPS disabled and DualStack disabled")]
        public void For_region_eunorth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eu-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.eu-north-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-south-1 with FIPS disabled and DualStack disabled")]
        public void For_region_eusouth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eu-south-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.eu-south-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-west-1 with FIPS disabled and DualStack disabled")]
        public void For_region_euwest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eu-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.eu-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-west-2 with FIPS disabled and DualStack disabled")]
        public void For_region_euwest2_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eu-west-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.eu-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-west-3 with FIPS disabled and DualStack disabled")]
        public void For_region_euwest3_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eu-west-3";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.eu-west-3.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region me-south-1 with FIPS disabled and DualStack disabled")]
        public void For_region_mesouth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "me-south-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.me-south-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region sa-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_saeast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "sa-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.sa-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_useast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-2 with FIPS disabled and DualStack disabled")]
        public void For_region_useast2_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-east-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-west-1 with FIPS disabled and DualStack disabled")]
        public void For_region_uswest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-west-2 with FIPS disabled and DualStack disabled")]
        public void For_region_uswest2_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region ca-central-1 with FIPS enabled and DualStack disabled")]
        public void For_region_cacentral1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "ca-central-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.ca-central-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS enabled and DualStack disabled")]
        public void For_region_useast1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-2 with FIPS enabled and DualStack disabled")]
        public void For_region_useast2_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-2";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.us-east-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-west-1 with FIPS enabled and DualStack disabled")]
        public void For_region_uswest1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.us-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-west-2 with FIPS enabled and DualStack disabled")]
        public void For_region_uswest2_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS enabled and DualStack enabled")]
        public void For_region_useast1_with_FIPS_enabled_and_DualStack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS disabled and DualStack enabled")]
        public void For_region_useast1_with_FIPS_disabled_and_DualStack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-north-1 with FIPS disabled and DualStack disabled")]
        public void For_region_cnnorth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.cn-north-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-northwest-1 with FIPS disabled and DualStack disabled")]
        public void For_region_cnnorthwest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-northwest-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.cn-northwest-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-north-1 with FIPS enabled and DualStack enabled")]
        public void For_region_cnnorth1_with_FIPS_enabled_and_DualStack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.cn-north-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-north-1 with FIPS enabled and DualStack disabled")]
        public void For_region_cnnorth1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.cn-north-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-north-1 with FIPS disabled and DualStack enabled")]
        public void For_region_cnnorth1_with_FIPS_disabled_and_DualStack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.cn-north-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_usgoveast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-gov-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-west-1 with FIPS disabled and DualStack disabled")]
        public void For_region_usgovwest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-east-1 with FIPS enabled and DualStack enabled")]
        public void For_region_usgoveast1_with_FIPS_enabled_and_DualStack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-fips.us-gov-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-east-1 with FIPS enabled and DualStack disabled")]
        public void For_region_usgoveast1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-gov-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-east-1 with FIPS disabled and DualStack enabled")]
        public void For_region_usgoveast1_with_FIPS_disabled_and_DualStack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm.us-gov-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with region set and fips disabled and DualStack disabled")]
        public void For_custom_endpoint_with_region_set_and_fips_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with FIPS enabled and DualStack disabled")]
        public void For_custom_endpoint_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM";
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with FIPS disabled and dualstack enabled")]
        public void For_custom_endpoint_with_FIPS_disabled_and_dualstack_enabled_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM";
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for us-east-1")]
        public void ACMACME_standard_endpoint_for_useast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME FIPS returns error")]
        public void ACMACME_FIPS_returns_error_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"FIPS endpoints are not available for ACME operations", exception.Message);
        }

        [TestMethod]
        [Description("ACM-ACME custom endpoint")]
        public void ACMACME_custom_endpoint_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            parameters["Endpoint"] = "https://custom.example.com";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://custom.example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for us-gov-west-1")]
        public void ACMACME_standard_endpoint_for_usgovwest1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for us-gov-east-1")]
        public void ACMACME_standard_endpoint_for_usgoveast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.us-gov-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for cn-north-1")]
        public void ACMACME_standard_endpoint_for_cnnorth1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.cn-north-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for cn-northwest-1")]
        public void ACMACME_standard_endpoint_for_cnnorthwest1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-northwest-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.cn-northwest-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME with DualStack enabled for us-gov-west-1")]
        public void ACMACME_with_DualStack_enabled_for_usgovwest1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME FIPS in us-gov-west-1 returns error")]
        public void ACMACME_FIPS_in_usgovwest1_returns_error_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"FIPS endpoints are not available for ACME operations", exception.Message);
        }

        [TestMethod]
        [Description("ACM-INVENTORY standard endpoint for us-east-1")]
        public void ACMINVENTORY_standard_endpoint_for_useast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY standard endpoint for us-west-2")]
        public void ACMINVENTORY_standard_endpoint_for_uswest2_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory.us-west-2.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY with DualStack enabled for us-east-1")]
        public void ACMINVENTORY_with_DualStack_enabled_for_useast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY FIPS endpoint for us-east-1")]
        public void ACMINVENTORY_FIPS_endpoint_for_useast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY FIPS with DualStack enabled for us-east-1")]
        public void ACMINVENTORY_FIPS_with_DualStack_enabled_for_useast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY custom endpoint")]
        public void ACMINVENTORY_custom_endpoint_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            parameters["Endpoint"] = "https://custom.example.com";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://custom.example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY standard endpoint for us-gov-west-1")]
        public void ACMINVENTORY_standard_endpoint_for_usgovwest1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY standard endpoint for cn-north-1")]
        public void ACMINVENTORY_standard_endpoint_for_cnnorth1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory.cn-north-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME FIPS in cn-north-1 returns error")]
        public void ACMACME_FIPS_in_cnnorth1_returns_error_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"FIPS endpoints are not available for ACME operations", exception.Message);
        }

        [TestMethod]
        [Description("ACM-ACME with DualStack enabled for cn-north-1")]
        public void ACMACME_with_DualStack_enabled_for_cnnorth1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.cn-north-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY FIPS endpoint for us-gov-west-1")]
        public void ACMINVENTORY_FIPS_endpoint_for_usgovwest1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory-fips.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-INVENTORY standard endpoint for us-iso-east-1")]
        public void ACMINVENTORY_standard_endpoint_for_usisoeast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-iso-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-INVENTORY";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-inventory.us-iso-east-1.api.aws.ic.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for eusc-de-east-1")]
        public void ACMACME_standard_endpoint_for_euscdeeast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.eusc-de-east-1.api.amazonwebservices.eu", endpoint.URL);
        }

        [TestMethod]
        [Description("ACM-ACME standard endpoint for us-iso-east-1")]
        public void ACMACME_standard_endpoint_for_usisoeast1_Test()
        {
            var parameters = new CertificateManagerEndpointParameters();
            parameters["Region"] = "us-iso-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["ServiceType"] = "ACM-ACME";
            var endpoint = new AmazonCertificateManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://acm-acme.us-iso-east-1.api.aws.ic.gov", endpoint.URL);
        }
    }
}
