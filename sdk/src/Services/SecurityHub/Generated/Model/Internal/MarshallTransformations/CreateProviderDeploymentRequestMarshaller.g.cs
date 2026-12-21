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

using Amazon.SecurityHub.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.SecurityHub.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateProviderDeployment Request Marshaller
    /// </summary>
    public partial class CreateProviderDeploymentRequestMarshaller : IMarshaller<IRequest, CreateProviderDeploymentRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateProviderDeploymentRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateProviderDeploymentRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.SecurityHub");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-10-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "/providerdeployments";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAutoDeploymentMode())
            {
                context.Writer.WritePropertyName("AutoDeploymentMode");
                context.Writer.WriteStringValue(publicRequest.AutoDeploymentMode);
            }
            if (publicRequest.IsSetCapabilityId())
            {
                context.Writer.WritePropertyName("CapabilityId");
                context.Writer.WriteStringValue(publicRequest.CapabilityId);
            }
            if (publicRequest.IsSetClientToken())
            {
                context.Writer.WritePropertyName("ClientToken");
                context.Writer.WriteStringValue(publicRequest.ClientToken);
            }
            else
            {
                context.Writer.WritePropertyName("ClientToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetCrossAccountRoleArns())
            {
                context.Writer.WritePropertyName("CrossAccountRoleArns");
                context.Writer.WriteStartArray();
                foreach (var publicRequestCrossAccountRoleArnsListValue in publicRequest.CrossAccountRoleArns)
                {
                    context.Writer.WriteStringValue(publicRequestCrossAccountRoleArnsListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetDeploymentParameters())
            {
                context.Writer.WritePropertyName("DeploymentParameters");
                context.Writer.WriteStartArray();
                foreach (var publicRequestDeploymentParametersListValue in publicRequest.DeploymentParameters)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = DeploymentParameterMarshaller.Instance;
                    marshaller.Marshall(publicRequestDeploymentParametersListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetDeploymentTargets())
            {
                context.Writer.WritePropertyName("DeploymentTargets");
                context.Writer.WriteStartObject();

                var marshaller = DeploymentTargetsMarshaller.Instance;
                marshaller.Marshall(publicRequest.DeploymentTargets, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetInvokerRoleArn())
            {
                context.Writer.WritePropertyName("InvokerRoleArn");
                context.Writer.WriteStringValue(publicRequest.InvokerRoleArn);
            }
            if (publicRequest.IsSetTags())
            {
                context.Writer.WritePropertyName("Tags");
                context.Writer.WriteStartObject();
                foreach (var publicRequestTagsKvp in publicRequest.Tags)
                {
                    context.Writer.WritePropertyName(publicRequestTagsKvp.Key);
                    var publicRequestTagsValue = publicRequestTagsKvp.Value;
                    context.Writer.WriteStringValue(publicRequestTagsValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTargetRegions())
            {
                context.Writer.WritePropertyName("TargetRegions");
                context.Writer.WriteStartArray();
                foreach (var publicRequestTargetRegionsListValue in publicRequest.TargetRegions)
                {
                    context.Writer.WriteStringValue(publicRequestTargetRegionsListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetTenantId())
            {
                context.Writer.WritePropertyName("TenantId");
                context.Writer.WriteStringValue(publicRequest.TenantId);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateProviderDeploymentRequestMarshaller _instance = new();

        internal static CreateProviderDeploymentRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateProviderDeploymentRequestMarshaller Instance => _instance;
    }
}
