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

using Amazon.SageMaker.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.SageMaker.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateEndpointConfig Request Marshaller
    /// </summary>
    public partial class CreateEndpointConfigRequestMarshaller : IMarshaller<IRequest, CreateEndpointConfigRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateEndpointConfigRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateEndpointConfigRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.SageMaker");
            string target = "SageMaker.CreateEndpointConfig";
            request.Headers["X-Amz-Target"] = target;
            request.Headers["Content-Type"] = "application/x-amz-json-1.1";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-07-24";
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
            if (publicRequest.IsSetAsyncInferenceConfig())
            {
                context.Writer.WritePropertyName("AsyncInferenceConfig");
                context.Writer.WriteStartObject();

                var marshaller = AsyncInferenceConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.AsyncInferenceConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetCrossRegionTrafficConfig())
            {
                context.Writer.WritePropertyName("CrossRegionTrafficConfig");
                context.Writer.WriteStartObject();

                var marshaller = CrossRegionTrafficConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.CrossRegionTrafficConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDataCaptureConfig())
            {
                context.Writer.WritePropertyName("DataCaptureConfig");
                context.Writer.WriteStartObject();

                var marshaller = DataCaptureConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.DataCaptureConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetEnableNetworkIsolation())
            {
                context.Writer.WritePropertyName("EnableNetworkIsolation");
                context.Writer.WriteBooleanValue(publicRequest.EnableNetworkIsolation.Value);
            }
            if (publicRequest.IsSetEndpointConfigName())
            {
                context.Writer.WritePropertyName("EndpointConfigName");
                context.Writer.WriteStringValue(publicRequest.EndpointConfigName);
            }
            if (publicRequest.IsSetExecutionRoleArn())
            {
                context.Writer.WritePropertyName("ExecutionRoleArn");
                context.Writer.WriteStringValue(publicRequest.ExecutionRoleArn);
            }
            if (publicRequest.IsSetExplainerConfig())
            {
                context.Writer.WritePropertyName("ExplainerConfig");
                context.Writer.WriteStartObject();

                var marshaller = ExplainerConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.ExplainerConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetKmsKeyId())
            {
                context.Writer.WritePropertyName("KmsKeyId");
                context.Writer.WriteStringValue(publicRequest.KmsKeyId);
            }
            if (publicRequest.IsSetMetricsConfig())
            {
                context.Writer.WritePropertyName("MetricsConfig");
                context.Writer.WriteStartObject();

                var marshaller = MetricsConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.MetricsConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetProductionVariants())
            {
                context.Writer.WritePropertyName("ProductionVariants");
                context.Writer.WriteStartArray();
                foreach (var publicRequestProductionVariantsListValue in publicRequest.ProductionVariants)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = ProductionVariantMarshaller.Instance;
                    marshaller.Marshall(publicRequestProductionVariantsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetShadowProductionVariants())
            {
                context.Writer.WritePropertyName("ShadowProductionVariants");
                context.Writer.WriteStartArray();
                foreach (var publicRequestShadowProductionVariantsListValue in publicRequest.ShadowProductionVariants)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = ProductionVariantMarshaller.Instance;
                    marshaller.Marshall(publicRequestShadowProductionVariantsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetTags())
            {
                context.Writer.WritePropertyName("Tags");
                context.Writer.WriteStartArray();
                foreach (var publicRequestTagsListValue in publicRequest.Tags)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = TagMarshaller.Instance;
                    marshaller.Marshall(publicRequestTagsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetTracingConfig())
            {
                context.Writer.WritePropertyName("TracingConfig");
                context.Writer.WriteStartObject();

                var marshaller = TracingConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.TracingConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetVpcConfig())
            {
                context.Writer.WritePropertyName("VpcConfig");
                context.Writer.WriteStartObject();

                var marshaller = VpcConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.VpcConfig, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateEndpointConfigRequestMarshaller _instance = new();

        internal static CreateEndpointConfigRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateEndpointConfigRequestMarshaller Instance => _instance;
    }
}
