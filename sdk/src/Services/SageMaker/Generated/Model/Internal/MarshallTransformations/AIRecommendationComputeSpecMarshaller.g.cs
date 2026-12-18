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
    /// AIRecommendationComputeSpec Marshaller
    /// </summary>
    public partial class AIRecommendationComputeSpecMarshaller : IRequestMarshaller<AIRecommendationComputeSpec, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AIRecommendationComputeSpec requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCapacityReservationConfig())
            {
                context.Writer.WritePropertyName("CapacityReservationConfig");
                context.Writer.WriteStartObject();

                var marshaller = AICapacityReservationConfigMarshaller.Instance;
                marshaller.Marshall(requestObject.CapacityReservationConfig, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetClusterConfig())
            {
                context.Writer.WritePropertyName("ClusterConfig");
                context.Writer.WriteStartObject();

                var marshaller = AIRecommendationClusterConfigMarshaller.Instance;
                marshaller.Marshall(requestObject.ClusterConfig, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetInstanceTypes())
            {
                context.Writer.WritePropertyName("InstanceTypes");
                context.Writer.WriteStartArray();
                foreach (var requestObjectInstanceTypesListValue in requestObject.InstanceTypes)
                {
                    context.Writer.WriteStringValue(requestObjectInstanceTypesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetResourceLimits())
            {
                context.Writer.WritePropertyName("ResourceLimits");
                context.Writer.WriteStartObject();

                var marshaller = AIRecommendationResourceLimitsMarshaller.Instance;
                marshaller.Marshall(requestObject.ResourceLimits, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AIRecommendationComputeSpecMarshaller Instance = new AIRecommendationComputeSpecMarshaller();
    }
}
