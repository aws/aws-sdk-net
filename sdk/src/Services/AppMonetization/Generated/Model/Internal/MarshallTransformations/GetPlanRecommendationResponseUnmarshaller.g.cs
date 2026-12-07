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
using System.Globalization;
using Amazon.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for GetPlanRecommendation operation.
    /// </summary>
    public partial class GetPlanRecommendationResponseUnmarshaller : JsonResponseUnmarshaller
    {
        /// <summary>
        /// Unmarshaller the response from the service to the response class.
        /// </summary>
        public override AmazonWebServiceResponse Unmarshall(JsonUnmarshallerContext context)
        {
            var unmarshalledObject = new GetPlanRecommendationResponse();
            var reader = new StreamingUtf8JsonReader(context.Stream, AWSConfigs.StreamingUtf8JsonReaderBufferSize ?? 4096, context.JsonMaxDepth);

            context.Read(ref reader);
            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("alternatives", targetDepth, ref reader))
                {
                    var unmarshaller = AlternativesOutcomeUnmarshaller.Instance;
                    unmarshalledObject.Alternatives = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("analysis", targetDepth, ref reader))
                {
                    var unmarshaller = PricingAnalysisUnmarshaller.Instance;
                    unmarshalledObject.Analysis = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("basis", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Basis = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("confidence", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Confidence = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("confidenceReason", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.ConfidenceReason = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("costs", targetDepth, ref reader))
                {
                    var unmarshaller = CostOutcomeUnmarshaller.Instance;
                    unmarshalledObject.Costs = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("creditPacks", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<RecommendedCreditPack, RecommendedCreditPackUnmarshaller>(RecommendedCreditPackUnmarshaller.Instance);
                    unmarshalledObject.CreditPacks = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("details", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Details = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("planOptions", targetDepth, ref reader))
                {
                    var unmarshaller = PlanOptionsOutcomeUnmarshaller.Instance;
                    unmarshalledObject.PlanOptions = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("plans", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<RecommendedPlan, RecommendedPlanUnmarshaller>(RecommendedPlanUnmarshaller.Instance);
                    unmarshalledObject.Plans = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("pricingModel", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.PricingModel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("recommendationVersion", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.RecommendationVersion = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("recommendedPrice", targetDepth, ref reader))
                {
                    var unmarshaller = PriceUnmarshaller.Instance;
                    unmarshalledObject.RecommendedPrice = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("recommendedPriceRange", targetDepth, ref reader))
                {
                    var unmarshaller = PriceRangeUnmarshaller.Instance;
                    unmarshalledObject.RecommendedPriceRange = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("summary", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Summary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("unitPrices", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<UnitPrice, UnitPriceUnmarshaller>(UnitPriceUnmarshaller.Instance);
                    unmarshalledObject.UnitPrices = unmarshaller.Unmarshall(context, ref reader);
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

        /// <summary>
        /// Unmarshall error response to exception.
        /// </summary>
        public override AmazonServiceException UnmarshallException(JsonUnmarshallerContext context, Exception innerException, HttpStatusCode statusCode)
        {
            var reader = new StreamingUtf8JsonReader(context.Stream, AWSConfigs.StreamingUtf8JsonReaderBufferSize ?? 4096, context.JsonMaxDepth);
            var errorResponse = JsonErrorResponseUnmarshaller.GetInstance().Unmarshall(context, ref reader);

            errorResponse.InnerException = innerException;
            errorResponse.StatusCode = statusCode;

            var responseBodyBytes = context.GetResponseBodyBytes();

            using (var streamCopy = new MemoryStream(responseBodyBytes))
            {
                using (var contextCopy = new JsonUnmarshallerContext(streamCopy, false, context.ResponseData))
                {
                    var readerCopy = new StreamingUtf8JsonReader(streamCopy, AWSConfigs.StreamingUtf8JsonReaderBufferSize ?? 4096, context.JsonMaxDepth);
                    if (errorResponse.Code != null && errorResponse.Code.Equals("AccessDeniedException"))
                    {
                        return AccessDeniedExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse, ref readerCopy);
                    }
                    if (errorResponse.Code != null && errorResponse.Code.Equals("InternalServerException"))
                    {
                        return InternalServerExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse, ref readerCopy);
                    }
                    if (errorResponse.Code != null && errorResponse.Code.Equals("ThrottlingException"))
                    {
                        return ThrottlingExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse, ref readerCopy);
                    }
                    if (errorResponse.Code != null && errorResponse.Code.Equals("ValidationException"))
                    {
                        return ValidationExceptionUnmarshaller.Instance.Unmarshall(contextCopy, errorResponse, ref readerCopy);
                    }
                }
            }
            return new AmazonAppMonetizationException(errorResponse.Message, errorResponse.InnerException, errorResponse.Type, errorResponse.Code, errorResponse.RequestId, errorResponse.StatusCode);
        }

        private static GetPlanRecommendationResponseUnmarshaller _instance = new GetPlanRecommendationResponseUnmarshaller();

        internal static GetPlanRecommendationResponseUnmarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetPlanRecommendationResponseUnmarshaller Instance => _instance;
    }
}
