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

using Amazon.MediaTailor.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.MediaTailor.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// DashNodeProcessorConfiguration Marshaller
    /// </summary>
    public partial class DashNodeProcessorConfigurationMarshaller : IRequestMarshaller<DashNodeProcessorConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(DashNodeProcessorConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetNodeFilter())
            {
                context.Writer.WritePropertyName("NodeFilter");
                context.Writer.WriteStartArray();
                foreach (var requestObjectNodeFilterListValue in requestObject.NodeFilter)
                {
                    context.Writer.WriteStringValue(requestObjectNodeFilterListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetOutput())
            {
                context.Writer.WritePropertyName("Output");
                context.Writer.WriteStartObject();
                foreach (var requestObjectOutputKvp in requestObject.Output)
                {
                    context.Writer.WritePropertyName(requestObjectOutputKvp.Key);
                    var requestObjectOutputValue = requestObjectOutputKvp.Value;
                    context.Writer.WriteStringValue(requestObjectOutputValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetRunCondition())
            {
                context.Writer.WritePropertyName("RunCondition");
                context.Writer.WriteStringValue(requestObject.RunCondition);
            }

            if (requestObject.IsSetRuntime())
            {
                context.Writer.WritePropertyName("Runtime");
                context.Writer.WriteStringValue(requestObject.Runtime);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static DashNodeProcessorConfigurationMarshaller Instance = new DashNodeProcessorConfigurationMarshaller();
    }
}
