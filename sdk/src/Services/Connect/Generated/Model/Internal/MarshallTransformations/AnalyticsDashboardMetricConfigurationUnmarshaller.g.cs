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
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.Connect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for AnalyticsDashboardMetricConfiguration Object
    /// </summary>
    public partial class AnalyticsDashboardMetricConfigurationUnmarshaller : IJsonUnmarshaller<AnalyticsDashboardMetricConfiguration, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public AnalyticsDashboardMetricConfiguration Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new AnalyticsDashboardMetricConfiguration();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("DataSegments", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<AnalyticsDataSegment, AnalyticsDataSegmentUnmarshaller>(AnalyticsDataSegmentUnmarshaller.Instance);
                    unmarshalledObject.DataSegments = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("DefaultResourceType", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.DefaultResourceType = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Filters", targetDepth, ref reader))
                {
                    var unmarshaller = AnalyticsFilterSearchCriteriaUnmarshaller.Instance;
                    unmarshalledObject.Filters = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Groupings", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<AnalyticsWidgetGrouping, AnalyticsWidgetGroupingUnmarshaller>(AnalyticsWidgetGroupingUnmarshaller.Instance);
                    unmarshalledObject.Groupings = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Metrics", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<AnalyticsWidgetMetric, AnalyticsWidgetMetricUnmarshaller>(AnalyticsWidgetMetricUnmarshaller.Instance);
                    unmarshalledObject.Metrics = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Overrides", targetDepth, ref reader))
                {
                    var unmarshaller = AnalyticsMetricConfigurationOverridesUnmarshaller.Instance;
                    unmarshalledObject.Overrides = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("SortOrder", targetDepth, ref reader))
                {
                    var unmarshaller = AnalyticsWidgetSortOrderUnmarshaller.Instance;
                    unmarshalledObject.SortOrder = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static AnalyticsDashboardMetricConfigurationUnmarshaller _instance = new AnalyticsDashboardMetricConfigurationUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AnalyticsDashboardMetricConfigurationUnmarshaller Instance => _instance;
    }
}
