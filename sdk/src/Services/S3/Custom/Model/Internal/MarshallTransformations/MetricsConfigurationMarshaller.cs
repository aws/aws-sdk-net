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

using System.Xml;

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    public partial class MetricsConfigurationMarshaller
    {
        /// <summary>
        /// Custom marshaller for Metrics Filter
        /// </summary>
        /// <param name="metricsConfiguration"></param>
        /// <param name="xmlWriter"></param>
        public void MetricsFilterCustomMarshall(MetricsConfiguration metricsConfiguration, XmlWriter xmlWriter)
        {
            if (metricsConfiguration.MetricsFilter != null)
            {
                xmlWriter.WriteStartElement("Filter");
                if (metricsConfiguration.MetricsFilter.MetricsFilterPredicate != null)
                {
                    metricsConfiguration.MetricsFilter.MetricsFilterPredicate.Accept(new MetricsPredicateVisitor(xmlWriter));
                }
                xmlWriter.WriteEndElement();
            }
        }
    }
}
