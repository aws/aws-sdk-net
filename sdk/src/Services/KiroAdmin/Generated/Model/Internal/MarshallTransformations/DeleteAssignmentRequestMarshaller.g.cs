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

using Amazon.KiroAdmin.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.KiroAdmin.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// DeleteAssignment Request Marshaller
    /// </summary>
    public partial class DeleteAssignmentRequestMarshaller : IMarshaller<IRequest, DeleteAssignmentRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((DeleteAssignmentRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(DeleteAssignmentRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.KiroAdmin");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-01-12";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/KiroControlPlaneQDeveloperService/operation/DeleteAssignment";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetDeletionMode())
                {
                    context.Writer.WriteTextString("deletionMode");
                    context.Writer.WriteTextString(publicRequest.DeletionMode);
                }
                if (publicRequest.IsSetDeletionScope())
                {
                    context.Writer.WriteTextString("deletionScope");
                    context.Writer.WriteTextString(publicRequest.DeletionScope);
                }
                if (publicRequest.IsSetPrincipalId())
                {
                    context.Writer.WriteTextString("principalId");
                    context.Writer.WriteTextString(publicRequest.PrincipalId);
                }
                if (publicRequest.IsSetPrincipalType())
                {
                    context.Writer.WriteTextString("principalType");
                    context.Writer.WriteTextString(publicRequest.PrincipalType);
                }
                if (publicRequest.IsSetSubscriptionType())
                {
                    context.Writer.WriteTextString("subscriptionType");
                    context.Writer.WriteTextString(publicRequest.SubscriptionType);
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

        private static readonly DeleteAssignmentRequestMarshaller _instance = new();

        internal static DeleteAssignmentRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static DeleteAssignmentRequestMarshaller Instance => _instance;
    }
}
