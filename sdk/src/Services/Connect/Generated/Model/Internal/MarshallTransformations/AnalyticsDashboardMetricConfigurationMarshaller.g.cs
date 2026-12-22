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
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

using Amazon.Connect.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.Connect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AnalyticsDashboardMetricConfiguration Marshaller
    /// </summary>
    public partial class AnalyticsDashboardMetricConfigurationMarshaller : IRequestMarshaller<AnalyticsDashboardMetricConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AnalyticsDashboardMetricConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDataSegments())
            {
                context.Writer.WritePropertyName("DataSegments");
                context.Writer.WriteStartArray();
                foreach (var requestObjectDataSegmentsListValue in requestObject.DataSegments)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsDataSegmentMarshaller.Instance;
                    marshaller.Marshall(requestObjectDataSegmentsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetDefaultResourceType())
            {
                context.Writer.WritePropertyName("DefaultResourceType");
                context.Writer.WriteStringValue(requestObject.DefaultResourceType);
            }

            if (requestObject.IsSetFilters())
            {
                context.Writer.WritePropertyName("Filters");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsFilterSearchCriteriaMarshaller.Instance;
                marshaller.Marshall(requestObject.Filters, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetGroupings())
            {
                context.Writer.WritePropertyName("Groupings");
                context.Writer.WriteStartArray();
                foreach (var requestObjectGroupingsListValue in requestObject.Groupings)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsWidgetGroupingMarshaller.Instance;
                    marshaller.Marshall(requestObjectGroupingsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMetrics())
            {
                context.Writer.WritePropertyName("Metrics");
                context.Writer.WriteStartArray();
                foreach (var requestObjectMetricsListValue in requestObject.Metrics)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsWidgetMetricMarshaller.Instance;
                    marshaller.Marshall(requestObjectMetricsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetOverrides())
            {
                context.Writer.WritePropertyName("Overrides");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsMetricConfigurationOverridesMarshaller.Instance;
                marshaller.Marshall(requestObject.Overrides, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSortOrder())
            {
                context.Writer.WritePropertyName("SortOrder");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsWidgetSortOrderMarshaller.Instance;
                marshaller.Marshall(requestObject.SortOrder, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AnalyticsDashboardMetricConfigurationMarshaller Instance = new AnalyticsDashboardMetricConfigurationMarshaller();
    }
}
