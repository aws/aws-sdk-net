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
    /// OpenResponsesEvaluatorModelConfig Marshaller
    /// </summary>
    public partial class OpenResponsesEvaluatorModelConfigMarshaller : IRequestMarshaller<OpenResponsesEvaluatorModelConfig, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OpenResponsesEvaluatorModelConfig requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetMaxOutputTokens())
            {
                context.Writer.WritePropertyName("maxOutputTokens");
                context.Writer.WriteNumberValue(requestObject.MaxOutputTokens.Value);
            }

            if (requestObject.IsSetModelId())
            {
                context.Writer.WritePropertyName("modelId");
                context.Writer.WriteStringValue(requestObject.ModelId);
            }

            if (requestObject.IsSetPromptCachingConfig())
            {
                context.Writer.WritePropertyName("promptCachingConfig");
                context.Writer.WriteStartObject();

                var marshaller = PromptCachingConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.PromptCachingConfig, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetReasoning())
            {
                context.Writer.WritePropertyName("reasoning");
                context.Writer.WriteStartObject();

                var marshaller = ReasoningConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.Reasoning, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTemperature())
            {
                context.Writer.WritePropertyName("temperature");
                if (StringUtils.IsSpecialFloatValue(requestObject.Temperature.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialFloatValue(requestObject.Temperature.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Temperature.Value);
                }
            }

            if (requestObject.IsSetTopP())
            {
                context.Writer.WritePropertyName("topP");
                if (StringUtils.IsSpecialFloatValue(requestObject.TopP.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialFloatValue(requestObject.TopP.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.TopP.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OpenResponsesEvaluatorModelConfigMarshaller Instance = new OpenResponsesEvaluatorModelConfigMarshaller();
    }
}
