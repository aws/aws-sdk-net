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

using Amazon.MediaConvert.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.MediaConvert.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// MxfSettings Marshaller
    /// </summary>
    public partial class MxfSettingsMarshaller : IRequestMarshaller<MxfSettings, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(MxfSettings requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAfdSignaling())
            {
                context.Writer.WritePropertyName("afdSignaling");
                context.Writer.WriteStringValue(requestObject.AfdSignaling);
            }

            if (requestObject.IsSetAs10ProfileSettings())
            {
                context.Writer.WritePropertyName("as10ProfileSettings");
                context.Writer.WriteStartObject();

                var marshaller = MxfAs10ProfileSettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.As10ProfileSettings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetProfile())
            {
                context.Writer.WritePropertyName("profile");
                context.Writer.WriteStringValue(requestObject.Profile);
            }

            if (requestObject.IsSetUncompressedAudioWrapping())
            {
                context.Writer.WritePropertyName("uncompressedAudioWrapping");
                context.Writer.WriteStringValue(requestObject.UncompressedAudioWrapping);
            }

            if (requestObject.IsSetXavcProfileSettings())
            {
                context.Writer.WritePropertyName("xavcProfileSettings");
                context.Writer.WriteStartObject();

                var marshaller = MxfXavcProfileSettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.XavcProfileSettings, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static MxfSettingsMarshaller Instance = new MxfSettingsMarshaller();
    }
}
