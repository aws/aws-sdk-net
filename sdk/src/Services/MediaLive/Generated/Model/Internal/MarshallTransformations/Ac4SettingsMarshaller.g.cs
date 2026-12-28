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
    /// Ac4Settings Marshaller
    /// </summary>
    public partial class Ac4SettingsMarshaller : IRequestMarshaller<Ac4Settings, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Ac4Settings requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBitrate())
            {
                context.Writer.WritePropertyName("bitrate");
                if (StringUtils.IsSpecialDoubleValue(requestObject.Bitrate.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.Bitrate.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Bitrate.Value);
                }
            }

            if (requestObject.IsSetDialogueEnhancementMaxGain())
            {
                context.Writer.WritePropertyName("dialogueEnhancementMaxGain");
                if (StringUtils.IsSpecialDoubleValue(requestObject.DialogueEnhancementMaxGain.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.DialogueEnhancementMaxGain.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.DialogueEnhancementMaxGain.Value);
                }
            }

            if (requestObject.IsSetDynamicRangeCompressionFlatPanelTv())
            {
                context.Writer.WritePropertyName("dynamicRangeCompressionFlatPanelTv");
                context.Writer.WriteStringValue(requestObject.DynamicRangeCompressionFlatPanelTv);
            }

            if (requestObject.IsSetDynamicRangeCompressionHomeTheater())
            {
                context.Writer.WritePropertyName("dynamicRangeCompressionHomeTheater");
                context.Writer.WriteStringValue(requestObject.DynamicRangeCompressionHomeTheater);
            }

            if (requestObject.IsSetDynamicRangeCompressionPortableHeadphones())
            {
                context.Writer.WritePropertyName("dynamicRangeCompressionPortableHeadphones");
                context.Writer.WriteStringValue(requestObject.DynamicRangeCompressionPortableHeadphones);
            }

            if (requestObject.IsSetDynamicRangeCompressionPortableSpeakers())
            {
                context.Writer.WritePropertyName("dynamicRangeCompressionPortableSpeakers");
                context.Writer.WriteStringValue(requestObject.DynamicRangeCompressionPortableSpeakers);
            }

            if (requestObject.IsSetHeightDownmixGain())
            {
                context.Writer.WritePropertyName("heightDownmixGain");
                context.Writer.WriteStringValue(requestObject.HeightDownmixGain);
            }

            if (requestObject.IsSetHeightDownmixTarget())
            {
                context.Writer.WritePropertyName("heightDownmixTarget");
                context.Writer.WriteStringValue(requestObject.HeightDownmixTarget);
            }

            if (requestObject.IsSetLoRoCenterMixLevel())
            {
                context.Writer.WritePropertyName("loRoCenterMixLevel");
                context.Writer.WriteStringValue(requestObject.LoRoCenterMixLevel);
            }

            if (requestObject.IsSetLoRoSurroundMixLevel())
            {
                context.Writer.WritePropertyName("loRoSurroundMixLevel");
                context.Writer.WriteStringValue(requestObject.LoRoSurroundMixLevel);
            }

            if (requestObject.IsSetLtRtCenterMixLevel())
            {
                context.Writer.WritePropertyName("ltRtCenterMixLevel");
                context.Writer.WriteStringValue(requestObject.LtRtCenterMixLevel);
            }

            if (requestObject.IsSetLtRtSurroundMixLevel())
            {
                context.Writer.WritePropertyName("ltRtSurroundMixLevel");
                context.Writer.WriteStringValue(requestObject.LtRtSurroundMixLevel);
            }

            if (requestObject.IsSetPresentations())
            {
                context.Writer.WritePropertyName("presentations");
                context.Writer.WriteStartArray();
                foreach (var requestObjectPresentationsListValue in requestObject.Presentations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = Ac4PresentationMarshaller.Instance;
                    marshaller.Marshall(requestObjectPresentationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetStereoDownmix())
            {
                context.Writer.WritePropertyName("stereoDownmix");
                context.Writer.WriteStringValue(requestObject.StereoDownmix);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static Ac4SettingsMarshaller Instance = new Ac4SettingsMarshaller();
    }
}
