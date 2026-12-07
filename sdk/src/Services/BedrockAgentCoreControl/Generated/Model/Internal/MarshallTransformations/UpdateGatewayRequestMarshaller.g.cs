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
    /// UpdateGateway Request Marshaller
    /// </summary>
    public partial class UpdateGatewayRequestMarshaller : IMarshaller<IRequest, UpdateGatewayRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateGatewayRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateGatewayRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BedrockAgentCoreControl");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2023-06-05";
            request.HttpMethod = "PUT";

            if (!publicRequest.IsSetGatewayIdentifier())
            {
                throw new AmazonBedrockAgentCoreControlException("Request object does not have required field GatewayIdentifier set");
            }
            request.AddPathResource("{gatewayIdentifier}", StringUtils.FromString(publicRequest.GatewayIdentifier));

            request.ResourcePath = "/gateways/{gatewayIdentifier}/";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAuthorizerConfiguration())
            {
                context.Writer.WritePropertyName("authorizerConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AuthorizerConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.AuthorizerConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetAuthorizerType())
            {
                context.Writer.WritePropertyName("authorizerType");
                context.Writer.WriteStringValue(publicRequest.AuthorizerType);
            }
            if (publicRequest.IsSetCustomTransformConfiguration())
            {
                context.Writer.WritePropertyName("customTransformConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CustomTransformConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.CustomTransformConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetDomainOverride())
            {
                context.Writer.WritePropertyName("domainOverride");
                context.Writer.WriteStartObject();

                var marshaller = DomainOverrideMarshaller.Instance;
                marshaller.Marshall(publicRequest.DomainOverride, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetExceptionLevel())
            {
                context.Writer.WritePropertyName("exceptionLevel");
                context.Writer.WriteStringValue(publicRequest.ExceptionLevel);
            }
            if (publicRequest.IsSetInterceptorConfigurations())
            {
                context.Writer.WritePropertyName("interceptorConfigurations");
                context.Writer.WriteStartArray();
                foreach (var publicRequestInterceptorConfigurationsListValue in publicRequest.InterceptorConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = GatewayInterceptorConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequestInterceptorConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetKmsKeyArn())
            {
                context.Writer.WritePropertyName("kmsKeyArn");
                context.Writer.WriteStringValue(publicRequest.KmsKeyArn);
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetPolicyEngineConfiguration())
            {
                context.Writer.WritePropertyName("policyEngineConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = GatewayPolicyEngineConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.PolicyEngineConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetProtocolConfiguration())
            {
                context.Writer.WritePropertyName("protocolConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = GatewayProtocolConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ProtocolConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetProtocolType())
            {
                context.Writer.WritePropertyName("protocolType");
                context.Writer.WriteStringValue(publicRequest.ProtocolType);
            }
            if (publicRequest.IsSetRoleArn())
            {
                context.Writer.WritePropertyName("roleArn");
                context.Writer.WriteStringValue(publicRequest.RoleArn);
            }
            if (publicRequest.IsSetWafConfiguration())
            {
                context.Writer.WritePropertyName("wafConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = WafConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.WafConfiguration, context);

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

        private static readonly UpdateGatewayRequestMarshaller _instance = new();

        internal static UpdateGatewayRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateGatewayRequestMarshaller Instance => _instance;
    }
}
