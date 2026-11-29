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
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
using System.Buffers;

using Amazon.AppMonetization.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// GetPlanRecommendation Request Marshaller
    /// </summary>
    public partial class GetPlanRecommendationRequestMarshaller : IMarshaller<IRequest, GetPlanRecommendationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetPlanRecommendationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetPlanRecommendationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AppMonetization");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "/plan-recommendation";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetActions())
            {
                context.Writer.WritePropertyName("actions");
                context.Writer.WriteStartArray();
                foreach (var publicRequestActionsListValue in publicRequest.Actions)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = BillableActionMarshaller.Instance;
                    marshaller.Marshall(publicRequestActionsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetAlternatives())
            {
                context.Writer.WritePropertyName("alternatives");
                context.Writer.WriteStartObject();

                var marshaller = AlternativeInputsMarshaller.Instance;
                marshaller.Marshall(publicRequest.Alternatives, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetAppName())
            {
                context.Writer.WritePropertyName("appName");
                context.Writer.WriteStringValue(publicRequest.AppName);
            }
            if (publicRequest.IsSetAppType())
            {
                context.Writer.WritePropertyName("appType");
                context.Writer.WriteStringValue(publicRequest.AppType);
            }
            if (publicRequest.IsSetContext())
            {
                context.Writer.WritePropertyName("context");
                context.Writer.WriteStartObject();

                var marshaller = RequestContextMarshaller.Instance;
                marshaller.Marshall(publicRequest.Context, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetCosts())
            {
                context.Writer.WritePropertyName("costs");
                context.Writer.WriteStartObject();

                var marshaller = CostInputsMarshaller.Instance;
                marshaller.Marshall(publicRequest.Costs, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetFeatures())
            {
                context.Writer.WritePropertyName("features");
                context.Writer.WriteStartObject();

                var marshaller = FeatureScoresMarshaller.Instance;
                marshaller.Marshall(publicRequest.Features, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetHourlyRate())
            {
                context.Writer.WritePropertyName("hourlyRate");
                if (StringUtils.IsSpecialDoubleValue(publicRequest.HourlyRate.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(publicRequest.HourlyRate.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(publicRequest.HourlyRate.Value);
                }
            }
            if (publicRequest.IsSetMarket())
            {
                context.Writer.WritePropertyName("market");
                context.Writer.WriteStartObject();

                var marshaller = MarketInputsMarshaller.Instance;
                marshaller.Marshall(publicRequest.Market, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetPlanOptions())
            {
                context.Writer.WritePropertyName("planOptions");
                context.Writer.WriteStartObject();

                var marshaller = PlanOptionsMarshaller.Instance;
                marshaller.Marshall(publicRequest.PlanOptions, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSegment())
            {
                context.Writer.WritePropertyName("segment");
                context.Writer.WriteStringValue(publicRequest.Segment);
            }
            if (publicRequest.IsSetValueKind())
            {
                context.Writer.WritePropertyName("valueKind");
                context.Writer.WriteStringValue(publicRequest.ValueKind);
            }
            if (publicRequest.IsSetValueShare())
            {
                context.Writer.WritePropertyName("valueShare");
                if (StringUtils.IsSpecialDoubleValue(publicRequest.ValueShare.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(publicRequest.ValueShare.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(publicRequest.ValueShare.Value);
                }
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly GetPlanRecommendationRequestMarshaller _instance = new();

        internal static GetPlanRecommendationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetPlanRecommendationRequestMarshaller Instance => _instance;
    }
}
