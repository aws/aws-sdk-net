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

using Amazon.CloudWatchOmni.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ListAnomalies Request Marshaller
    /// </summary>
    public partial class ListAnomaliesRequestMarshaller : IMarshaller<IRequest, ListAnomaliesRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ListAnomaliesRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ListAnomaliesRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CloudWatchOmni");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-01-01";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/CloudWatchOmniFrontend/operation/ListAnomalies";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAnomalyIds())
                {
                    context.Writer.WriteTextString("anomalyIds");
                    context.Writer.WriteStartArray(publicRequest.AnomalyIds.Count);
                    foreach (var publicRequestAnomalyIdsListValue in publicRequest.AnomalyIds)
                    {
                        context.Writer.WriteTextString(publicRequestAnomalyIdsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetMaxResults())
                {
                    context.Writer.WriteTextString("maxResults");
                    context.Writer.WriteInt32(publicRequest.MaxResults.Value);
                }
                if (publicRequest.IsSetNextToken())
                {
                    context.Writer.WriteTextString("nextToken");
                    context.Writer.WriteTextString(publicRequest.NextToken);
                }
                if (publicRequest.IsSetServices())
                {
                    context.Writer.WriteTextString("services");
                    context.Writer.WriteStartArray(publicRequest.Services.Count);
                    foreach (var publicRequestServicesListValue in publicRequest.Services)
                    {
                        context.Writer.WriteTextString(publicRequestServicesListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetSeverity())
                {
                    context.Writer.WriteTextString("severity");
                    context.Writer.WriteTextString(publicRequest.Severity);
                }
                if (publicRequest.IsSetSignalTypes())
                {
                    context.Writer.WriteTextString("signalTypes");
                    context.Writer.WriteStartArray(publicRequest.SignalTypes.Count);
                    foreach (var publicRequestSignalTypesListValue in publicRequest.SignalTypes)
                    {
                        context.Writer.WriteTextString(publicRequestSignalTypesListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetSourceAccountId())
                {
                    context.Writer.WriteTextString("sourceAccountId");
                    context.Writer.WriteStartArray(publicRequest.SourceAccountId.Count);
                    foreach (var publicRequestSourceAccountIdListValue in publicRequest.SourceAccountId)
                    {
                        context.Writer.WriteTextString(publicRequestSourceAccountIdListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetTimeRange())
                {
                    context.Writer.WriteTextString("timeRange");
                    context.Writer.WriteStartMap(null);

                    var marshaller = IntelligenceTimeRangeMarshaller.Instance;
                    marshaller.Marshall(publicRequest.TimeRange, context);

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

        private static readonly ListAnomaliesRequestMarshaller _instance = new();

        internal static ListAnomaliesRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ListAnomaliesRequestMarshaller Instance => _instance;
    }
}
