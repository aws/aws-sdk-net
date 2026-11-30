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

using Amazon.QConnect.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.QConnect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// OrchestrationAIAgentConfiguration Marshaller
    /// </summary>
    public partial class OrchestrationAIAgentConfigurationMarshaller : IRequestMarshaller<OrchestrationAIAgentConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OrchestrationAIAgentConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetConnectInstanceArn())
            {
                context.Writer.WritePropertyName("connectInstanceArn");
                context.Writer.WriteStringValue(requestObject.ConnectInstanceArn);
            }

            if (requestObject.IsSetContextConfiguration())
            {
                context.Writer.WritePropertyName("contextConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ContextConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.ContextConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetInputSchemas())
            {
                context.Writer.WritePropertyName("inputSchemas");
                context.Writer.WriteStartArray();
                foreach (var requestObjectInputSchemasListValue in requestObject.InputSchemas)
                {
                    Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(context.Writer, requestObjectInputSchemasListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetLocale())
            {
                context.Writer.WritePropertyName("locale");
                context.Writer.WriteStringValue(requestObject.Locale);
            }

            if (requestObject.IsSetMultiAgentConfigurations())
            {
                context.Writer.WritePropertyName("multiAgentConfigurations");
                context.Writer.WriteStartArray();
                foreach (var requestObjectMultiAgentConfigurationsListValue in requestObject.MultiAgentConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = MultiAgentConfigurationMarshaller.Instance;
                    marshaller.Marshall(requestObjectMultiAgentConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetOrchestrationAIGuardrailId())
            {
                context.Writer.WritePropertyName("orchestrationAIGuardrailId");
                context.Writer.WriteStringValue(requestObject.OrchestrationAIGuardrailId);
            }

            if (requestObject.IsSetOrchestrationAIPromptId())
            {
                context.Writer.WritePropertyName("orchestrationAIPromptId");
                context.Writer.WriteStringValue(requestObject.OrchestrationAIPromptId);
            }

            if (requestObject.IsSetOutputSchemas())
            {
                context.Writer.WritePropertyName("outputSchemas");
                context.Writer.WriteStartArray();
                foreach (var requestObjectOutputSchemasListValue in requestObject.OutputSchemas)
                {
                    Amazon.Runtime.Documents.Internal.Transform.DocumentMarshaller.Instance.Write(context.Writer, requestObjectOutputSchemasListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetToolConfigurations())
            {
                context.Writer.WritePropertyName("toolConfigurations");
                context.Writer.WriteStartArray();
                foreach (var requestObjectToolConfigurationsListValue in requestObject.ToolConfigurations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = ToolConfigurationMarshaller.Instance;
                    marshaller.Marshall(requestObjectToolConfigurationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OrchestrationAIAgentConfigurationMarshaller Instance = new OrchestrationAIAgentConfigurationMarshaller();
    }
}
