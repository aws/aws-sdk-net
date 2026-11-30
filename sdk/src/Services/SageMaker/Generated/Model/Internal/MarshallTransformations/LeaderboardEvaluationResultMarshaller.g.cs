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
    /// LeaderboardEvaluationResult Marshaller
    /// </summary>
    public partial class LeaderboardEvaluationResultMarshaller : IRequestMarshaller<LeaderboardEvaluationResult, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(LeaderboardEvaluationResult requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCriterionName())
            {
                context.Writer.WritePropertyName("CriterionName");
                context.Writer.WriteStringValue(requestObject.CriterionName);
            }

            if (requestObject.IsSetIngestedAt())
            {
                context.Writer.WritePropertyName("IngestedAt");
                context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(requestObject.IngestedAt.Value));
            }

            if (requestObject.IsSetMetrics())
            {
                context.Writer.WritePropertyName("Metrics");
                context.Writer.WriteStartObject();
                foreach (var requestObjectMetricsKvp in requestObject.Metrics)
                {
                    context.Writer.WritePropertyName(requestObjectMetricsKvp.Key);
                    var requestObjectMetricsValue = requestObjectMetricsKvp.Value;
                    context.Writer.WriteNumberValue(requestObjectMetricsValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetProducer())
            {
                context.Writer.WritePropertyName("Producer");
                context.Writer.WriteStringValue(requestObject.Producer);
            }

            if (requestObject.IsSetRecordedAt())
            {
                context.Writer.WritePropertyName("RecordedAt");
                context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(requestObject.RecordedAt.Value));
            }

            if (requestObject.IsSetReferences())
            {
                context.Writer.WritePropertyName("References");
                context.Writer.WriteStartObject();
                foreach (var requestObjectReferencesKvp in requestObject.References)
                {
                    context.Writer.WritePropertyName(requestObjectReferencesKvp.Key);
                    var requestObjectReferencesValue = requestObjectReferencesKvp.Value;
                    context.Writer.WriteStringValue(requestObjectReferencesValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSourceId())
            {
                context.Writer.WritePropertyName("SourceId");
                context.Writer.WriteStringValue(requestObject.SourceId);
            }

            if (requestObject.IsSetSourceUrl())
            {
                context.Writer.WritePropertyName("SourceUrl");
                context.Writer.WriteStringValue(requestObject.SourceUrl);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static LeaderboardEvaluationResultMarshaller Instance = new LeaderboardEvaluationResultMarshaller();
    }
}
