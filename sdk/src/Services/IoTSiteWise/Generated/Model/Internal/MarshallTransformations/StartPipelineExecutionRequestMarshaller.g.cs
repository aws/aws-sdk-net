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

using Amazon.IoTSiteWise.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.IoTSiteWise.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// StartPipelineExecution Request Marshaller
    /// </summary>
    public partial class StartPipelineExecutionRequestMarshaller : IMarshaller<IRequest, StartPipelineExecutionRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((StartPipelineExecutionRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(StartPipelineExecutionRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.IoTSiteWise");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2019-12-02";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetPipelineName())
            {
                throw new AmazonIoTSiteWiseException("Request object does not have required field PipelineName set");
            }
            request.AddPathResource("{pipelineName}", StringUtils.FromString(publicRequest.PipelineName));

            if (!publicRequest.IsSetWorkspaceName())
            {
                throw new AmazonIoTSiteWiseException("Request object does not have required field WorkspaceName set");
            }
            request.AddPathResource("{workspaceName}", StringUtils.FromString(publicRequest.WorkspaceName));

            request.ResourcePath = "/workspaces/{workspaceName}/pipelines/{pipelineName}/executions";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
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
            if (publicRequest.IsSetExecutionArtifactsPersistenceConfigurationOverrides())
            {
                context.Writer.WritePropertyName("executionArtifactsPersistenceConfigurationOverrides");
                context.Writer.WriteStartObject();

                var marshaller = ArtifactsPersistenceConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ExecutionArtifactsPersistenceConfigurationOverrides, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetExecutionEnvironmentVariableOverrides())
            {
                context.Writer.WritePropertyName("executionEnvironmentVariableOverrides");
                context.Writer.WriteStartObject();

                var marshaller = ExecutionEnvironmentVariablesMarshaller.Instance;
                marshaller.Marshall(publicRequest.ExecutionEnvironmentVariableOverrides, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetExecutionMountOverrides())
            {
                context.Writer.WritePropertyName("executionMountOverrides");
                context.Writer.WriteStartObject();

                var marshaller = MountOverridesMarshaller.Instance;
                marshaller.Marshall(publicRequest.ExecutionMountOverrides, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetExecutionPriority())
            {
                context.Writer.WritePropertyName("executionPriority");
                context.Writer.WriteNumberValue(publicRequest.ExecutionPriority.Value);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            request.HostPrefix = $"data.";

            return request;
        }

        private static readonly StartPipelineExecutionRequestMarshaller _instance = new();

        internal static StartPipelineExecutionRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static StartPipelineExecutionRequestMarshaller Instance => _instance;
    }
}
