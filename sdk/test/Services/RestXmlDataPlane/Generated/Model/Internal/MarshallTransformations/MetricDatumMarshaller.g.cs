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
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.RestXmlDataPlane.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.RestXmlDataPlane.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// MetricDatum Marshaller
    /// </summary>
    public partial class MetricDatumMarshaller : IRequestMarshaller<MetricDatum, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(MetricDatum requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCounts())
            {
                var requestObjectCounts = requestObject.Counts;
                context.Writer.WriteStartElement("Counts");
                foreach (var requestObjectCountsValue in requestObjectCounts)
                {
                    context.Writer.WriteStartElement("member");
                    context.Writer.WriteValue(StringUtils.FromDouble(requestObjectCountsValue));
                    context.Writer.WriteEndElement();
                }
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetDimensions())
            {
                var requestObjectDimensions = requestObject.Dimensions;
                context.Writer.WriteStartElement("Dimensions");
                foreach (var requestObjectDimensionsValue in requestObjectDimensions)
                {
                    if (requestObjectDimensionsValue != null)
                    {
                        context.Writer.WriteStartElement("member");
                        DimensionMarshaller.Instance.Marshall(requestObjectDimensionsValue, context);
                        context.Writer.WriteEndElement();
                    }
                }
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetMetricName())
            {
                context.Writer.WriteElementString("MetricName", StringUtils.FromString(requestObject.MetricName));
            }
            if (requestObject.IsSetStatisticValues())
            {
                context.Writer.WriteStartElement("StatisticValues");
                StatisticSetMarshaller.Instance.Marshall(requestObject.StatisticValues, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetStorageResolution())
            {
                context.Writer.WriteElementString("StorageResolution", StringUtils.FromInt(requestObject.StorageResolution.Value));
            }
            if (requestObject.IsSetTimestamp())
            {
                context.Writer.WriteElementString("Timestamp", StringUtils.FromDateTimeToISO8601WithOptionalMs(requestObject.Timestamp.Value));
            }
            if (requestObject.IsSetUnit())
            {
                context.Writer.WriteElementString("Unit", StringUtils.FromString(requestObject.Unit));
            }
            if (requestObject.IsSetValue())
            {
                context.Writer.WriteElementString("Value", StringUtils.FromDouble(requestObject.Value.Value));
            }
            if (requestObject.IsSetValues())
            {
                var requestObjectValues = requestObject.Values;
                context.Writer.WriteStartElement("Values");
                foreach (var requestObjectValuesValue in requestObjectValues)
                {
                    context.Writer.WriteStartElement("member");
                    context.Writer.WriteValue(StringUtils.FromDouble(requestObjectValuesValue));
                    context.Writer.WriteEndElement();
                }
                context.Writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static MetricDatumMarshaller Instance = new MetricDatumMarshaller();
    }
}
