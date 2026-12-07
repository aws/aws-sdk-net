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

using Amazon.AppMonetization.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// MetricDefinition Marshaller
    /// </summary>
    public partial class MetricDefinitionMarshaller : IRequestMarshaller<MetricDefinition, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(MetricDefinition requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetFilters())
            {
                context.Writer.WritePropertyName("filters");
                context.Writer.WriteStartArray();
                foreach (var requestObjectFiltersListValue in requestObject.Filters)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = MetricFilterMarshaller.Instance;
                    marshaller.Marshall(requestObjectFiltersListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetFunction())
            {
                context.Writer.WritePropertyName("function");
                context.Writer.WriteStringValue(requestObject.Function);
            }

            if (requestObject.IsSetFunctionField())
            {
                context.Writer.WritePropertyName("functionField");
                context.Writer.WriteStringValue(requestObject.FunctionField);
            }

            if (requestObject.IsSetGroupBy())
            {
                context.Writer.WritePropertyName("groupBy");
                context.Writer.WriteStartArray();
                foreach (var requestObjectGroupByListValue in requestObject.GroupBy)
                {
                    context.Writer.WriteStringValue(requestObjectGroupByListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetPeriod())
            {
                context.Writer.WritePropertyName("period");
                context.Writer.WriteStringValue(requestObject.Period);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static MetricDefinitionMarshaller Instance = new MetricDefinitionMarshaller();
    }
}
