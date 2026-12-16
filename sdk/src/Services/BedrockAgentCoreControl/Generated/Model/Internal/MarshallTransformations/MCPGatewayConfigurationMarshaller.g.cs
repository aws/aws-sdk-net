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

using Amazon.BedrockAgentCoreControl.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCoreControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// MCPGatewayConfiguration Marshaller
    /// </summary>
    public partial class MCPGatewayConfigurationMarshaller : IRequestMarshaller<MCPGatewayConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(MCPGatewayConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDisableMcpListToolsPagination())
            {
                context.Writer.WritePropertyName("disableMcpListToolsPagination");
                context.Writer.WriteBooleanValue(requestObject.DisableMcpListToolsPagination.Value);
            }

            if (requestObject.IsSetInstructions())
            {
                context.Writer.WritePropertyName("instructions");
                context.Writer.WriteStringValue(requestObject.Instructions);
            }

            if (requestObject.IsSetListingFailureMode())
            {
                context.Writer.WritePropertyName("listingFailureMode");
                context.Writer.WriteStringValue(requestObject.ListingFailureMode);
            }

            if (requestObject.IsSetSearchType())
            {
                context.Writer.WritePropertyName("searchType");
                context.Writer.WriteStringValue(requestObject.SearchType);
            }

            if (requestObject.IsSetSessionConfiguration())
            {
                context.Writer.WritePropertyName("sessionConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = SessionConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.SessionConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStreamingConfiguration())
            {
                context.Writer.WritePropertyName("streamingConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = StreamingConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.StreamingConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSupportedVersions())
            {
                context.Writer.WritePropertyName("supportedVersions");
                context.Writer.WriteStartArray();
                foreach (var requestObjectSupportedVersionsListValue in requestObject.SupportedVersions)
                {
                    context.Writer.WriteStringValue(requestObjectSupportedVersionsListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static MCPGatewayConfigurationMarshaller Instance = new MCPGatewayConfigurationMarshaller();
    }
}
