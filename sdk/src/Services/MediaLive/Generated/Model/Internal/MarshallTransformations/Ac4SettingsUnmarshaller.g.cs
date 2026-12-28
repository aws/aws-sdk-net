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
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.MediaLive.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for Ac4Settings Object
    /// </summary>
    public partial class Ac4SettingsUnmarshaller : IJsonUnmarshaller<Ac4Settings, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public Ac4Settings Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new Ac4Settings();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("bitrate", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDoubleUnmarshaller.Instance;
                    unmarshalledObject.Bitrate = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dialogueEnhancementMaxGain", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDoubleUnmarshaller.Instance;
                    unmarshalledObject.DialogueEnhancementMaxGain = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dynamicRangeCompressionFlatPanelTv", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.DynamicRangeCompressionFlatPanelTv = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dynamicRangeCompressionHomeTheater", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.DynamicRangeCompressionHomeTheater = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dynamicRangeCompressionPortableHeadphones", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.DynamicRangeCompressionPortableHeadphones = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("dynamicRangeCompressionPortableSpeakers", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.DynamicRangeCompressionPortableSpeakers = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("heightDownmixGain", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.HeightDownmixGain = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("heightDownmixTarget", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.HeightDownmixTarget = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("loRoCenterMixLevel", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.LoRoCenterMixLevel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("loRoSurroundMixLevel", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.LoRoSurroundMixLevel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ltRtCenterMixLevel", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.LtRtCenterMixLevel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ltRtSurroundMixLevel", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.LtRtSurroundMixLevel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("presentations", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<Ac4Presentation, Ac4PresentationUnmarshaller>(Ac4PresentationUnmarshaller.Instance);
                    unmarshalledObject.Presentations = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("stereoDownmix", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.StereoDownmix = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static Ac4SettingsUnmarshaller _instance = new Ac4SettingsUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static Ac4SettingsUnmarshaller Instance => _instance;
    }
}
