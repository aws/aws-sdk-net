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

using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Collections.Generic;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class EC2InstanceMetadataTests
    {
        private const string AWS_EC2_METADATA_SERVICE_ENDPOINT_ENVIRONMENT_VARIABLE = "AWS_EC2_METADATA_SERVICE_ENDPOINT";
        private const string AWS_EC2_METADATA_SERVICE_ENDPOINT_MODE_ENVIRONMENT_VARIABLE = "AWS_EC2_METADATA_SERVICE_ENDPOINT_MODE";

        private static readonly string ProfileText = @"[default]
                                                       region=us-west-2
                                                       aws_access_key_id=default_aws_access_key_id
                                                       aws_secret_access_key=default_aws_secret_access_key
                                                       [imds-ipv6]
                                                       ec2_metadata_service_endpoint_mode=IPv6
                                                       [imds-ipv4]
                                                       ec2_metadata_service_endpoint_mode=IPv4
                                                       [imds-custom-endpoint]
                                                       ec2_metadata_service_endpoint=http://[fd00:ec2::200]
                                                       [imds-bad-endpoint]
                                                       ec2_metadata_service_endpoint=notAnUri";

        [TestMethod]
        [DataRow(EC2MetadataServiceEndpointMode.IPv6, "imds-ipv4", EC2MetadataServiceEndpointMode.IPv6)]  // env var should supersede conflicting profile value
        [DataRow(EC2MetadataServiceEndpointMode.IPv4, "imds-ipv6", EC2MetadataServiceEndpointMode.IPv4)]
        [DataRow(null, "imds-ipv6", EC2MetadataServiceEndpointMode.IPv6)]   // profile should drive value
        [DataRow(null, "imds-ipv4", EC2MetadataServiceEndpointMode.IPv4)]
        [DataRow(null, "default", EC2MetadataServiceEndpointMode.IPv4)]     // should default to IPv4 when no config values specified
        public void TestIMDSDualstackModeHierarchy(EC2MetadataServiceEndpointMode? envVarValue, string profileName, EC2MetadataServiceEndpointMode? expectedMode)
        {
            var envVariables = new Dictionary<string, string>();
            if (envVarValue.HasValue)
            {
                envVariables.Add(AWS_EC2_METADATA_SERVICE_ENDPOINT_MODE_ENVIRONMENT_VARIABLE, envVarValue.Value.ToString());
            }

            using (new FallbackFactoryTest.FallbackFactoryTestFixture(ProfileText, profileName, envVariables))
            {
                Assert.AreEqual(expectedMode, FallbackInternalConfigurationFactory.EC2MetadataServiceEndpointMode.GetValueOrDefault());
            }
        }

        [TestMethod]
        [DataRow("", "", "http://169.254.169.254")]     // should default to existing IPv4 endpoint
        [DataRow("", "imds-ipv4", "http://169.254.169.254")]
        [DataRow("", "imds-ipv6", "http://[fd00:ec2::254]")]
        [DataRow("http://169.254.169.200", "imds-ipv4", "http://169.254.169.200")]  // custom enpoint via env var
        [DataRow("", "imds-custom-endpoint", "http://[fd00:ec2::200]")]             // custom endpoint via profile
        public void TestIMDSEndpointHierarchy(string envVarEndpoint, string profileName, string expectedEndpoint)
        {
            var envVariables = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(envVarEndpoint))
            {
                envVariables.Add(AWS_EC2_METADATA_SERVICE_ENDPOINT_ENVIRONMENT_VARIABLE, envVarEndpoint);
            }

            using (new FallbackFactoryTest.FallbackFactoryTestFixture(ProfileText, profileName, envVariables))
            {
                Assert.AreEqual(expectedEndpoint, EC2InstanceMetadata.ServiceEndpoint);
            }
        }

        [TestMethod]
        [DataRow("notAnUri")]
        [DataRow("[fd00:ec2::200]")]
        public void TestIMDSInvalidEndpointViaEnvVar(string envVarEndpoint)
        {
            var envVariables = new Dictionary<string, string>
            {
                {AWS_EC2_METADATA_SERVICE_ENDPOINT_ENVIRONMENT_VARIABLE, envVarEndpoint }
            };

            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                using (new FallbackFactoryTest.FallbackFactoryTestFixture(ProfileText, "default", envVariables)) { }
            });

            Assert.AreEqual($"The environment variable {AWS_EC2_METADATA_SERVICE_ENDPOINT_ENVIRONMENT_VARIABLE} was set with value " +
                $"{envVarEndpoint}, but it could not be parsed as a well-formed Uri.", exception.Message);
       }

        [TestMethod]
        public void GetDataAbsolutePathOnAnotherHostReturnsNullWithoutRequest()
        {
            using (var servlet = new EC2InstanceMetadataServlet())
            {
                servlet.AddTokenFetchResponse("token");

                // starts with the endpoint ("http://localhost:<port>") but the host is 127.0.0.1
                var otherHost = servlet.ServiceURL.TrimEnd('/') + "@127.0.0.1:" + servlet.Port + "/x";

                Assert.IsNull(EC2InstanceMetadata.GetData(otherHost));
                Assert.AreEqual(0, servlet.RequestedPaths.Count);
            }
        }

        // Queues an IMDS exchange whose credentials request fails with HTTP 500 on every retry: the API token and
        // the role list succeed, then the credentials path answers 500 for each of the client's attempts.
        private static void QueueCredentialsServerError(EC2InstanceMetadataServlet servlet)
        {
            servlet.AddTokenFetchResponse("token");
            servlet.AddMetadataGenericResponse("role1", "token", HttpStatusCode.OK);
            servlet.AddTokenFetchResponse("token");
            for (var i = 0; i < 3; i++)
                servlet.AddMetadataGenericResponse("IMDS is unavailable", "token", HttpStatusCode.InternalServerError);
        }

        /// <summary>
        /// The credential providers need the error IMDS returned, because the failed-refresh log must include it.
        /// The internal fetch raises it, after the same retries, instead of returning null.
        /// </summary>
        [TestMethod]
        public void GetIAMSecurityCredentialsOrThrow_ServerError_RaisesTheHttpError()
        {
            using (var servlet = new EC2InstanceMetadataServlet())
            {
                QueueCredentialsServerError(servlet);

                var raised = Assert.ThrowsExactly<AmazonServiceException>(() => EC2InstanceMetadata.GetIAMSecurityCredentialsOrThrow());

                Assert.IsNotNull(raised.InnerException, "the HTTP error is carried as the inner exception");
                var logged = RefreshingAWSCredentials.FormatRefreshFailureMessage(raised, 60);
                StringAssert.Contains(logged, "500", "the failed-refresh log names the status IMDS returned");
            }
        }

        /// <summary>
        /// Control: the public method keeps returning a placeholder record rather than raising, as before.
        /// </summary>
        [TestMethod]
        public void GetIAMSecurityCredentials_ServerError_StillReturnsAFailedRecord()
        {
            using (var servlet = new EC2InstanceMetadataServlet())
            {
                QueueCredentialsServerError(servlet);

                var credentials = EC2InstanceMetadata.GetIAMSecurityCredentials();

                Assert.IsNotNull(credentials);
                Assert.AreEqual("Failed", credentials["role1"].Code);
            }
        }

        /// <summary>
        /// The default credential chain's IMDS provider surfaces the HTTP error. It used to build credentials from the
        /// empty placeholder record, which failed with ArgumentNullException (parameter awsAccessKeyId), and that was
        /// the text the failed-refresh log carried instead of what IMDS returned.
        /// </summary>
        [TestMethod]
        public void DefaultInstanceProfileProvider_ServerError_SurfacesTheHttpError()
        {
            using (var servlet = new EC2InstanceMetadataServlet())
            using (var provider = new DefaultInstanceProfileAWSCredentials())
            {
                QueueCredentialsServerError(servlet);

                var raised = Assert.ThrowsExactly<AmazonServiceException>(() => provider.GetCredentials());

                for (var e = (Exception)raised; e != null; e = e.InnerException)
                    Assert.IsNotInstanceOfType(e, typeof(ArgumentNullException), "no credentials are built from an empty record");
                StringAssert.Contains(RefreshingAWSCredentials.FormatRefreshFailureMessage(raised, 60), "500");
            }
        }

        [TestMethod]
        public void TestIMDSInvalidEndpointViaProfile()
        {
            var exception = Assert.ThrowsExactly<AmazonClientException>(() =>
            {
                using (new FallbackFactoryTest.FallbackFactoryTestFixture(ProfileText, "imds-bad-endpoint", null)) { }
            });

            Assert.AreEqual("Invalid value notAnUri for ec2_metadata_service_endpoint in profile imds-bad-endpoint. A well-formed Uri is expected." , exception.Message);
        }
    }
}
