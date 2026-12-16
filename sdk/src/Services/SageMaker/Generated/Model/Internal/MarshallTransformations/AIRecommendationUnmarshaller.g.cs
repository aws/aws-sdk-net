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
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.SageMaker.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for AIRecommendation Object
    /// </summary>
    public partial class AIRecommendationUnmarshaller : IJsonUnmarshaller<AIRecommendation, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public AIRecommendation Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new AIRecommendation();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("AIBenchmarkJobArn", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.AIBenchmarkJobArn = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("AdapterDetails", targetDepth, ref reader))
                {
                    var unmarshaller = AIRecommendationAdapterDetailsUnmarshaller.Instance;
                    unmarshalledObject.AdapterDetails = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("DeploymentConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = AIRecommendationDeploymentConfigurationUnmarshaller.Instance;
                    unmarshalledObject.DeploymentConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("EstimatedCost", targetDepth, ref reader))
                {
                    var unmarshaller = AIRecommendationEstimatedCostUnmarshaller.Instance;
                    unmarshalledObject.EstimatedCost = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ExpectedPerformance", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<AIRecommendationPerformanceMetric, AIRecommendationPerformanceMetricUnmarshaller>(AIRecommendationPerformanceMetricUnmarshaller.Instance);
                    unmarshalledObject.ExpectedPerformance = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ModelDetails", targetDepth, ref reader))
                {
                    var unmarshaller = AIRecommendationModelDetailsUnmarshaller.Instance;
                    unmarshalledObject.ModelDetails = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("OptimizationDetails", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<AIRecommendationOptimizationDetail, AIRecommendationOptimizationDetailUnmarshaller>(AIRecommendationOptimizationDetailUnmarshaller.Instance);
                    unmarshalledObject.OptimizationDetails = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("RecommendationDescription", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.RecommendationDescription = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("TargetEvaluations", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<AIRecommendationTargetEvaluation, AIRecommendationTargetEvaluationUnmarshaller>(AIRecommendationTargetEvaluationUnmarshaller.Instance);
                    unmarshalledObject.TargetEvaluations = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static AIRecommendationUnmarshaller _instance = new AIRecommendationUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AIRecommendationUnmarshaller Instance => _instance;
    }
}
