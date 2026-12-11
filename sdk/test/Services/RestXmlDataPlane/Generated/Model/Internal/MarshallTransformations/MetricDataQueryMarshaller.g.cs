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
    /// MetricDataQuery Marshaller
    /// </summary>
    public partial class MetricDataQueryMarshaller : IRequestMarshaller<MetricDataQuery, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(MetricDataQuery requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAccountId())
            {
                context.Writer.WriteElementString("AccountId", StringUtils.FromString(requestObject.AccountId));
            }
            if (requestObject.IsSetExpression())
            {
                context.Writer.WriteElementString("Expression", StringUtils.FromString(requestObject.Expression));
            }
            if (requestObject.IsSetId())
            {
                context.Writer.WriteElementString("Id", StringUtils.FromString(requestObject.Id));
            }
            if (requestObject.IsSetLabel())
            {
                context.Writer.WriteElementString("Label", StringUtils.FromString(requestObject.Label));
            }
            if (requestObject.IsSetMetricStat())
            {
                context.Writer.WriteStartElement("MetricStat");
                MetricStatMarshaller.Instance.Marshall(requestObject.MetricStat, context);
                context.Writer.WriteEndElement();
            }
            if (requestObject.IsSetPeriod())
            {
                context.Writer.WriteElementString("Period", StringUtils.FromInt(requestObject.Period.Value));
            }
            if (requestObject.IsSetReturnData())
            {
                context.Writer.WriteElementString("ReturnData", StringUtils.FromBool(requestObject.ReturnData.Value));
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static MetricDataQueryMarshaller Instance = new MetricDataQueryMarshaller();
    }
}
