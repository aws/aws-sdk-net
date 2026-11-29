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
using Amazon.S3Tables.Endpoints;
using Amazon.S3Tables.Internal;

namespace AWSSDK_DotNet.UnitTests.Endpoints
{
    [TestClass]
    [TestCategory("UnitTest")]
    [TestCategory("Endpoints")]
    [TestCategory("S3Tables")]
    public partial class S3TablesEndpointsTests
    {
        [TestMethod]
        [Description("For custom endpoint with region not set and fips disabled")]
        public void For_custom_endpoint_with_region_not_set_and_fips_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Endpoint"] = "https://example.com";
            parameters["UseFIPS"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://example.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For custom endpoint with fips enabled")]
        public void For_custom_endpoint_with_fips_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Endpoint"] = "https://example.com";
            parameters["UseFIPS"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: FIPS and custom endpoint are not supported", exception.Message);
        }

        [TestMethod]
        [Description("For custom endpoint with fips disabled and dualstack enabled")]
        public void For_custom_endpoint_with_fips_disabled_and_dualstack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Endpoint"] = "https://example.com";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Dualstack and custom endpoint are not supported", exception.Message);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS enabled and DualStack enabled")]
        public void For_region_useast1_with_FIPS_enabled_and_DualStack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS enabled and DualStack disabled")]
        public void For_region_useast1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS disabled and DualStack enabled")]
        public void For_region_useast1_with_FIPS_disabled_and_DualStack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_useast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-northwest-1 with FIPS enabled and DualStack enabled")]
        public void For_region_cnnorthwest1_with_FIPS_enabled_and_DualStack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "cn-northwest-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.cn-northwest-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-northwest-1 with FIPS enabled and DualStack disabled")]
        public void For_region_cnnorthwest1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "cn-northwest-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.cn-northwest-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-northwest-1 with FIPS disabled and DualStack enabled")]
        public void For_region_cnnorthwest1_with_FIPS_disabled_and_DualStack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "cn-northwest-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.cn-northwest-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region cn-northwest-1 with FIPS disabled and DualStack disabled")]
        public void For_region_cnnorthwest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "cn-northwest-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.cn-northwest-1.amazonaws.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eusc-de-east-1 with FIPS enabled and DualStack disabled")]
        public void For_region_euscdeeast1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.eusc-de-east-1.amazonaws.eu", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eusc-de-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_euscdeeast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "eusc-de-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.eusc-de-east-1.amazonaws.eu", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-iso-east-1 with FIPS enabled and DualStack disabled")]
        public void For_region_usisoeast1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-iso-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-iso-east-1.c2s.ic.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-iso-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_usisoeast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-iso-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-iso-east-1.c2s.ic.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-isob-east-1 with FIPS enabled and DualStack disabled")]
        public void For_region_usisobeast1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-isob-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-isob-east-1.sc2s.sgov.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-isob-east-1 with FIPS disabled and DualStack disabled")]
        public void For_region_usisobeast1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-isob-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-isob-east-1.sc2s.sgov.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-isoe-west-1 with FIPS enabled and DualStack disabled")]
        public void For_region_euisoewest1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "eu-isoe-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.eu-isoe-west-1.cloud.adc-e.uk", endpoint.URL);
        }

        [TestMethod]
        [Description("For region eu-isoe-west-1 with FIPS disabled and DualStack disabled")]
        public void For_region_euisoewest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "eu-isoe-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.eu-isoe-west-1.cloud.adc-e.uk", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-isof-south-1 with FIPS enabled and DualStack disabled")]
        public void For_region_usisofsouth1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-isof-south-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-isof-south-1.csp.hci.ic.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-isof-south-1 with FIPS disabled and DualStack disabled")]
        public void For_region_usisofsouth1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-isof-south-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-isof-south-1.csp.hci.ic.gov", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-west-1 with FIPS enabled and DualStack enabled")]
        public void For_region_usgovwest1_with_FIPS_enabled_and_DualStack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-west-1 with FIPS enabled and DualStack disabled")]
        public void For_region_usgovwest1_with_FIPS_enabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-fips.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-west-1 with FIPS disabled and DualStack enabled")]
        public void For_region_usgovwest1_with_FIPS_disabled_and_DualStack_enabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("For region us-gov-west-1 with FIPS disabled and DualStack disabled")]
        public void For_region_usgovwest1_with_FIPS_disabled_and_DualStack_disabled_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-gov-west-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("Missing region")]
        public void Missing_region_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"Invalid Configuration: Missing Region", exception.Message);
        }

        [TestMethod]
        [Description("A data-plane operation in us-east-1 takes the account label from the addressed ARN")]
        public void A_dataplane_operation_in_useast1_takes_the_account_label_from_the_addressed_ARN_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:111122223333:bucket/example-bucket/table/example-table";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("The data-plane namespace is dual-stack only, so UseDualStack=true resolves identically")]
        public void The_dataplane_namespace_is_dualstack_only_so_UseDualStacktrue_resolves_identically_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = true;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:111122223333:bucket/example-bucket/table/example-table";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("PutRows data-plane operation in the aws-cn partition")]
        public void PutRows_dataplane_operation_in_the_awscn_partition_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "cn-north-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws-cn:s3tables:cn-north-1:111122223333:bucket/example-bucket/table/example-table";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data.cn-north-1.api.amazonwebservices.com.cn", endpoint.URL);
        }

        [TestMethod]
        [Description("PutRows data-plane operation in the aws-us-gov partition (non-FIPS)")]
        public void PutRows_dataplane_operation_in_the_awsusgov_partition_nonFIPS_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws-us-gov:s3tables:us-gov-west-1:111122223333:bucket/example-bucket";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("PutRows data-plane operation with FIPS resolves to the -fips host (aws-us-gov)")]
        public void PutRows_dataplane_operation_with_FIPS_resolves_to_the_fips_host_awsusgov_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-gov-west-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws-us-gov:s3tables:us-gov-west-1:111122223333:bucket/example-bucket";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data-fips.us-gov-west-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("PutRows data-plane operation with FIPS resolves to the -fips host (commercial aws)")]
        public void PutRows_dataplane_operation_with_FIPS_resolves_to_the_fips_host_commercial_aws_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = true;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:111122223333:bucket/example-bucket/table/example-table";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data-fips.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("With no ARN in the request there is no account label, so resolution fails")]
        public void With_no_ARN_in_the_request_there_is_no_account_label_so_resolution_fails_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID", exception.Message);
        }

        [TestMethod]
        [Description("An ARN with no account fails rather than dropping the label")]
        public void An_ARN_with_no_account_fails_rather_than_dropping_the_label_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1::bucket/example-bucket";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID", exception.Message);
        }

        [TestMethod]
        [Description("An ARN from another service is not a source of account labels")]
        public void An_ARN_from_another_service_is_not_a_source_of_account_labels_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3:us-east-1:111122223333:accesspoint/example";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID", exception.Message);
        }

        [TestMethod]
        [Description("An unparseable ARN fails rather than dropping the label")]
        public void An_unparseable_ARN_fails_rather_than_dropping_the_label_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "example-bucket";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID", exception.Message);
        }

        [TestMethod]
        [Description("An ARN account that is not a single host label is rejected")]
        public void An_ARN_account_that_is_not_a_single_host_label_is_rejected_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:1111.2222:bucket/example-bucket";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID", exception.Message);
        }

        [TestMethod]
        [Description("A cross-region ARN is rejected at resolution rather than by the service")]
        public void A_crossregion_ARN_is_rejected_at_resolution_rather_than_by_the_service_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-west-2:111122223333:bucket/example-bucket";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The addressed ARN is in region us-west-2 but the client is configured for us-east-1", exception.Message);
        }

        [TestMethod]
        [Description("A cross-partition ARN names the partition mismatch, not the region")]
        public void A_crosspartition_ARN_names_the_partition_mismatch_not_the_region_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws-cn:s3tables:cn-north-1:111122223333:bucket/example-bucket";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The addressed ARN is in partition aws-cn but the client resolves to aws", exception.Message);
        }

        [TestMethod]
        [Description("An endpoint override wins for a data-plane operation, which is how alpha and gamma are targeted")]
        public void An_endpoint_override_wins_for_a_dataplane_operation_which_is_how_alpha_and_gamma_are_targeted_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:111122223333:bucket/example-bucket";
            parameters["Endpoint"] = "https://s3tables-alpha.us-east-1.amazonaws.com";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables-alpha.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("A gamma override keeps the account label, which its zone serves by wildcard")]
        public void A_gamma_override_keeps_the_account_label_which_its_zone_serves_by_wildcard_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:111122223333:bucket/example-bucket";
            parameters["Endpoint"] = "https://putrows.s3tables-data-gamma.us-east-1.api.aws";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data-gamma.us-east-1.api.aws", endpoint.URL);
        }

        [TestMethod]
        [Description("A path on the override is preserved after the account label")]
        public void A_path_on_the_override_is_preserved_after_the_account_label_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1:111122223333:bucket/example-bucket";
            parameters["Endpoint"] = "https://putrows.s3tables-data-gamma.us-east-1.api.aws/base";
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://111122223333.putrows.s3tables-data-gamma.us-east-1.api.aws/base", endpoint.URL);
        }

        [TestMethod]
        [Description("An override with no usable account fails rather than dropping the label")]
        public void An_override_with_no_usable_account_fails_rather_than_dropping_the_label_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = true;
            parameters["TableResourceArn"] = "arn:aws:s3tables:us-east-1::bucket/example-bucket";
            parameters["Endpoint"] = "https://putrows.s3tables-data-gamma.us-east-1.api.aws";
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            });
            Assert.AreEqual(@"The S3 Tables PutRows data-plane endpoint requires an s3tables ARN with a valid account ID", exception.Message);
        }

        [TestMethod]
        [Description("IsPutRowsEndpoint explicitly false stays on the control plane")]
        public void IsPutRowsEndpoint_explicitly_false_stays_on_the_control_plane_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            parameters["IsPutRowsEndpoint"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-east-1.amazonaws.com", endpoint.URL);
        }

        [TestMethod]
        [Description("An un-annotated operation leaves IsPutRowsEndpoint unset and stays on the control plane")]
        public void An_unannotated_operation_leaves_IsPutRowsEndpoint_unset_and_stays_on_the_control_plane_Test()
        {
            var parameters = new S3TablesEndpointParameters();
            parameters["Region"] = "us-east-1";
            parameters["UseFIPS"] = false;
            parameters["UseDualStack"] = false;
            var endpoint = new AmazonS3TablesEndpointProvider().ResolveEndpoint(parameters);
            Assert.AreEqual("https://s3tables.us-east-1.amazonaws.com", endpoint.URL);
        }
    }
}
