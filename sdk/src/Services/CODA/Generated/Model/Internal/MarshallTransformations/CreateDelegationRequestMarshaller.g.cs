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

using Amazon.CODA.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.CODA.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateDelegation Request Marshaller
    /// </summary>
    public partial class CreateDelegationRequestMarshaller : IMarshaller<IRequest, CreateDelegationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateDelegationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateDelegationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CODA");
            string target = "CODA_20261007.CreateDelegation";
            request.Headers["X-Amz-Target"] = target;
            request.Headers["Content-Type"] = "application/x-amz-json-1.0";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-10-07";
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
            if (publicRequest.IsSetCapabilityParameters())
            {
                context.Writer.WritePropertyName("CapabilityParameters");
                context.Writer.WriteStartArray();
                foreach (var publicRequestCapabilityParametersListValue in publicRequest.CapabilityParameters)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = DelegationCapabilityParameterMarshaller.Instance;
                    marshaller.Marshall(publicRequestCapabilityParametersListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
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
            if (publicRequest.IsSetDefaultAccessGroupArn())
            {
                context.Writer.WritePropertyName("DefaultAccessGroupArn");
                context.Writer.WriteStringValue(publicRequest.DefaultAccessGroupArn);
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("Description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetExpiresAt())
            {
                context.Writer.WritePropertyName("ExpiresAt");
                context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(publicRequest.ExpiresAt.Value));
            }
            if (publicRequest.IsSetMessage())
            {
                context.Writer.WritePropertyName("Message");
                context.Writer.WriteStringValue(publicRequest.Message);
            }
            if (publicRequest.IsSetPackageArn())
            {
                context.Writer.WritePropertyName("PackageArn");
                context.Writer.WriteStringValue(publicRequest.PackageArn);
            }
            if (publicRequest.IsSetRoleTags())
            {
                context.Writer.WritePropertyName("RoleTags");
                context.Writer.WriteStartObject();
                foreach (var publicRequestRoleTagsKvp in publicRequest.RoleTags)
                {
                    context.Writer.WritePropertyName(publicRequestRoleTagsKvp.Key);
                    var publicRequestRoleTagsValue = publicRequestRoleTagsKvp.Value;
                    context.Writer.WriteStringValue(publicRequestRoleTagsValue);
                }
                context.Writer.WriteEndObject();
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
            if (publicRequest.IsSetTarget())
            {
                context.Writer.WritePropertyName("Target");
                context.Writer.WriteStartObject();

                var marshaller = DelegationTargetMarshaller.Instance;
                marshaller.Marshall(publicRequest.Target, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTargetName())
            {
                context.Writer.WritePropertyName("TargetName");
                context.Writer.WriteStringValue(publicRequest.TargetName);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateDelegationRequestMarshaller _instance = new();

        internal static CreateDelegationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateDelegationRequestMarshaller Instance => _instance;
    }
}
