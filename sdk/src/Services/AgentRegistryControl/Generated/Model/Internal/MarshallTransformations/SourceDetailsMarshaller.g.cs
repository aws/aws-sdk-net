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
    /// SourceDetails Marshaller
    /// </summary>
    public partial class SourceDetailsMarshaller : IRequestMarshaller<SourceDetails, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SourceDetails requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAgentcoreGateway())
            {
                context.Writer.WritePropertyName("agentcoreGateway");
                context.Writer.WriteStartObject();

                var marshaller = AgentCoreGatewaySourceDetailsMarshaller.Instance;
                marshaller.Marshall(requestObject.AgentcoreGateway, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetAgentcoreRuntime())
            {
                context.Writer.WritePropertyName("agentcoreRuntime");
                context.Writer.WriteStartObject();

                var marshaller = AgentCoreRuntimeSourceDetailsMarshaller.Instance;
                marshaller.Marshall(requestObject.AgentcoreRuntime, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDevopsAgentAgentSpace())
            {
                context.Writer.WritePropertyName("devopsAgentAgentSpace");
                context.Writer.WriteStartObject();

                var marshaller = DevOpsAgentAgentSpaceSourceDetailsMarshaller.Instance;
                marshaller.Marshall(requestObject.DevopsAgentAgentSpace, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetEksDeployment())
            {
                context.Writer.WritePropertyName("eksDeployment");
                context.Writer.WriteStartObject();

                var marshaller = EksDeploymentSourceDetailsMarshaller.Instance;
                marshaller.Marshall(requestObject.EksDeployment, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetQuickAgent())
            {
                context.Writer.WritePropertyName("quickAgent");
                context.Writer.WriteStartObject();

                var marshaller = QuickAgentSourceDetailsMarshaller.Instance;
                marshaller.Marshall(requestObject.QuickAgent, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SourceDetailsMarshaller Instance = new SourceDetailsMarshaller();
    }
}
