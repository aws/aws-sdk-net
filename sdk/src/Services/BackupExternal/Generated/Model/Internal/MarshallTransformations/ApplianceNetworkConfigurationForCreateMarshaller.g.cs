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

using Amazon.BackupExternal.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ApplianceNetworkConfigurationForCreate Marshaller
    /// </summary>
    public partial class ApplianceNetworkConfigurationForCreateMarshaller : IRequestMarshaller<ApplianceNetworkConfigurationForCreate, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ApplianceNetworkConfigurationForCreate requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDnsServers())
            {
                context.Writer.WritePropertyName("DnsServers");
                context.Writer.WriteStartArray();
                foreach (var requestObjectDnsServersListValue in requestObject.DnsServers)
                {
                    context.Writer.WriteStringValue(requestObjectDnsServersListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetDomainName())
            {
                context.Writer.WritePropertyName("DomainName");
                context.Writer.WriteStringValue(requestObject.DomainName);
            }

            if (requestObject.IsSetNtpServers())
            {
                context.Writer.WritePropertyName("NtpServers");
                context.Writer.WriteStartArray();
                foreach (var requestObjectNtpServersListValue in requestObject.NtpServers)
                {
                    context.Writer.WriteStringValue(requestObjectNtpServersListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetSearchDomains())
            {
                context.Writer.WritePropertyName("SearchDomains");
                context.Writer.WriteStartArray();
                foreach (var requestObjectSearchDomainsListValue in requestObject.SearchDomains)
                {
                    context.Writer.WriteStringValue(requestObjectSearchDomainsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetSubnetGateway())
            {
                context.Writer.WritePropertyName("SubnetGateway");
                context.Writer.WriteStringValue(requestObject.SubnetGateway);
            }

            if (requestObject.IsSetSubnetMask())
            {
                context.Writer.WritePropertyName("SubnetMask");
                context.Writer.WriteStringValue(requestObject.SubnetMask);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ApplianceNetworkConfigurationForCreateMarshaller Instance = new ApplianceNetworkConfigurationForCreateMarshaller();
    }
}
