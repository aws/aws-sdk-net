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
using Amazon.NetworkManager.Endpoints;
using Amazon.NetworkManager.Internal;

namespace AWSSDK_DotNet.UnitTests.Endpoints
{
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Endpoints")]
    [TestCategory("NetworkManager")]
    public partial class NetworkManagerEndpointsTests
    {
        [TestMethod]
        [Description("For region aws-global with FIPS disabled and DualStack disabled")]
        public void For_region_awsglobal_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "aws-global";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region aws-us-gov-global with FIPS disabled and DualStack disabled")]
        public void For_region_awsusgovglobal_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "aws-us-gov-global";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with region set and fips disabled and dualstack disabled")]
        public void For_custom_endpoint_with_region_set_and_fips_disabled_and_dualstack_disabled_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with region not set and fips disabled and dualstack disabled")]
        public void For_custom_endpoint_with_region_not_set_and_fips_disabled_and_dualstack_disabled_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["Endpoint"] = "https://example.com";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with fips enabled and dualstack disabled")]
        public void For_custom_endpoint_with_fips_enabled_and_dualstack_disabled_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["Endpoint"] = "https://example.com";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: FIPS and custom endpoint are not supported", exception.Message);
        }

        [TestMethod]
        [Description("For custom endpoint with fips disabled and dualstack enabled")]
        public void For_custom_endpoint_with_fips_disabled_and_dualstack_enabled_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["Endpoint"] = "https://example.com";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Dualstack and custom endpoint are not supported", exception.Message);
        }

        [TestMethod]
        [Description("Missing region")]
        public void Missing_region_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Missing Region", exception.Message);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-east-1, dualstack = false, fips = false.")]
        public void NetworkManager_case_AWS_partition_regionuseast1_dualstack_false_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-east-1, dualstack = true, fips = false.")]
        public void NetworkManager_case_AWS_partition_regionuseast1_dualstack_true_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-east-1, dualstack = false, fips = true.")]
        public void NetworkManager_case_AWS_partition_regionuseast1_dualstack_false_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-east-1, dualstack = true, fips = true.")]
        public void NetworkManager_case_AWS_partition_regionuseast1_dualstack_true_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-west-2.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-west-2, dualstack = false, fips = false.")]
        public void NetworkManager_case_AWS_partition_regionuswest2_dualstack_false_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-west-2, dualstack = true, fips = false.")]
        public void NetworkManager_case_AWS_partition_regionuswest2_dualstack_true_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-west-2, dualstack = false, fips = true.")]
        public void NetworkManager_case_AWS_partition_regionuswest2_dualstack_false_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: AWS partition, region=us-west-2, dualstack = true, fips = true.")]
        public void NetworkManager_case_AWS_partition_regionuswest2_dualstack_true_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-west-2";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-west-2.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-east-1, dualstack = false, fips = false.")]
        public void NetworkManager_case_GovCloud_partition_regionusgoveast1_dualstack_false_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-east-1, dualstack = true, fips = false.")]
        public void NetworkManager_case_GovCloud_partition_regionusgoveast1_dualstack_true_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-east-1, dualstack = false, fips = true.")]
        public void NetworkManager_case_GovCloud_partition_regionusgoveast1_dualstack_false_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-east-1, dualstack = true, fips = true.")]
        public void NetworkManager_case_GovCloud_partition_regionusgoveast1_dualstack_true_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-west-1, dualstack = false, fips = false.")]
        public void NetworkManager_case_GovCloud_partition_regionusgovwest1_dualstack_false_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-west-1, dualstack = true, fips = false.")]
        public void NetworkManager_case_GovCloud_partition_regionusgovwest1_dualstack_true_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-west-1, dualstack = false, fips = true.")]
        public void NetworkManager_case_GovCloud_partition_regionusgovwest1_dualstack_false_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: GovCloud partition, region=us-gov-west-1, dualstack = true, fips = true.")]
        public void NetworkManager_case_GovCloud_partition_regionusgovwest1_dualstack_true_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: China partition, region=cn-north-1, dualstack = false, fips = false.")]
        public void NetworkManager_case_China_partition_regioncnnorth1_dualstack_false_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.cn-northwest-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: China partition, region=cn-north-1, dualstack = true, fips = false.")]
        public void NetworkManager_case_China_partition_regioncnnorth1_dualstack_true_fips_false_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.cn-northwest-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: China partition, region=cn-north-1, dualstack = false, fips = true.")]
        public void NetworkManager_case_China_partition_regioncnnorth1_dualstack_false_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.cn-northwest-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkManager case: China partition, region=cn-north-1, dualstack = true, fips = true.")]
        public void NetworkManager_case_China_partition_regioncnnorth1_dualstack_true_fips_true_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.cn-northwest-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in us-east-1 (plain)")]
        public void NetworkScope_operation_in_useast1_plain_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in us-east-1 (dualstack)")]
        public void NetworkScope_operation_in_useast1_dualstack_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in us-east-1 (fips)")]
        public void NetworkScope_operation_in_useast1_fips_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in us-east-1 (fips+dualstack)")]
        public void NetworkScope_operation_in_useast1_fipsdualstack_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("tag operation on a network-scope ARN in us-east-1 (plain)")]
        public void Tag_operation_on_a_networkscope_ARN_in_useast1_plain_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager:us-east-1:123456789012:network-scope/network-scope-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("tag operation on a network-scope ARN in us-east-1 (dualstack)")]
        public void Tag_operation_on_a_networkscope_ARN_in_useast1_dualstack_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager:us-east-1:123456789012:network-scope/network-scope-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("tag operation on a network-scope ARN in us-east-1 (fips)")]
        public void Tag_operation_on_a_networkscope_ARN_in_useast1_fips_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager:us-east-1:123456789012:network-scope/network-scope-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("tag operation on a network-scope ARN in us-east-1 (fips+dualstack)")]
        public void Tag_operation_on_a_networkscope_ARN_in_useast1_fipsdualstack_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager:us-east-1:123456789012:network-scope/network-scope-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in a Region with no front end yet still resolves regionally")]
        public void NetworkScope_operation_in_a_Region_with_no_front_end_yet_still_resolves_regionally_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "ca-central-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.ca-central-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("tag operation on a network-scope ARN in a Region with no front end yet still resolves regionally")]
        public void Tag_operation_on_a_networkscope_ARN_in_a_Region_with_no_front_end_yet_still_resolves_regionally_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "ca-central-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager:ca-central-1:123456789012:network-scope/network-scope-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.ca-central-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in the China partition uses its own suffix")]
        public void NetworkScope_operation_in_the_China_partition_uses_its_own_suffix_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.cn-north-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation in GovCloud resolves regionally")]
        public void NetworkScope_operation_in_GovCloud_resolves_regionally_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["NetworkAgentRegional"] = true;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("An unflagged operation keeps the partition endpoint")]
        public void An_unflagged_operation_keeps_the_partition_endpoint_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("A tag operation on a global-network ARN is not ours")]
        public void A_tag_operation_on_a_globalnetwork_ARN_is_not_ours_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "eu-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager::123456789012:global-network/global-network-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("A tag operation on a core-network ARN is not ours")]
        public void A_tag_operation_on_a_corenetwork_ARN_is_not_ours_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "eu-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager::123456789012:core-network/core-network-0123456789abcdef0";
            var endpoint = new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://networkmanager.us-west-2.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("NetworkScope operation with a Region that is not a valid host label")]
        public void NetworkScope_operation_with_a_Region_that_is_not_a_valid_host_label_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "not a valid DNS name";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["NetworkAgentRegional"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Region not a valid DNS name is not a valid host label", exception.Message);
        }

        [TestMethod]
        [Description("Tag operation on a network-scope ARN with a Region that is not a valid host label")]
        public void Tag_operation_on_a_networkscope_ARN_with_a_Region_that_is_not_a_valid_host_label_Test()
        {
            var parameters = new NetworkManagerEndpointParameters();
            parameters["Region"] = "not a valid DNS name";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["OperationType"] = "TAGGING";
            parameters["ResourceARN"] = "arn:aws:networkmanager:us-east-1:123456789012:network-scope/network-scope-0123456789abcdef0";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonNetworkManagerEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Region not a valid DNS name is not a valid host label", exception.Message);
        }
    }
}
