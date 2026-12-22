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
    /// AnalyticsFilterSearchCriteria Marshaller
    /// </summary>
    public partial class AnalyticsFilterSearchCriteriaMarshaller : IRequestMarshaller<AnalyticsFilterSearchCriteria, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AnalyticsFilterSearchCriteria requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAndConditions())
            {
                context.Writer.WritePropertyName("AndConditions");
                context.Writer.WriteStartArray();
                foreach (var requestObjectAndConditionsListValue in requestObject.AndConditions)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsFilterSearchCriteriaMarshaller.Instance;
                    marshaller.Marshall(requestObjectAndConditionsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetBooleanCondition())
            {
                context.Writer.WritePropertyName("BooleanCondition");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsBooleanFilterConditionMarshaller.Instance;
                marshaller.Marshall(requestObject.BooleanCondition, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetMetricCondition())
            {
                context.Writer.WritePropertyName("MetricCondition");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsMetricFilterConditionMarshaller.Instance;
                marshaller.Marshall(requestObject.MetricCondition, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNumberCondition())
            {
                context.Writer.WritePropertyName("NumberCondition");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsNumberFilterConditionMarshaller.Instance;
                marshaller.Marshall(requestObject.NumberCondition, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetOrConditions())
            {
                context.Writer.WritePropertyName("OrConditions");
                context.Writer.WriteStartArray();
                foreach (var requestObjectOrConditionsListValue in requestObject.OrConditions)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AnalyticsFilterSearchCriteriaMarshaller.Instance;
                    marshaller.Marshall(requestObjectOrConditionsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetStringCondition())
            {
                context.Writer.WritePropertyName("StringCondition");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsStringFilterConditionMarshaller.Instance;
                marshaller.Marshall(requestObject.StringCondition, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTagCondition())
            {
                context.Writer.WritePropertyName("TagCondition");
                context.Writer.WriteStartObject();

                var marshaller = AnalyticsTagFilterConditionMarshaller.Instance;
                marshaller.Marshall(requestObject.TagCondition, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AnalyticsFilterSearchCriteriaMarshaller Instance = new AnalyticsFilterSearchCriteriaMarshaller();
    }
}
