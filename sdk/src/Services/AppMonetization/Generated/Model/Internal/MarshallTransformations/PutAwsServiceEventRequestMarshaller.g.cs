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
    /// PutAwsServiceEvent Request Marshaller
    /// </summary>
    public partial class PutAwsServiceEventRequestMarshaller : IMarshaller<IRequest, PutAwsServiceEventRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutAwsServiceEventRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutAwsServiceEventRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AppMonetization");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            if (string.IsNullOrEmpty(publicRequest.Scope))
            {
                throw new AmazonAppMonetizationException("Request object does not have required field Scope set");
            }

            if (publicRequest.IsSetScope())
            {
                request.Parameters.Add("scope", StringUtils.FromString(publicRequest.Scope));
            }

            if (!publicRequest.IsSetAppId())
            {
                throw new AmazonAppMonetizationException("Request object does not have required field AppId set");
            }
            request.AddPathResource("{appId}", StringUtils.FromString(publicRequest.AppId));

            request.ResourcePath = "/apps/{appId}/service-events";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAwsRegion())
            {
                context.Writer.WritePropertyName("awsRegion");
                context.Writer.WriteStringValue(publicRequest.AwsRegion);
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
            if (publicRequest.IsSetOperation())
            {
                context.Writer.WritePropertyName("operation");
                context.Writer.WriteStringValue(publicRequest.Operation);
            }
            if (publicRequest.IsSetProperties())
            {
                context.Writer.WritePropertyName("properties");
                context.Writer.WriteStartObject();
                foreach (var publicRequestPropertiesKvp in publicRequest.Properties)
                {
                    context.Writer.WritePropertyName(publicRequestPropertiesKvp.Key);
                    var publicRequestPropertiesValue = publicRequestPropertiesKvp.Value;
                    context.Writer.WriteStringValue(publicRequestPropertiesValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetQuantity())
            {
                context.Writer.WritePropertyName("quantity");
                context.Writer.WriteStringValue(publicRequest.Quantity);
            }
            if (publicRequest.IsSetService())
            {
                context.Writer.WritePropertyName("service");
                context.Writer.WriteStringValue(publicRequest.Service);
            }
            if (publicRequest.IsSetTimestamp())
            {
                context.Writer.WritePropertyName("timestamp");
                context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal(publicRequest.Timestamp.Value));
            }
            if (publicRequest.IsSetUserId())
            {
                context.Writer.WritePropertyName("userId");
                context.Writer.WriteStringValue(publicRequest.UserId);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            request.UseQueryString = true;

            return request;
        }

        private static readonly PutAwsServiceEventRequestMarshaller _instance = new();

        internal static PutAwsServiceEventRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutAwsServiceEventRequestMarshaller Instance => _instance;
    }
}
