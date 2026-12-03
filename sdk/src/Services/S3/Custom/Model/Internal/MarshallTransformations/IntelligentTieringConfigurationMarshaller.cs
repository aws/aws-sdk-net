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
    public partial class IntelligentTieringConfigurationMarshaller
    {
        void IntelligentTieringFilterCustomMarshall(IntelligentTieringConfiguration intelligentTieringConfiguration, XmlWriter xmlWriter)
        {
            if (intelligentTieringConfiguration.IsSetIntelligentTieringFilter())
            {
                xmlWriter.WriteStartElement("Filter");
                var filterPredicate = intelligentTieringConfiguration.IntelligentTieringFilter.IntelligentTieringFilterPredicate;
                filterPredicate.Accept(new IntelligentTieringPredicateVisitor(xmlWriter));

                xmlWriter.WriteEndElement();
            }
        }
    }
}
