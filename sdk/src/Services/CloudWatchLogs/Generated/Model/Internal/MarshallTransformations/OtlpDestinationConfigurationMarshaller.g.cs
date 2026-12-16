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

using Amazon.CloudWatchLogs.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchLogs.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// OtlpDestinationConfiguration Marshaller
    /// </summary>
    public partial class OtlpDestinationConfigurationMarshaller : IRequestMarshaller<OtlpDestinationConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OtlpDestinationConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAuthentication())
            {
                context.Writer.WritePropertyName("authentication");
                context.Writer.WriteStartObject();

                var marshaller = HttpAuthenticationMarshaller.Instance;
                marshaller.Marshall(requestObject.Authentication, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetEndpoint())
            {
                context.Writer.WritePropertyName("endpoint");
                context.Writer.WriteStringValue(requestObject.Endpoint);
            }

            if (requestObject.IsSetHeaders())
            {
                context.Writer.WritePropertyName("headers");
                context.Writer.WriteStartObject();
                foreach (var requestObjectHeadersKvp in requestObject.Headers)
                {
                    context.Writer.WritePropertyName(requestObjectHeadersKvp.Key);
                    var requestObjectHeadersValue = requestObjectHeadersKvp.Value;
                    context.Writer.WriteStringValue(requestObjectHeadersValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetLogsEndpoint())
            {
                context.Writer.WritePropertyName("logsEndpoint");
                context.Writer.WriteStringValue(requestObject.LogsEndpoint);
            }

            if (requestObject.IsSetMaxPayloadSizeInBytes())
            {
                context.Writer.WritePropertyName("maxPayloadSizeInBytes");
                context.Writer.WriteNumberValue(requestObject.MaxPayloadSizeInBytes.Value);
            }

            if (requestObject.IsSetTracesEndpoint())
            {
                context.Writer.WritePropertyName("tracesEndpoint");
                context.Writer.WriteStringValue(requestObject.TracesEndpoint);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OtlpDestinationConfigurationMarshaller Instance = new OtlpDestinationConfigurationMarshaller();
    }
}
