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
    /// AnalyticsMetricDefinition Marshaller
    /// </summary>
    public partial class AnalyticsMetricDefinitionMarshaller : IRequestMarshaller<AnalyticsMetricDefinition, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AnalyticsMetricDefinition requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAlias())
            {
                context.Writer.WritePropertyName("Alias");
                context.Writer.WriteStringValue(requestObject.Alias);
            }

            if (requestObject.IsSetMetricExpression())
            {
                context.Writer.WritePropertyName("MetricExpression");
                context.Writer.WriteStringValue(requestObject.MetricExpression);
            }

            if (requestObject.IsSetMetricExpressionComponents())
            {
                context.Writer.WritePropertyName("MetricExpressionComponents");
                context.Writer.WriteStartArray();
                foreach (var requestObjectMetricExpressionComponentsListValue in requestObject.MetricExpressionComponents)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsMetricExpressionComponentMarshaller.Instance;
                    marshaller.Marshall(requestObjectMetricExpressionComponentsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMetricFilters())
            {
                context.Writer.WritePropertyName("MetricFilters");
                context.Writer.WriteStartArray();
                foreach (var requestObjectMetricFiltersListValue in requestObject.MetricFilters)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = MetricFilterV2Marshaller.Instance;
                    marshaller.Marshall(requestObjectMetricFiltersListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMetricId())
            {
                context.Writer.WritePropertyName("MetricId");
                context.Writer.WriteStringValue(requestObject.MetricId);
            }

            if (requestObject.IsSetSegmentId())
            {
                context.Writer.WritePropertyName("SegmentId");
                context.Writer.WriteStringValue(requestObject.SegmentId);
            }

            if (requestObject.IsSetThresholds())
            {
                context.Writer.WritePropertyName("Thresholds");
                context.Writer.WriteStartArray();
                foreach (var requestObjectThresholdsListValue in requestObject.Thresholds)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = MetricThresholdMarshaller.Instance;
                    marshaller.Marshall(requestObjectThresholdsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AnalyticsMetricDefinitionMarshaller Instance = new AnalyticsMetricDefinitionMarshaller();
    }
}
