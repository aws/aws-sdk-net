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

using Amazon.Connect.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.Connect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateMetricContent Request Marshaller
    /// </summary>
    public partial class UpdateMetricContentRequestMarshaller : IMarshaller<IRequest, UpdateMetricContentRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateMetricContentRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateMetricContentRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Connect");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-08-08";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetInstanceId())
            {
                throw new AmazonConnectException("Request object does not have required field InstanceId set");
            }
            request.AddPathResource("{InstanceId}", StringUtils.FromString(publicRequest.InstanceId));

            if (!publicRequest.IsSetMetricId())
            {
                throw new AmazonConnectException("Request object does not have required field MetricId set");
            }
            request.AddPathResource("{MetricId}", StringUtils.FromString(publicRequest.MetricId));

            request.ResourcePath = "/metrics/definitions/{InstanceId}/{MetricId}/content";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetMetricCalculation())
            {
                context.Writer.WritePropertyName("MetricCalculation");
                context.Writer.WriteStartObject();

                var marshaller = MetricCalculationMarshaller.Instance;
                marshaller.Marshall(publicRequest.MetricCalculation, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetPositiveTrendIndicator())
            {
                context.Writer.WritePropertyName("PositiveTrendIndicator");
                context.Writer.WriteStringValue(publicRequest.PositiveTrendIndicator);
            }
            if (publicRequest.IsSetPrimaryEventSource())
            {
                context.Writer.WritePropertyName("PrimaryEventSource");
                context.Writer.WriteStringValue(publicRequest.PrimaryEventSource);
            }
            if (publicRequest.IsSetRelatedEventSources())
            {
                context.Writer.WritePropertyName("RelatedEventSources");
                context.Writer.WriteStartArray();
                foreach (var publicRequestRelatedEventSourcesListValue in publicRequest.RelatedEventSources)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = RelatedEventSourceMarshaller.Instance;
                    marshaller.Marshall(publicRequestRelatedEventSourcesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetUnit())
            {
                context.Writer.WritePropertyName("Unit");
                context.Writer.WriteStringValue(publicRequest.Unit);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateMetricContentRequestMarshaller _instance = new();

        internal static UpdateMetricContentRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateMetricContentRequestMarshaller Instance => _instance;
    }
}
