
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


using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

#pragma warning disable CS0612,CS0618
namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    public partial class WebsiteConfigurationMarshaller
    {
        void ErrorDocumentCustomMarshall(WebsiteConfiguration websiteConfiguration, XmlWriter xmlWriter)
        {
            if (websiteConfiguration.IsSetErrorDocument())
            {
                xmlWriter.WriteStartElement("ErrorDocument");
                xmlWriter.WriteElementString("Key", StringUtils.FromString(websiteConfiguration.ErrorDocument));
                xmlWriter.WriteEndElement();
            }
        }

        void IndexDocumentSuffixCustomMarshall(WebsiteConfiguration websiteConfiguration, XmlWriter xmlWriter)
        {
            if (websiteConfiguration.IsSetIndexDocumentSuffix())
            {
                xmlWriter.WriteStartElement("IndexDocument");
                xmlWriter.WriteElementString("Suffix", StringUtils.FromString(websiteConfiguration.IndexDocumentSuffix));
                xmlWriter.WriteEndElement();
            }
        }

        // The swap types the member as RoutingRuleRedirect, whose other members aren't part of RedirectAllRequestsTo.
        void RedirectAllRequestsToCustomMarshall(WebsiteConfiguration websiteConfiguration, XmlWriter xmlWriter)
        {
            if (websiteConfiguration.IsSetRedirectAllRequestsTo())
            {
                xmlWriter.WriteStartElement("RedirectAllRequestsTo");
                if (websiteConfiguration.RedirectAllRequestsTo.IsSetHostName())
                    xmlWriter.WriteElementString("HostName", StringUtils.FromString(websiteConfiguration.RedirectAllRequestsTo.HostName));
                if (websiteConfiguration.RedirectAllRequestsTo.IsSetProtocol())
                    xmlWriter.WriteElementString("Protocol", StringUtils.FromString(websiteConfiguration.RedirectAllRequestsTo.Protocol));
                xmlWriter.WriteEndElement();
            }
        }
    }
}
