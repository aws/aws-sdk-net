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
    /// DetailedObservabilityConfig Marshaller
    /// </summary>
    public partial class DetailedObservabilityConfigMarshaller : IRequestMarshaller<DetailedObservabilityConfig, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(DetailedObservabilityConfig requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDcgmMetrics())
            {
                context.Writer.WritePropertyName("DcgmMetrics");
                context.Writer.WriteStartObject();

                var marshaller = DcgmMetricsMarshaller.Instance;
                marshaller.Marshall(requestObject.DcgmMetrics, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetHostMetrics())
            {
                context.Writer.WritePropertyName("HostMetrics");
                context.Writer.WriteStartObject();

                var marshaller = HostMetricsMarshaller.Instance;
                marshaller.Marshall(requestObject.HostMetrics, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNcclMetrics())
            {
                context.Writer.WritePropertyName("NcclMetrics");
                context.Writer.WriteStartObject();

                var marshaller = NcclMetricsMarshaller.Instance;
                marshaller.Marshall(requestObject.NcclMetrics, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNetworkMetrics())
            {
                context.Writer.WritePropertyName("NetworkMetrics");
                context.Writer.WriteStartObject();

                var marshaller = NetworkMetricsMarshaller.Instance;
                marshaller.Marshall(requestObject.NetworkMetrics, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static DetailedObservabilityConfigMarshaller Instance = new DetailedObservabilityConfigMarshaller();
    }
}
