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
    /// PutTrace Request Marshaller
    /// </summary>
    public partial class PutTraceRequestMarshaller : IMarshaller<IRequest, PutTraceRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutTraceRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutTraceRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Context");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Context/operation/PutTrace";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAccessControlConfig())
                {
                    context.Writer.WriteTextString("accessControlConfig");
                    context.Writer.WriteStartMap(null);

                    var marshaller = AccessControlConfigMarshaller.Instance;
                    marshaller.Marshall(publicRequest.AccessControlConfig, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetAgentContextArns())
                {
                    context.Writer.WriteTextString("agentContextArns");
                    context.Writer.WriteStartArray(publicRequest.AgentContextArns.Count);
                    foreach (var publicRequestAgentContextArnsListValue in publicRequest.AgentContextArns)
                    {
                        context.Writer.WriteTextString(publicRequestAgentContextArnsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetClientToken())
                {
                    context.Writer.WriteTextString("clientToken");
                    context.Writer.WriteTextString(publicRequest.ClientToken);
                }
                else
                {
                    context.Writer.WriteTextString("clientToken");
                    context.Writer.WriteTextString(Guid.NewGuid().ToString());
                }
                if (publicRequest.IsSetFormat())
                {
                    context.Writer.WriteTextString("format");
                    context.Writer.WriteTextString(publicRequest.Format);
                }
                if (publicRequest.IsSetSessionId())
                {
                    context.Writer.WriteTextString("sessionId");
                    context.Writer.WriteTextString(publicRequest.SessionId);
                }
                if (publicRequest.IsSetTraceDocuments())
                {
                    context.Writer.WriteTextString("traceDocuments");
                    context.Writer.WriteStartArray(publicRequest.TraceDocuments.Count);
                    foreach (var publicRequestTraceDocumentsListValue in publicRequest.TraceDocuments)
                    {
                        context.Writer.WriteByteString(publicRequestTraceDocumentsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetTraceMetadata())
                {
                    context.Writer.WriteTextString("traceMetadata");
                    context.Writer.WriteStartMap(null);
                    foreach (var publicRequestTraceMetadataKvp in publicRequest.TraceMetadata)
                    {
                        context.Writer.WriteTextString(publicRequestTraceMetadataKvp.Key);
                        var publicRequestTraceMetadataValue = publicRequestTraceMetadataKvp.Value;
                        context.Writer.WriteTextString(publicRequestTraceMetadataValue);
                    }
                    context.Writer.WriteEndMap();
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

        private static readonly PutTraceRequestMarshaller _instance = new();

        internal static PutTraceRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutTraceRequestMarshaller Instance => _instance;
    }
}
