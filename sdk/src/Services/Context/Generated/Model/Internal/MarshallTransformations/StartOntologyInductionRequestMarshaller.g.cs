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
    /// StartOntologyInduction Request Marshaller
    /// </summary>
    public partial class StartOntologyInductionRequestMarshaller : IMarshaller<IRequest, StartOntologyInductionRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((StartOntologyInductionRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(StartOntologyInductionRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Context");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Context/operation/StartOntologyInduction";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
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
                if (publicRequest.IsSetInputConfig())
                {
                    context.Writer.WriteTextString("inputConfig");
                    context.Writer.WriteStartMap(null);

                    var marshaller = OntologyInductionInputConfigMarshaller.Instance;
                    marshaller.Marshall(publicRequest.InputConfig, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetOntologyDescription())
                {
                    context.Writer.WriteTextString("ontologyDescription");
                    context.Writer.WriteTextString(publicRequest.OntologyDescription);
                }
                if (publicRequest.IsSetOntologyName())
                {
                    context.Writer.WriteTextString("ontologyName");
                    context.Writer.WriteTextString(publicRequest.OntologyName);
                }
                if (publicRequest.IsSetOntologyTags())
                {
                    context.Writer.WriteTextString("ontologyTags");
                    context.Writer.WriteStartMap(null);
                    foreach (var publicRequestOntologyTagsKvp in publicRequest.OntologyTags)
                    {
                        context.Writer.WriteTextString(publicRequestOntologyTagsKvp.Key);
                        var publicRequestOntologyTagsValue = publicRequestOntologyTagsKvp.Value;
                        context.Writer.WriteTextString(publicRequestOntologyTagsValue);
                    }
                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetPrompt())
                {
                    context.Writer.WriteTextString("prompt");
                    context.Writer.WriteTextString(publicRequest.Prompt);
                }
                if (publicRequest.IsSetSeedOntologyId())
                {
                    context.Writer.WriteTextString("seedOntologyId");
                    context.Writer.WriteTextString(publicRequest.SeedOntologyId);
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

        private static readonly StartOntologyInductionRequestMarshaller _instance = new();

        internal static StartOntologyInductionRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static StartOntologyInductionRequestMarshaller Instance => _instance;
    }
}
