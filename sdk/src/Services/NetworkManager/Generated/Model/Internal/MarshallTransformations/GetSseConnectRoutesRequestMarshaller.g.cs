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

using Amazon.NetworkManager.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.NetworkManager.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// GetSseConnectRoutes Request Marshaller
    /// </summary>
    public partial class GetSseConnectRoutesRequestMarshaller : IMarshaller<IRequest, GetSseConnectRoutesRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetSseConnectRoutesRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetSseConnectRoutesRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.NetworkManager");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2019-07-05";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetSseConnectId())
            {
                throw new AmazonNetworkManagerException("Request object does not have required field SseConnectId set");
            }
            request.AddPathResource("{SseConnectId}", StringUtils.FromString(publicRequest.SseConnectId));

            request.ResourcePath = "/sse-connects/{SseConnectId}/routes";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetDestinationFilters())
            {
                context.Writer.WritePropertyName("DestinationFilters");
                context.Writer.WriteStartObject();
                foreach (var publicRequestDestinationFiltersKvp in publicRequest.DestinationFilters)
                {
                    context.Writer.WritePropertyName(publicRequestDestinationFiltersKvp.Key);
                    var publicRequestDestinationFiltersValue = publicRequestDestinationFiltersKvp.Value;
                    context.Writer.WriteStartArray();
                    foreach (var publicRequestDestinationFiltersValueListValue in publicRequestDestinationFiltersValue)
                    {
                        context.Writer.WriteStringValue(publicRequestDestinationFiltersValueListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetExactCidrMatches())
            {
                context.Writer.WritePropertyName("ExactCidrMatches");
                context.Writer.WriteStartArray();
                foreach (var publicRequestExactCidrMatchesListValue in publicRequest.ExactCidrMatches)
                {
                    context.Writer.WriteStringValue(publicRequestExactCidrMatchesListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetMaxResults())
            {
                context.Writer.WritePropertyName("MaxResults");
                context.Writer.WriteNumberValue(publicRequest.MaxResults.Value);
            }
            if (publicRequest.IsSetNextToken())
            {
                context.Writer.WritePropertyName("NextToken");
                context.Writer.WriteStringValue(publicRequest.NextToken);
            }
            if (publicRequest.IsSetRegionName())
            {
                context.Writer.WritePropertyName("RegionName");
                context.Writer.WriteStringValue(publicRequest.RegionName);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly GetSseConnectRoutesRequestMarshaller _instance = new();

        internal static GetSseConnectRoutesRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetSseConnectRoutesRequestMarshaller Instance => _instance;
    }
}
