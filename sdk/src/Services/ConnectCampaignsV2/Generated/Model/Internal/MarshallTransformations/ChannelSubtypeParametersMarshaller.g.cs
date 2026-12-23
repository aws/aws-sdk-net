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

using Amazon.ConnectCampaignsV2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.ConnectCampaignsV2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ChannelSubtypeParameters Marshaller
    /// </summary>
    public partial class ChannelSubtypeParametersMarshaller : IRequestMarshaller<ChannelSubtypeParameters, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ChannelSubtypeParameters requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEmail())
            {
                context.Writer.WritePropertyName("email");
                context.Writer.WriteStartObject();

                var marshaller = EmailChannelSubtypeParametersMarshaller.Instance;
                marshaller.Marshall(requestObject.Email, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSms())
            {
                context.Writer.WritePropertyName("sms");
                context.Writer.WriteStartObject();

                var marshaller = SmsChannelSubtypeParametersMarshaller.Instance;
                marshaller.Marshall(requestObject.Sms, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTask())
            {
                context.Writer.WritePropertyName("task");
                context.Writer.WriteStartObject();

                var marshaller = TaskChannelSubtypeParametersMarshaller.Instance;
                marshaller.Marshall(requestObject.Task, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTelephony())
            {
                context.Writer.WritePropertyName("telephony");
                context.Writer.WriteStartObject();

                var marshaller = TelephonyChannelSubtypeParametersMarshaller.Instance;
                marshaller.Marshall(requestObject.Telephony, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetWhatsApp())
            {
                context.Writer.WritePropertyName("whatsApp");
                context.Writer.WriteStartObject();

                var marshaller = WhatsAppChannelSubtypeParametersMarshaller.Instance;
                marshaller.Marshall(requestObject.WhatsApp, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ChannelSubtypeParametersMarshaller Instance = new ChannelSubtypeParametersMarshaller();
    }
}
