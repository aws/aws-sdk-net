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
    /// AIRecommendationClusterConfig Marshaller
    /// </summary>
    public partial class AIRecommendationClusterConfigMarshaller : IRequestMarshaller<AIRecommendationClusterConfig, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AIRecommendationClusterConfig requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetClusterArn())
            {
                context.Writer.WritePropertyName("ClusterArn");
                context.Writer.WriteStringValue(requestObject.ClusterArn);
            }

            if (requestObject.IsSetComputeAllowance())
            {
                context.Writer.WritePropertyName("ComputeAllowance");
                context.Writer.WriteStartObject();

                var marshaller = AIRecommendationComputeAllowanceMarshaller.Instance;
                marshaller.Marshall(requestObject.ComputeAllowance, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNamespace())
            {
                context.Writer.WritePropertyName("Namespace");
                context.Writer.WriteStringValue(requestObject.Namespace);
            }

            if (requestObject.IsSetPriorityClassName())
            {
                context.Writer.WritePropertyName("PriorityClassName");
                context.Writer.WriteStringValue(requestObject.PriorityClassName);
            }

            if (requestObject.IsSetQueueName())
            {
                context.Writer.WritePropertyName("QueueName");
                context.Writer.WriteStringValue(requestObject.QueueName);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AIRecommendationClusterConfigMarshaller Instance = new AIRecommendationClusterConfigMarshaller();
    }
}
