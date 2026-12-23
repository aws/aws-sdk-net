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

using Amazon.MediaTailor.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.MediaTailor.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutFunction Request Marshaller
    /// </summary>
    public partial class PutFunctionRequestMarshaller : IMarshaller<IRequest, PutFunctionRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutFunctionRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutFunctionRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.MediaTailor");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-04-23";
            request.HttpMethod = "PUT";

            if (!publicRequest.IsSetFunctionId())
            {
                throw new AmazonMediaTailorException("Request object does not have required field FunctionId set");
            }
            request.AddPathResource("{FunctionId}", StringUtils.FromString(publicRequest.FunctionId));

            request.ResourcePath = "/function/{FunctionId}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAwsServiceRequestConfiguration())
            {
                context.Writer.WritePropertyName("AwsServiceRequestConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AwsServiceRequestConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.AwsServiceRequestConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetConcurrentExecutorConfiguration())
            {
                context.Writer.WritePropertyName("ConcurrentExecutorConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ConcurrentExecutorConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ConcurrentExecutorConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetCustomOutputConfiguration())
            {
                context.Writer.WritePropertyName("CustomOutputConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CustomOutputConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.CustomOutputConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDashNodeProcessorConfiguration())
            {
                context.Writer.WritePropertyName("DashNodeProcessorConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = DashNodeProcessorConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.DashNodeProcessorConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("Description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetFunctionType())
            {
                context.Writer.WritePropertyName("FunctionType");
                context.Writer.WriteStringValue(publicRequest.FunctionType);
            }
            if (publicRequest.IsSetHlsTagProcessorConfiguration())
            {
                context.Writer.WritePropertyName("HlsTagProcessorConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = HlsTagProcessorConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.HlsTagProcessorConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetHttpRequestConfiguration())
            {
                context.Writer.WritePropertyName("HttpRequestConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = HttpRequestConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.HttpRequestConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSequentialExecutorConfiguration())
            {
                context.Writer.WritePropertyName("SequentialExecutorConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = SequentialExecutorConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.SequentialExecutorConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTags())
            {
                context.Writer.WritePropertyName("tags");
                context.Writer.WriteStartObject();
                foreach (var publicRequestTagsKvp in publicRequest.Tags)
                {
                    context.Writer.WritePropertyName(publicRequestTagsKvp.Key);
                    var publicRequestTagsValue = publicRequestTagsKvp.Value;
                    context.Writer.WriteStringValue(publicRequestTagsValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetVastRequestConfiguration())
            {
                context.Writer.WritePropertyName("VastRequestConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = VastRequestConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.VastRequestConfiguration, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutFunctionRequestMarshaller _instance = new();

        internal static PutFunctionRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutFunctionRequestMarshaller Instance => _instance;
    }
}
