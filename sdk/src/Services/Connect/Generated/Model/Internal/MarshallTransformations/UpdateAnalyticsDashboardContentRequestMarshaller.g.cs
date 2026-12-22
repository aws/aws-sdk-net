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

using Amazon.Connect.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.Connect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateAnalyticsDashboardContent Request Marshaller
    /// </summary>
    public partial class UpdateAnalyticsDashboardContentRequestMarshaller : IMarshaller<IRequest, UpdateAnalyticsDashboardContentRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateAnalyticsDashboardContentRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateAnalyticsDashboardContentRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Connect");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-08-08";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetDashboardId())
            {
                throw new AmazonConnectException("Request object does not have required field DashboardId set");
            }
            request.AddPathResource("{DashboardId}", StringUtils.FromString(publicRequest.DashboardId));

            if (!publicRequest.IsSetInstanceId())
            {
                throw new AmazonConnectException("Request object does not have required field InstanceId set");
            }
            request.AddPathResource("{InstanceId}", StringUtils.FromString(publicRequest.InstanceId));

            request.ResourcePath = "/analytics-dashboards/{InstanceId}/{DashboardId}/content";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetDataSegments())
            {
                context.Writer.WritePropertyName("DataSegments");
                context.Writer.WriteStartArray();
                foreach (var publicRequestDataSegmentsListValue in publicRequest.DataSegments)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsDataSegmentMarshaller.Instance;
                    marshaller.Marshall(publicRequestDataSegmentsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetFilterOptions())
            {
                context.Writer.WritePropertyName("FilterOptions");
                context.Writer.WriteStartArray();
                foreach (var publicRequestFilterOptionsListValue in publicRequest.FilterOptions)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsFilterOptionMarshaller.Instance;
                    marshaller.Marshall(publicRequestFilterOptionsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetFilters())
            {
                context.Writer.WritePropertyName("Filters");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsFilterSearchCriteriaMarshaller.Instance;
                marshaller.Marshall(publicRequest.Filters, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTemplateType())
            {
                context.Writer.WritePropertyName("TemplateType");
                context.Writer.WriteStringValue(publicRequest.TemplateType);
            }
            if (publicRequest.IsSetTemplateVersion())
            {
                context.Writer.WritePropertyName("TemplateVersion");
                context.Writer.WriteNumberValue(publicRequest.TemplateVersion.Value);
            }
            if (publicRequest.IsSetWidgets())
            {
                context.Writer.WritePropertyName("Widgets");
                context.Writer.WriteStartArray();
                foreach (var publicRequestWidgetsListValue in publicRequest.Widgets)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsDashboardWidgetMarshaller.Instance;
                    marshaller.Marshall(publicRequestWidgetsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateAnalyticsDashboardContentRequestMarshaller _instance = new();

        internal static UpdateAnalyticsDashboardContentRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateAnalyticsDashboardContentRequestMarshaller Instance => _instance;
    }
}
