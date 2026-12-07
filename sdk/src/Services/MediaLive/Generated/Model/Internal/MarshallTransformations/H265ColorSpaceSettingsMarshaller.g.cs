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
    /// H265ColorSpaceSettings Marshaller
    /// </summary>
    public partial class H265ColorSpaceSettingsMarshaller : IRequestMarshaller<H265ColorSpaceSettings, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(H265ColorSpaceSettings requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetColorSpacePassthroughSettings())
            {
                context.Writer.WritePropertyName("colorSpacePassthroughSettings");
                context.Writer.WriteStartObject();

                var marshaller = ColorSpacePassthroughSettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.ColorSpacePassthroughSettings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDolbyVision81Settings())
            {
                context.Writer.WritePropertyName("dolbyVision81Settings");
                context.Writer.WriteStartObject();

                var marshaller = DolbyVision81SettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.DolbyVision81Settings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDolbyVision84Settings())
            {
                context.Writer.WritePropertyName("dolbyVision84Settings");
                context.Writer.WriteStartObject();

                var marshaller = DolbyVision84SettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.DolbyVision84Settings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetHdr10Settings())
            {
                context.Writer.WritePropertyName("hdr10Settings");
                context.Writer.WriteStartObject();

                var marshaller = Hdr10SettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.Hdr10Settings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetHlg2020Settings())
            {
                context.Writer.WritePropertyName("hlg2020Settings");
                context.Writer.WriteStartObject();

                var marshaller = Hlg2020SettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.Hlg2020Settings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetRec601Settings())
            {
                context.Writer.WritePropertyName("rec601Settings");
                context.Writer.WriteStartObject();

                var marshaller = Rec601SettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.Rec601Settings, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetRec709Settings())
            {
                context.Writer.WritePropertyName("rec709Settings");
                context.Writer.WriteStartObject();

                var marshaller = Rec709SettingsMarshaller.Instance;
                marshaller.Marshall(requestObject.Rec709Settings, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static H265ColorSpaceSettingsMarshaller Instance = new H265ColorSpaceSettingsMarshaller();
    }
}
