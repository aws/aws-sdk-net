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
    /// PutThirdPartyCost Request Marshaller
    /// </summary>
    public partial class PutThirdPartyCostRequestMarshaller : IMarshaller<IRequest, PutThirdPartyCostRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutThirdPartyCostRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutThirdPartyCostRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AppMonetization");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetAppId())
            {
                throw new AmazonAppMonetizationException("Request object does not have required field AppId set");
            }
            request.AddPathResource("{appId}", StringUtils.FromString(publicRequest.AppId));

            request.ResourcePath = "/apps/{appId}/third-party-cost";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAmount())
            {
                context.Writer.WritePropertyName("amount");
                context.Writer.WriteStringValue(publicRequest.Amount);
            }
            if (publicRequest.IsSetClientToken())
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(publicRequest.ClientToken);
            }
            else
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetCostId())
            {
                context.Writer.WritePropertyName("costId");
                context.Writer.WriteStringValue(publicRequest.CostId);
            }
            if (publicRequest.IsSetCurrency())
            {
                context.Writer.WritePropertyName("currency");
                context.Writer.WriteStringValue(publicRequest.Currency);
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetEffectiveFrom())
            {
                context.Writer.WritePropertyName("effectiveFrom");
                context.Writer.WriteStringValue(publicRequest.EffectiveFrom);
            }
            if (publicRequest.IsSetEffectiveTo())
            {
                context.Writer.WritePropertyName("effectiveTo");
                context.Writer.WriteStringValue(publicRequest.EffectiveTo);
            }
            if (publicRequest.IsSetFrequency())
            {
                context.Writer.WritePropertyName("frequency");
                context.Writer.WriteStringValue(publicRequest.Frequency);
            }
            if (publicRequest.IsSetLabel())
            {
                context.Writer.WritePropertyName("label");
                context.Writer.WriteStringValue(publicRequest.Label);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutThirdPartyCostRequestMarshaller _instance = new();

        internal static PutThirdPartyCostRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutThirdPartyCostRequestMarshaller Instance => _instance;
    }
}
