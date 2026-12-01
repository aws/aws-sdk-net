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
    /// UpdatePolicyEngine Request Marshaller
    /// </summary>
    public partial class UpdatePolicyEngineRequestMarshaller : IMarshaller<IRequest, UpdatePolicyEngineRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdatePolicyEngineRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdatePolicyEngineRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BedrockAgentCoreControl");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2023-06-05";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetPolicyEngineId())
            {
                throw new AmazonBedrockAgentCoreControlException("Request object does not have required field PolicyEngineId set");
            }
            request.AddPathResource("{policyEngineId}", StringUtils.FromString(publicRequest.PolicyEngineId));

            request.ResourcePath = "/policy-engines/{policyEngineId}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStartObject();

                var marshaller = UpdatedDescriptionMarshaller.Instance;
                marshaller.Marshall(publicRequest.Description, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetPolicyInformationProviderConfiguration())
            {
                context.Writer.WritePropertyName("policyInformationProviderConfiguration");
                context.Writer.WriteStartObject();
                foreach (var publicRequestPolicyInformationProviderConfigurationKvp in publicRequest.PolicyInformationProviderConfiguration)
                {
                    context.Writer.WritePropertyName(publicRequestPolicyInformationProviderConfigurationKvp.Key);
                    var publicRequestPolicyInformationProviderConfigurationValue = publicRequestPolicyInformationProviderConfigurationKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = UpdatedPolicyInformationProviderConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequestPolicyInformationProviderConfigurationValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdatePolicyEngineRequestMarshaller _instance = new();

        internal static UpdatePolicyEngineRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdatePolicyEngineRequestMarshaller Instance => _instance;
    }
}
