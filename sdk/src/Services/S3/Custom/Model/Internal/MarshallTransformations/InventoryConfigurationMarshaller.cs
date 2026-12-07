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
using Amazon.Runtime.Internal.Util;

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    public partial class InventoryConfigurationMarshaller
    {
        void InventoryFilterCustomMarshall(InventoryConfiguration inventoryConfiguration, XmlWriter xmlWriter)
        {
            if (inventoryConfiguration.IsSetInventoryFilter())
            {
                xmlWriter.WriteStartElement("Filter");
                var predicate = inventoryConfiguration.InventoryFilter.InventoryFilterPredicate;
                predicate.Accept(new InventoryPredicateVisitor(xmlWriter));
                xmlWriter.WriteEndElement();
            }
        }
        void CustomIsEnabledMarshall(InventoryConfiguration inventoryConfiguration, XmlWriter xmlWriter)
        {
            xmlWriter.WriteElementString("IsEnabled", StringUtils.FromBool(inventoryConfiguration.IsEnabled.GetValueOrDefault()));
        }
    }
}
