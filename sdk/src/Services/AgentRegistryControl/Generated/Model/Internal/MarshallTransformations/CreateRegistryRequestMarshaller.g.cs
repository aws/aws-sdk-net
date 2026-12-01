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

using Amazon.AgentRegistryControl.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AgentRegistryControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateRegistry Request Marshaller
    /// </summary>
    public partial class CreateRegistryRequestMarshaller : IMarshaller<IRequest, CreateRegistryRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateRegistryRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateRegistryRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AgentRegistryControl");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-12-01";
            request.HttpMethod = "POST";

            request.ResourcePath = "/registries";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetApprovalConfiguration())
            {
                context.Writer.WritePropertyName("approvalConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ApprovalConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ApprovalConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetAutoDetectionConfiguration())
            {
                context.Writer.WritePropertyName("autoDetectionConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AutoDetectionConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.AutoDetectionConfiguration, context);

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
            if (publicRequest.IsSetCustomMetadataSchemaConfiguration())
            {
                context.Writer.WritePropertyName("customMetadataSchemaConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CustomMetadataSchemaConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.CustomMetadataSchemaConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetDiscoveryConfiguration())
            {
                context.Writer.WritePropertyName("discoveryConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = DiscoveryConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.DiscoveryConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetEncryptionConfiguration())
            {
                context.Writer.WritePropertyName("encryptionConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = EncryptionConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.EncryptionConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetRecordVisibilityConfiguration())
            {
                context.Writer.WritePropertyName("recordVisibilityConfiguration");
                context.Writer.WriteStringValue(publicRequest.RecordVisibilityConfiguration);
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

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateRegistryRequestMarshaller _instance = new();

        internal static CreateRegistryRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateRegistryRequestMarshaller Instance => _instance;
    }
}
