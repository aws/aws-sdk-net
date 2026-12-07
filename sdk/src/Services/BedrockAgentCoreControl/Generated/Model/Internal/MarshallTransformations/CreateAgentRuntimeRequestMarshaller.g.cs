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
using System;
using System.Collections.Generic;
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
using System.Buffers;

using Amazon.BedrockAgentCoreControl.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCoreControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateAgentRuntime Request Marshaller
    /// </summary>
    public partial class CreateAgentRuntimeRequestMarshaller : IMarshaller<IRequest, CreateAgentRuntimeRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateAgentRuntimeRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateAgentRuntimeRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BedrockAgentCoreControl");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2023-06-05";
            request.HttpMethod = "PUT";

            request.ResourcePath = "/runtimes/";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAgentRuntimeArtifact())
            {
                context.Writer.WritePropertyName("agentRuntimeArtifact");
                context.Writer.WriteStartObject();

                var marshaller = AgentRuntimeArtifactMarshaller.Instance;
                marshaller.Marshall(publicRequest.AgentRuntimeArtifact, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetAgentRuntimeName())
            {
                context.Writer.WritePropertyName("agentRuntimeName");
                context.Writer.WriteStringValue(publicRequest.AgentRuntimeName);
            }
            if (publicRequest.IsSetAllowedPorts())
            {
                context.Writer.WritePropertyName("allowedPorts");
                context.Writer.WriteStartArray();
                foreach (var publicRequestAllowedPortsListValue in publicRequest.AllowedPorts)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AllowedPortMarshaller.Instance;
                    marshaller.Marshall(publicRequestAllowedPortsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetAuthorizerConfiguration())
            {
                context.Writer.WritePropertyName("authorizerConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AuthorizerConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.AuthorizerConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetCapacityProviderConfiguration())
            {
                context.Writer.WritePropertyName("capacityProviderConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CapacityProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.CapacityProviderConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetClientToken())
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(publicRequest.ClientToken);
            }
            else
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetCpuConfigurations())
            {
                context.Writer.WritePropertyName("cpuConfigurations");
                context.Writer.WriteStartArray();
                foreach (var publicRequestCpuConfigurationsListValue in publicRequest.CpuConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = CpuConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequestCpuConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetEnvironmentVariables())
            {
                context.Writer.WritePropertyName("environmentVariables");
                context.Writer.WriteStartObject();
                foreach (var publicRequestEnvironmentVariablesKvp in publicRequest.EnvironmentVariables)
                {
                    context.Writer.WritePropertyName(publicRequestEnvironmentVariablesKvp.Key);
                    var publicRequestEnvironmentVariablesValue = publicRequestEnvironmentVariablesKvp.Value;
                    context.Writer.WriteStringValue(publicRequestEnvironmentVariablesValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetFilesystemConfigurations())
            {
                context.Writer.WritePropertyName("filesystemConfigurations");
                context.Writer.WriteStartArray();
                foreach (var publicRequestFilesystemConfigurationsListValue in publicRequest.FilesystemConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = FilesystemConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequestFilesystemConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetHooksConfiguration())
            {
                context.Writer.WritePropertyName("hooksConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = RuntimeHooksConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.HooksConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetLifecycleConfiguration())
            {
                context.Writer.WritePropertyName("lifecycleConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = LifecycleConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.LifecycleConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetNetworkConfiguration())
            {
                context.Writer.WritePropertyName("networkConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = NetworkConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.NetworkConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetPlatformVersion())
            {
                context.Writer.WritePropertyName("platformVersion");
                context.Writer.WriteStringValue(publicRequest.PlatformVersion);
            }
            if (publicRequest.IsSetProtocolConfiguration())
            {
                context.Writer.WritePropertyName("protocolConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ProtocolConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ProtocolConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetRequestHeaderConfiguration())
            {
                context.Writer.WritePropertyName("requestHeaderConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = RequestHeaderConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.RequestHeaderConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetResourceConfigurations())
            {
                context.Writer.WritePropertyName("resourceConfigurations");
                context.Writer.WriteStartArray();
                foreach (var publicRequestResourceConfigurationsListValue in publicRequest.ResourceConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = ResourceConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequestResourceConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetRoleArn())
            {
                context.Writer.WritePropertyName("roleArn");
                context.Writer.WriteStringValue(publicRequest.RoleArn);
            }
            if (publicRequest.IsSetTags())
            {
                context.Writer.WritePropertyName("tags");
                context.Writer.WriteStartObject();
                foreach (var publicRequestTagsKvp in publicRequest.Tags)
                {
                    context.Writer.WritePropertyName(publicRequestTagsKvp.Key);
                    var publicRequestTagsValue = publicRequestTagsKvp.Value;
                    context.Writer.WriteStringValue(publicRequestTagsValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetWorkloadIdentityTemplateArn())
            {
                context.Writer.WritePropertyName("workloadIdentityTemplateArn");
                context.Writer.WriteStringValue(publicRequest.WorkloadIdentityTemplateArn);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateAgentRuntimeRequestMarshaller _instance = new();

        internal static CreateAgentRuntimeRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateAgentRuntimeRequestMarshaller Instance => _instance;
    }
}
