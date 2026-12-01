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
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

using Amazon.Context.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.Context.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AgenticRetrieveStream Request Marshaller
    /// </summary>
    public partial class AgenticRetrieveStreamRequestMarshaller : IMarshaller<IRequest, AgenticRetrieveStreamRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((AgenticRetrieveStreamRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AgenticRetrieveStreamRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Context");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/vnd.amazon.eventstream";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Context/operation/AgenticRetrieveStream";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAgentContextId())
                {
                    context.Writer.WriteTextString("agentContextId");
                    context.Writer.WriteTextString(publicRequest.AgentContextId);
                }
                if (publicRequest.IsSetAnalysisConfiguration())
                {
                    context.Writer.WriteTextString("analysisConfiguration");
                    context.Writer.WriteStartMap(null);

                    var marshaller = AnalysisConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequest.AnalysisConfiguration, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetMessages())
                {
                    context.Writer.WriteTextString("messages");
                    context.Writer.WriteStartArray(publicRequest.Messages.Count);
                    foreach (var publicRequestMessagesListValue in publicRequest.Messages)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = MessageMarshaller.Instance;
                        marshaller.Marshall(publicRequestMessagesListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetRetrievalConfiguration())
                {
                    context.Writer.WriteTextString("retrievalConfiguration");
                    context.Writer.WriteStartMap(null);

                    var marshaller = StreamRetrievalConfigurationMarshaller.Instance;
                    marshaller.Marshall(publicRequest.RetrievalConfiguration, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetSessionId())
                {
                    context.Writer.WriteTextString("sessionId");
                    context.Writer.WriteTextString(publicRequest.SessionId);
                }
                writer.WriteEndMap();
#if !NETFRAMEWORK
                var encodedLength = writer.BytesWritten;
                request.ContentStream = new PooledContentStream(encodedLength);
                var bufferWriter = ((PooledContentStream)request.ContentStream).BufferWriter;
                var span = bufferWriter.GetSpan(encodedLength);
                var bytesWritten = writer.Encode(span);
                bufferWriter.Advance(bytesWritten);
#else
                request.Content = writer.Encode();
#endif
            }
            finally
            {
                CborWriterPool.Return(writer);
            }

            return request;
        }

        private static readonly AgenticRetrieveStreamRequestMarshaller _instance = new();

        internal static AgenticRetrieveStreamRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AgenticRetrieveStreamRequestMarshaller Instance => _instance;
    }
}
