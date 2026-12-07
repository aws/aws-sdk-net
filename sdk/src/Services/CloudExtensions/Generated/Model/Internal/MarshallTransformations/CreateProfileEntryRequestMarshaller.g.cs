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

using Amazon.CloudExtensions.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.CloudExtensions.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateProfileEntry Request Marshaller
    /// </summary>
    public partial class CreateProfileEntryRequestMarshaller : IMarshaller<IRequest, CreateProfileEntryRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateProfileEntryRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateProfileEntryRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CloudExtensions");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-11-29";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetProfileIdentifier())
            {
                throw new AmazonCloudExtensionsException("Request object does not have required field ProfileIdentifier set");
            }
            request.AddPathResource("{profileIdentifier}", StringUtils.FromString(publicRequest.ProfileIdentifier));

            request.ResourcePath = "/profiles/{profileIdentifier}/entries";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetApprove())
            {
                context.Writer.WritePropertyName("approve");
                context.Writer.WriteStartArray();
                foreach (var publicRequestApproveListValue in publicRequest.Approve)
                {
                    context.Writer.WriteStringValue(publicRequestApproveListValue);
                }
                context.Writer.WriteEndArray();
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
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetExecutionRole())
            {
                context.Writer.WritePropertyName("executionRole");
                context.Writer.WriteStringValue(publicRequest.ExecutionRole);
            }
            if (publicRequest.IsSetExtensionIdentifier())
            {
                context.Writer.WritePropertyName("extensionIdentifier");
                context.Writer.WriteStringValue(publicRequest.ExtensionIdentifier);
            }
            if (publicRequest.IsSetInterfaces())
            {
                context.Writer.WritePropertyName("interfaces");
                context.Writer.WriteStartObject();
                foreach (var publicRequestInterfacesKvp in publicRequest.Interfaces)
                {
                    context.Writer.WritePropertyName(publicRequestInterfacesKvp.Key);
                    var publicRequestInterfacesValue = publicRequestInterfacesKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = InterfaceOptionsMarshaller.Instance;
                    marshaller.Marshall(publicRequestInterfacesValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetSettings())
            {
                context.Writer.WritePropertyName("settings");
                Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(context.Writer, publicRequest.Settings);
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
            if (publicRequest.IsSetVersionPolicy())
            {
                context.Writer.WritePropertyName("versionPolicy");
                context.Writer.WriteStartObject();

                var marshaller = VersionPolicyMarshaller.Instance;
                marshaller.Marshall(publicRequest.VersionPolicy, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateProfileEntryRequestMarshaller _instance = new();

        internal static CreateProfileEntryRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateProfileEntryRequestMarshaller Instance => _instance;
    }
}
