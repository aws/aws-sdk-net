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

using Amazon.Athena.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.Athena.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// StartQueryExecution Request Marshaller
    /// </summary>
    public partial class StartQueryExecutionRequestMarshaller : IMarshaller<IRequest, StartQueryExecutionRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((StartQueryExecutionRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(StartQueryExecutionRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Athena");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-05-18";
            request.HttpMethod = "POST";

            request.ResourcePath = "/query-executions";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetClientRequestToken())
            {
                context.Writer.WritePropertyName("ClientRequestToken");
                context.Writer.WriteStringValue(publicRequest.ClientRequestToken);
            }
            else
            {
                context.Writer.WritePropertyName("ClientRequestToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetEngineConfiguration())
            {
                context.Writer.WritePropertyName("EngineConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = EngineConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.EngineConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetEngineVersion())
            {
                context.Writer.WritePropertyName("EngineVersion");
                context.Writer.WriteStringValue(publicRequest.EngineVersion);
            }
            if (publicRequest.IsSetExecutionParameters())
            {
                context.Writer.WritePropertyName("ExecutionParameters");
                context.Writer.WriteStartArray();
                foreach (var publicRequestExecutionParametersListValue in publicRequest.ExecutionParameters)
                {
                    context.Writer.WriteStringValue(publicRequestExecutionParametersListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetQueryExecutionContext())
            {
                context.Writer.WritePropertyName("QueryExecutionContext");
                context.Writer.WriteStartObject();

                var marshaller = QueryExecutionContextMarshaller.Instance;
                marshaller.Marshall(publicRequest.QueryExecutionContext, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetQueryString())
            {
                context.Writer.WritePropertyName("QueryString");
                context.Writer.WriteStringValue(publicRequest.QueryString);
            }
            if (publicRequest.IsSetResultConfiguration())
            {
                context.Writer.WritePropertyName("ResultConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ResultConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ResultConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetResultReuseConfiguration())
            {
                context.Writer.WritePropertyName("ResultReuseConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ResultReuseConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ResultReuseConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetWorkGroup())
            {
                context.Writer.WritePropertyName("WorkGroup");
                context.Writer.WriteStringValue(publicRequest.WorkGroup);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly StartQueryExecutionRequestMarshaller _instance = new();

        internal static StartQueryExecutionRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static StartQueryExecutionRequestMarshaller Instance => _instance;
    }
}
