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
    /// AnalyticsDashboardWidget Marshaller
    /// </summary>
    public partial class AnalyticsDashboardWidgetMarshaller : IRequestMarshaller<AnalyticsDashboardWidget, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AnalyticsDashboardWidget requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDescription())
            {
                context.Writer.WritePropertyName("Description");
                context.Writer.WriteStringValue(requestObject.Description);
            }

            if (requestObject.IsSetFilterOptions())
            {
                context.Writer.WritePropertyName("FilterOptions");
                context.Writer.WriteStartArray();
                foreach (var requestObjectFilterOptionsListValue in requestObject.FilterOptions)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsFilterOptionMarshaller.Instance;
                    marshaller.Marshall(requestObjectFilterOptionsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetId())
            {
                context.Writer.WritePropertyName("Id");
                context.Writer.WriteStringValue(requestObject.Id);
            }

            if (requestObject.IsSetMetricConfiguration())
            {
                context.Writer.WritePropertyName("MetricConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsDashboardMetricConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.MetricConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetOverrides())
            {
                context.Writer.WritePropertyName("Overrides");
                context.Writer.WriteStringValue(requestObject.Overrides);
            }

            if (requestObject.IsSetPresentation())
            {
                context.Writer.WritePropertyName("Presentation");
                context.Writer.WriteStringValue(requestObject.Presentation);
            }

            if (requestObject.IsSetRefId())
            {
                context.Writer.WritePropertyName("RefId");
                context.Writer.WriteStringValue(requestObject.RefId);
            }

            if (requestObject.IsSetTemplateType())
            {
                context.Writer.WritePropertyName("TemplateType");
                context.Writer.WriteStringValue(requestObject.TemplateType);
            }

            if (requestObject.IsSetTemplateVersion())
            {
                context.Writer.WritePropertyName("TemplateVersion");
                context.Writer.WriteNumberValue(requestObject.TemplateVersion.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AnalyticsDashboardWidgetMarshaller Instance = new AnalyticsDashboardWidgetMarshaller();
    }
}
