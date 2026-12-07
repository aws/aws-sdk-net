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
    /// CreateConnection Request Marshaller
    /// </summary>
    public partial class CreateConnectionRequestMarshaller : IMarshaller<IRequest, CreateConnectionRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateConnectionRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateConnectionRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Context");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Context/operation/CreateConnection";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAccessConfig())
                {
                    context.Writer.WriteTextString("accessConfig");
                    context.Writer.WriteStartMap(null);

                    var marshaller = AccessConfigMarshaller.Instance;
                    marshaller.Marshall(publicRequest.AccessConfig, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetAcknowledgements())
                {
                    context.Writer.WriteTextString("acknowledgements");
                    context.Writer.WriteStartArray(publicRequest.Acknowledgements.Count);
                    foreach (var publicRequestAcknowledgementsListValue in publicRequest.Acknowledgements)
                    {
                        context.Writer.WriteTextString(publicRequestAcknowledgementsListValue);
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
                if (publicRequest.IsSetDataSource())
                {
                    context.Writer.WriteTextString("dataSource");
                    context.Writer.WriteStartMap(null);

                    var marshaller = DataSourceReferenceMarshaller.Instance;
                    marshaller.Marshall(publicRequest.DataSource, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetGlueConnectionMappings())
                {
                    context.Writer.WriteTextString("glueConnectionMappings");
                    context.Writer.WriteStartArray(publicRequest.GlueConnectionMappings.Count);
                    foreach (var publicRequestGlueConnectionMappingsListValue in publicRequest.GlueConnectionMappings)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = GlueConnectionMappingMarshaller.Instance;
                        marshaller.Marshall(publicRequestGlueConnectionMappingsListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetIngestionConfig())
                {
                    context.Writer.WriteTextString("ingestionConfig");
                    context.Writer.WriteStartMap(null);

                    var marshaller = IngestionConfigMarshaller.Instance;
                    marshaller.Marshall(publicRequest.IngestionConfig, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetName())
                {
                    context.Writer.WriteTextString("name");
                    context.Writer.WriteTextString(publicRequest.Name);
                }
                if (publicRequest.IsSetPublish())
                {
                    context.Writer.WriteTextString("publish");
                    context.Writer.WriteBoolean(publicRequest.Publish.Value);
                }
                if (publicRequest.IsSetScope())
                {
                    context.Writer.WriteTextString("scope");
                    context.Writer.WriteStartMap(null);

                    var marshaller = DataSourceScopeMarshaller.Instance;
                    marshaller.Marshall(publicRequest.Scope, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetSyncSchedule())
                {
                    context.Writer.WriteTextString("syncSchedule");
                    context.Writer.WriteStartMap(null);

                    var marshaller = SyncScheduleMarshaller.Instance;
                    marshaller.Marshall(publicRequest.SyncSchedule, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetTags())
                {
                    context.Writer.WriteTextString("tags");
                    context.Writer.WriteStartMap(null);
                    foreach (var publicRequestTagsKvp in publicRequest.Tags)
                    {
                        context.Writer.WriteTextString(publicRequestTagsKvp.Key);
                        var publicRequestTagsValue = publicRequestTagsKvp.Value;
                        context.Writer.WriteTextString(publicRequestTagsValue);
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

        private static readonly CreateConnectionRequestMarshaller _instance = new();

        internal static CreateConnectionRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateConnectionRequestMarshaller Instance => _instance;
    }
}
