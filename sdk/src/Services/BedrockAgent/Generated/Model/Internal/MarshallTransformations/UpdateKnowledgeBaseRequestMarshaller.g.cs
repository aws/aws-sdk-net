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

using Amazon.BedrockAgent.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgent.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateKnowledgeBase Request Marshaller
    /// </summary>
    public partial class UpdateKnowledgeBaseRequestMarshaller : IMarshaller<IRequest, UpdateKnowledgeBaseRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateKnowledgeBaseRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateKnowledgeBaseRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BedrockAgent");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2023-06-05";
            request.HttpMethod = "PUT";

            if (!publicRequest.IsSetKnowledgeBaseId())
            {
                throw new AmazonBedrockAgentException("Request object does not have required field KnowledgeBaseId set");
            }
            request.AddPathResource("{knowledgeBaseId}", StringUtils.FromString(publicRequest.KnowledgeBaseId));

            request.ResourcePath = "/knowledgebases/{knowledgeBaseId}";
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
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetKnowledgeBaseConfiguration())
            {
                context.Writer.WritePropertyName("knowledgeBaseConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = KnowledgeBaseConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.KnowledgeBaseConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetMetadataConfigurations())
            {
                context.Writer.WritePropertyName("metadataConfigurations");
                context.Writer.WriteStartArray();
                foreach (var publicRequestMetadataConfigurationsListValue in publicRequest.MetadataConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = MetadataConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequestMetadataConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetRoleArn())
            {
                context.Writer.WritePropertyName("roleArn");
                context.Writer.WriteStringValue(publicRequest.RoleArn);
            }
            if (publicRequest.IsSetStorageConfiguration())
            {
                context.Writer.WritePropertyName("storageConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = StorageConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.StorageConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTrustedIdentitySources())
            {
                context.Writer.WritePropertyName("trustedIdentitySources");
                context.Writer.WriteStartArray();
                foreach (var publicRequestTrustedIdentitySourcesListValue in publicRequest.TrustedIdentitySources)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = TrustedIdentitySourceMarshaller.Instance;
                    marshaller.Marshall(publicRequestTrustedIdentitySourcesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetUserContextModeForRetrieval())
            {
                context.Writer.WritePropertyName("userContextModeForRetrieval");
                context.Writer.WriteStringValue(publicRequest.UserContextModeForRetrieval);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateKnowledgeBaseRequestMarshaller _instance = new();

        internal static UpdateKnowledgeBaseRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateKnowledgeBaseRequestMarshaller Instance => _instance;
    }
}
