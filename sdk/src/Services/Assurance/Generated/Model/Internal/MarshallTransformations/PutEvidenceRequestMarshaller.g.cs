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

using Amazon.Assurance.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.Assurance.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutEvidence Request Marshaller
    /// </summary>
    public partial class PutEvidenceRequestMarshaller : IMarshaller<IRequest, PutEvidenceRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutEvidenceRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutEvidenceRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Assurance");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Assurance/operation/PutEvidence";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetConnectionId())
                {
                    context.Writer.WriteTextString("connectionId");
                    context.Writer.WriteTextString(publicRequest.ConnectionId);
                }
                if (publicRequest.IsSetContent())
                {
                    context.Writer.WriteTextString("content");
                    context.Writer.WriteByteString(publicRequest.Content);
                }
                if (publicRequest.IsSetContentMIMEType())
                {
                    context.Writer.WriteTextString("contentMIMEType");
                    context.Writer.WriteTextString(publicRequest.ContentMIMEType);
                }
                if (publicRequest.IsSetControlReferences())
                {
                    context.Writer.WriteTextString("controlReferences");
                    context.Writer.WriteStartArray(publicRequest.ControlReferences.Count);
                    foreach (var publicRequestControlReferencesListValue in publicRequest.ControlReferences)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = ControlReferenceMarshaller.Instance;
                        marshaller.Marshall(publicRequestControlReferencesListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetDescription())
                {
                    context.Writer.WriteTextString("description");
                    context.Writer.WriteTextString(publicRequest.Description);
                }
                if (publicRequest.IsSetEnvironmentArn())
                {
                    context.Writer.WriteTextString("environmentArn");
                    context.Writer.WriteTextString(publicRequest.EnvironmentArn);
                }
                if (publicRequest.IsSetEvidenceId())
                {
                    context.Writer.WriteTextString("evidenceId");
                    context.Writer.WriteTextString(publicRequest.EvidenceId);
                }
                if (publicRequest.IsSetLinkMode())
                {
                    context.Writer.WriteTextString("linkMode");
                    context.Writer.WriteTextString(publicRequest.LinkMode);
                }
                if (publicRequest.IsSetProject())
                {
                    context.Writer.WriteTextString("project");
                    context.Writer.WriteTextString(publicRequest.Project);
                }
                if (publicRequest.IsSetPurpose())
                {
                    context.Writer.WriteTextString("purpose");
                    context.Writer.WriteTextString(publicRequest.Purpose);
                }
                if (publicRequest.IsSetReference())
                {
                    context.Writer.WriteTextString("reference");
                    context.Writer.WriteTextString(publicRequest.Reference);
                }
                if (publicRequest.IsSetTitle())
                {
                    context.Writer.WriteTextString("title");
                    context.Writer.WriteTextString(publicRequest.Title);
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

        private static readonly PutEvidenceRequestMarshaller _instance = new();

        internal static PutEvidenceRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutEvidenceRequestMarshaller Instance => _instance;
    }
}
