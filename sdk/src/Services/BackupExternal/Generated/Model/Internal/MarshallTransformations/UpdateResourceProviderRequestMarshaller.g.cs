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

using Amazon.BackupExternal.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateResourceProvider Request Marshaller
    /// </summary>
    public partial class UpdateResourceProviderRequestMarshaller : IMarshaller<IRequest, UpdateResourceProviderRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateResourceProviderRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateResourceProviderRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.BackupExternal");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-01-01";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetArn())
            {
                throw new AmazonBackupExternalException("Request object does not have required field Arn set");
            }
            request.AddPathResource("{Arn}", StringUtils.FromString(publicRequest.Arn));

            request.ResourcePath = "/resources/providers/{Arn}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAutoDeleteNotFoundTargetsAfterDays())
            {
                context.Writer.WritePropertyName("AutoDeleteNotFoundTargetsAfterDays");
                context.Writer.WriteNumberValue(publicRequest.AutoDeleteNotFoundTargetsAfterDays.Value);
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetProviderConfiguration())
            {
                context.Writer.WritePropertyName("ProviderConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ProviderConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSecretConfigurationArn())
            {
                context.Writer.WritePropertyName("SecretConfigurationArn");
                context.Writer.WriteStringValue(publicRequest.SecretConfigurationArn);
            }
            if (publicRequest.IsSetTargetConfiguration())
            {
                context.Writer.WritePropertyName("TargetConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ResourceTargetConfigurationsMarshaller.Instance;
                marshaller.Marshall(publicRequest.TargetConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTargetTagKeysToSync())
            {
                context.Writer.WritePropertyName("TargetTagKeysToSync");
                context.Writer.WriteStartArray();
                foreach (var publicRequestTargetTagKeysToSyncListValue in publicRequest.TargetTagKeysToSync)
                {
                    context.Writer.WriteStringValue(publicRequestTargetTagKeysToSyncListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetTargetTagsOnCreate())
            {
                context.Writer.WritePropertyName("TargetTagsOnCreate");
                context.Writer.WriteStartObject();
                foreach (var publicRequestTargetTagsOnCreateKvp in publicRequest.TargetTagsOnCreate)
                {
                    context.Writer.WritePropertyName(publicRequestTargetTagsOnCreateKvp.Key);
                    var publicRequestTargetTagsOnCreateValue = publicRequestTargetTagsOnCreateKvp.Value;
                    context.Writer.WriteStringValue(publicRequestTargetTagsOnCreateValue);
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

        private static readonly UpdateResourceProviderRequestMarshaller _instance = new();

        internal static UpdateResourceProviderRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateResourceProviderRequestMarshaller Instance => _instance;
    }
}
