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

using Amazon.CloudWatchLogs.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchLogs.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutSubscriptionFilter Request Marshaller
    /// </summary>
    public partial class PutSubscriptionFilterRequestMarshaller : IMarshaller<IRequest, PutSubscriptionFilterRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutSubscriptionFilterRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutSubscriptionFilterRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CloudWatchLogs");
            string target = "Logs_20140328.PutSubscriptionFilter";
            request.Headers["X-Amz-Target"] = target;
            request.Headers["Content-Type"] = "application/x-amz-json-1.1";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2014-03-28";
            request.HttpMethod = "POST";

            request.ResourcePath = "/";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetApplyOnTransformedLogs())
            {
                context.Writer.WritePropertyName("applyOnTransformedLogs");
                context.Writer.WriteBooleanValue(publicRequest.ApplyOnTransformedLogs.Value);
            }
            if (publicRequest.IsSetDestinationArn())
            {
                context.Writer.WritePropertyName("destinationArn");
                context.Writer.WriteStringValue(publicRequest.DestinationArn);
            }
            if (publicRequest.IsSetDistribution())
            {
                context.Writer.WritePropertyName("distribution");
                context.Writer.WriteStringValue(publicRequest.Distribution);
            }
            if (publicRequest.IsSetEmitSystemFields())
            {
                context.Writer.WritePropertyName("emitSystemFields");
                context.Writer.WriteStartArray();
                foreach (var publicRequestEmitSystemFieldsListValue in publicRequest.EmitSystemFields)
                {
                    context.Writer.WriteStringValue(publicRequestEmitSystemFieldsListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetFieldSelectionCriteria())
            {
                context.Writer.WritePropertyName("fieldSelectionCriteria");
                context.Writer.WriteStringValue(publicRequest.FieldSelectionCriteria);
            }
            if (publicRequest.IsSetFilterName())
            {
                context.Writer.WritePropertyName("filterName");
                context.Writer.WriteStringValue(publicRequest.FilterName);
            }
            if (publicRequest.IsSetFilterPattern())
            {
                context.Writer.WritePropertyName("filterPattern");
                context.Writer.WriteStringValue(publicRequest.FilterPattern);
            }
            if (publicRequest.IsSetLogGroupName())
            {
                context.Writer.WritePropertyName("logGroupName");
                context.Writer.WriteStringValue(publicRequest.LogGroupName);
            }
            if (publicRequest.IsSetOtlpDestination())
            {
                context.Writer.WritePropertyName("otlpDestination");
                context.Writer.WriteStartObject();

                var marshaller = OtlpDestinationConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.OtlpDestination, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetRoleArn())
            {
                context.Writer.WritePropertyName("roleArn");
                context.Writer.WriteStringValue(publicRequest.RoleArn);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutSubscriptionFilterRequestMarshaller _instance = new();

        internal static PutSubscriptionFilterRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutSubscriptionFilterRequestMarshaller Instance => _instance;
    }
}
