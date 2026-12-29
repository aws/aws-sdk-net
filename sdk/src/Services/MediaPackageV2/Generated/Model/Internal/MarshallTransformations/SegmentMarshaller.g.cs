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

using Amazon.MediaPackageV2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.MediaPackageV2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Segment Marshaller
    /// </summary>
    public partial class SegmentMarshaller : IRequestMarshaller<Segment, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Segment requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEncryption())
            {
                context.Writer.WritePropertyName("Encryption");
                context.Writer.WriteStartObject();

                var marshaller = EncryptionMarshaller.Instance;
                marshaller.Marshall(requestObject.Encryption, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetIncludeIframeOnlyStreams())
            {
                context.Writer.WritePropertyName("IncludeIframeOnlyStreams");
                context.Writer.WriteBooleanValue(requestObject.IncludeIframeOnlyStreams.Value);
            }

            if (requestObject.IsSetOutputTimestampMode())
            {
                context.Writer.WritePropertyName("OutputTimestampMode");
                context.Writer.WriteStringValue(requestObject.OutputTimestampMode);
            }

            if (requestObject.IsSetScte())
            {
                context.Writer.WritePropertyName("Scte");
                context.Writer.WriteStartObject();

                var marshaller = ScteMarshaller.Instance;
                marshaller.Marshall(requestObject.Scte, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSegmentDurationSeconds())
            {
                context.Writer.WritePropertyName("SegmentDurationSeconds");
                context.Writer.WriteNumberValue(requestObject.SegmentDurationSeconds.Value);
            }

            if (requestObject.IsSetSegmentName())
            {
                context.Writer.WritePropertyName("SegmentName");
                context.Writer.WriteStringValue(requestObject.SegmentName);
            }

            if (requestObject.IsSetTsId3Configuration())
            {
                context.Writer.WritePropertyName("TsId3Configuration");
                context.Writer.WriteStartObject();

                var marshaller = TsId3ConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.TsId3Configuration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTsIncludeDvbSubtitles())
            {
                context.Writer.WritePropertyName("TsIncludeDvbSubtitles");
                context.Writer.WriteBooleanValue(requestObject.TsIncludeDvbSubtitles.Value);
            }

            if (requestObject.IsSetTsUseAudioRenditionGroup())
            {
                context.Writer.WritePropertyName("TsUseAudioRenditionGroup");
                context.Writer.WriteBooleanValue(requestObject.TsUseAudioRenditionGroup.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SegmentMarshaller Instance = new SegmentMarshaller();
    }
}
