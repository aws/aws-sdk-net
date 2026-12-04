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

using Amazon.MediaLive.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.MediaLive.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AbWatermarkingCustomProfile Marshaller
    /// </summary>
    public partial class AbWatermarkingCustomProfileMarshaller : IRequestMarshaller<AbWatermarkingCustomProfile, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AbWatermarkingCustomProfile requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEmbeddingFrequency())
            {
                context.Writer.WritePropertyName("embeddingFrequency");
                if (StringUtils.IsSpecialDoubleValue(requestObject.EmbeddingFrequency.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.EmbeddingFrequency.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.EmbeddingFrequency.Value);
                }
            }

            if (requestObject.IsSetFrequencyMode())
            {
                context.Writer.WritePropertyName("frequencyMode");
                context.Writer.WriteStringValue(requestObject.FrequencyMode);
            }

            if (requestObject.IsSetInitialOffset())
            {
                context.Writer.WritePropertyName("initialOffset");
                context.Writer.WriteNumberValue(requestObject.InitialOffset.Value);
            }

            if (requestObject.IsSetSceneCut())
            {
                context.Writer.WritePropertyName("sceneCut");
                if (StringUtils.IsSpecialDoubleValue(requestObject.SceneCut.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.SceneCut.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.SceneCut.Value);
                }
            }

            if (requestObject.IsSetTargetPsnr())
            {
                context.Writer.WritePropertyName("targetPsnr");
                if (StringUtils.IsSpecialDoubleValue(requestObject.TargetPsnr.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.TargetPsnr.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.TargetPsnr.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AbWatermarkingCustomProfileMarshaller Instance = new AbWatermarkingCustomProfileMarshaller();
    }
}
