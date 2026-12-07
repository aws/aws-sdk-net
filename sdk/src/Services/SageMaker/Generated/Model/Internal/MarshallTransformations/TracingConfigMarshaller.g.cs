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

using Amazon.SageMaker.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.SageMaker.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// TracingConfig Marshaller
    /// </summary>
    public partial class TracingConfigMarshaller : IRequestMarshaller<TracingConfig, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(TracingConfig requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEnableTracing())
            {
                context.Writer.WritePropertyName("EnableTracing");
                context.Writer.WriteBooleanValue(requestObject.EnableTracing.Value);
            }

            if (requestObject.IsSetInitialSamplingPercentage())
            {
                context.Writer.WritePropertyName("InitialSamplingPercentage");
                context.Writer.WriteNumberValue(requestObject.InitialSamplingPercentage.Value);
            }

            if (requestObject.IsSetKmsKeyId())
            {
                context.Writer.WritePropertyName("KmsKeyId");
                context.Writer.WriteStringValue(requestObject.KmsKeyId);
            }

            if (requestObject.IsSetLargePayloadDeliveryS3Uri())
            {
                context.Writer.WritePropertyName("LargePayloadDeliveryS3Uri");
                context.Writer.WriteStringValue(requestObject.LargePayloadDeliveryS3Uri);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TracingConfigMarshaller Instance = new TracingConfigMarshaller();
    }
}
