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
    /// Metric Marshaller
    /// </summary>
    public partial class MetricMarshaller : IRequestMarshaller<Metric, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Metric requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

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
            if (requestObject.IsSetNamespace())
            {
                context.Writer.WriteElementString("Namespace", StringUtils.FromString(requestObject.Namespace));
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static MetricMarshaller Instance = new MetricMarshaller();
    }
}
