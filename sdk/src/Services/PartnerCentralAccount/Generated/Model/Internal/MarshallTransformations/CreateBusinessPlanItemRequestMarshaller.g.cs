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

using Amazon.PartnerCentralAccount.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.PartnerCentralAccount.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateBusinessPlanItem Request Marshaller
    /// </summary>
    public partial class CreateBusinessPlanItemRequestMarshaller : IMarshaller<IRequest, CreateBusinessPlanItemRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateBusinessPlanItemRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateBusinessPlanItemRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.PartnerCentralAccount");
            string target = "PartnerCentralAccount.CreateBusinessPlanItem";
            request.Headers["X-Amz-Target"] = target;
            request.Headers["Content-Type"] = "application/x-amz-json-1.0";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-04-04";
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
            if (publicRequest.IsSetCatalog())
            {
                context.Writer.WritePropertyName("Catalog");
                context.Writer.WriteStringValue(publicRequest.Catalog);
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
            if (publicRequest.IsSetContributesToItemIds())
            {
                context.Writer.WritePropertyName("ContributesToItemIds");
                context.Writer.WriteStartArray();
                foreach (var publicRequestContributesToItemIdsListValue in publicRequest.ContributesToItemIds)
                {
                    context.Writer.WriteStringValue(publicRequestContributesToItemIdsListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetDetail())
            {
                context.Writer.WritePropertyName("Detail");
                Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(context.Writer, publicRequest.Detail);
            }
            if (publicRequest.IsSetDueAt())
            {
                context.Writer.WritePropertyName("DueAt");
                context.Writer.WriteStringValue(StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.DueAt));
            }
            if (publicRequest.IsSetKeywords())
            {
                context.Writer.WritePropertyName("Keywords");
                context.Writer.WriteStartArray();
                foreach (var publicRequestKeywordsListValue in publicRequest.Keywords)
                {
                    context.Writer.WriteStringValue(publicRequestKeywordsListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetLocation())
            {
                context.Writer.WritePropertyName("Location");
                context.Writer.WriteStringValue(publicRequest.Location);
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetOwner())
            {
                context.Writer.WritePropertyName("Owner");
                context.Writer.WriteStringValue(publicRequest.Owner);
            }
            if (publicRequest.IsSetParentItemId())
            {
                context.Writer.WritePropertyName("ParentItemId");
                context.Writer.WriteStringValue(publicRequest.ParentItemId);
            }
            if (publicRequest.IsSetPlanIdentifier())
            {
                context.Writer.WritePropertyName("PlanIdentifier");
                context.Writer.WriteStringValue(publicRequest.PlanIdentifier);
            }
            if (publicRequest.IsSetStage())
            {
                context.Writer.WritePropertyName("Stage");
                context.Writer.WriteStringValue(publicRequest.Stage);
            }
            if (publicRequest.IsSetStatus())
            {
                context.Writer.WritePropertyName("Status");
                context.Writer.WriteStringValue(publicRequest.Status);
            }
            if (publicRequest.IsSetType())
            {
                context.Writer.WritePropertyName("Type");
                context.Writer.WriteStringValue(publicRequest.Type);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateBusinessPlanItemRequestMarshaller _instance = new();

        internal static CreateBusinessPlanItemRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateBusinessPlanItemRequestMarshaller Instance => _instance;
    }
}
