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

using Amazon.SageMaker.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.SageMaker.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateMlflowApp Request Marshaller
    /// </summary>
    public partial class CreateMlflowAppRequestMarshaller : IMarshaller<IRequest, CreateMlflowAppRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateMlflowAppRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateMlflowAppRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.SageMaker");
            string target = "SageMaker.CreateMlflowApp";
            request.Headers["X-Amz-Target"] = target;
            request.Headers["Content-Type"] = "application/x-amz-json-1.1";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-07-24";
            request.HttpMethod = "POST";

            request.ResourcePath = "/";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAccessControlConfiguration())
            {
                context.Writer.WritePropertyName("AccessControlConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AccessControlConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.AccessControlConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetAccountDefaultStatus())
            {
                context.Writer.WritePropertyName("AccountDefaultStatus");
                context.Writer.WriteStringValue(publicRequest.AccountDefaultStatus);
            }
            if (publicRequest.IsSetArtifactStoreUri())
            {
                context.Writer.WritePropertyName("ArtifactStoreUri");
                context.Writer.WriteStringValue(publicRequest.ArtifactStoreUri);
            }
            if (publicRequest.IsSetDefaultDomainIdList())
            {
                context.Writer.WritePropertyName("DefaultDomainIdList");
                context.Writer.WriteStartArray();
                foreach (var publicRequestDefaultDomainIdListListValue in publicRequest.DefaultDomainIdList)
                {
                    context.Writer.WriteStringValue(publicRequestDefaultDomainIdListListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetKmsKeyId())
            {
                context.Writer.WritePropertyName("KmsKeyId");
                context.Writer.WriteStringValue(publicRequest.KmsKeyId);
            }
            if (publicRequest.IsSetModelRegistrationMode())
            {
                context.Writer.WritePropertyName("ModelRegistrationMode");
                context.Writer.WriteStringValue(publicRequest.ModelRegistrationMode);
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetRoleArn())
            {
                context.Writer.WritePropertyName("RoleArn");
                context.Writer.WriteStringValue(publicRequest.RoleArn);
            }
            if (publicRequest.IsSetTags())
            {
                context.Writer.WritePropertyName("Tags");
                context.Writer.WriteStartArray();
                foreach (var publicRequestTagsListValue in publicRequest.Tags)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = TagMarshaller.Instance;
                    marshaller.Marshall(publicRequestTagsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetWeeklyMaintenanceWindowStart())
            {
                context.Writer.WritePropertyName("WeeklyMaintenanceWindowStart");
                context.Writer.WriteStringValue(publicRequest.WeeklyMaintenanceWindowStart);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateMlflowAppRequestMarshaller _instance = new();

        internal static CreateMlflowAppRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateMlflowAppRequestMarshaller Instance => _instance;
    }
}
