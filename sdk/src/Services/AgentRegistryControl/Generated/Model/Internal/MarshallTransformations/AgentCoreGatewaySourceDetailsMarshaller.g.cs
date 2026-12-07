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

using Amazon.AgentRegistryControl.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.AgentRegistryControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AgentCoreGatewaySourceDetails Marshaller
    /// </summary>
    public partial class AgentCoreGatewaySourceDetailsMarshaller : IRequestMarshaller<AgentCoreGatewaySourceDetails, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AgentCoreGatewaySourceDetails requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAuthorizerConfiguration())
            {
                context.Writer.WritePropertyName("authorizerConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AuthorizerConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.AuthorizerConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetAuthorizerType())
            {
                context.Writer.WritePropertyName("authorizerType");
                context.Writer.WriteStringValue(requestObject.AuthorizerType);
            }

            if (requestObject.IsSetProtocolType())
            {
                context.Writer.WritePropertyName("protocolType");
                context.Writer.WriteStringValue(requestObject.ProtocolType);
            }

            if (requestObject.IsSetWorkloadIdentityDetails())
            {
                context.Writer.WritePropertyName("workloadIdentityDetails");
                context.Writer.WriteStartObject();

                var marshaller = WorkloadIdentityDetailsMarshaller.Instance;
                marshaller.Marshall(requestObject.WorkloadIdentityDetails, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetWorkloadIdentityTemplateArn())
            {
                context.Writer.WritePropertyName("workloadIdentityTemplateArn");
                context.Writer.WriteStringValue(requestObject.WorkloadIdentityTemplateArn);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AgentCoreGatewaySourceDetailsMarshaller Instance = new AgentCoreGatewaySourceDetailsMarshaller();
    }
}
