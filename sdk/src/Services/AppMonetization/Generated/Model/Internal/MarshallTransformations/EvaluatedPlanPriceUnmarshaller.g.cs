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

using Amazon.AppMonetization.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for EvaluatedPlanPrice Object
    /// </summary>
    public partial class EvaluatedPlanPriceUnmarshaller : IJsonUnmarshaller<EvaluatedPlanPrice, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public EvaluatedPlanPrice Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new EvaluatedPlanPrice();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("creditPacks", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<RecommendedCreditPack, RecommendedCreditPackUnmarshaller>(RecommendedCreditPackUnmarshaller.Instance);
                    unmarshalledObject.CreditPacks = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("monthlyProfit", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.MonthlyProfit = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("paidShare", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDoubleUnmarshaller.Instance;
                    unmarshalledObject.PaidShare = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("planCode", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PlanCode = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("plans", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<RecommendedPlan, RecommendedPlanUnmarshaller>(RecommendedPlanUnmarshaller.Instance);
                    unmarshalledObject.Plans = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("price", targetDepth, ref reader))
                {
                    var unmarshaller = PriceUnmarshaller.Instance;
                    unmarshalledObject.Price = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("verdict", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Verdict = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static EvaluatedPlanPriceUnmarshaller _instance = new EvaluatedPlanPriceUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static EvaluatedPlanPriceUnmarshaller Instance => _instance;
    }
}
