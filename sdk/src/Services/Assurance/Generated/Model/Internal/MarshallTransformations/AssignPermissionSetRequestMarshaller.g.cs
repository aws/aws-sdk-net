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
    /// AssignPermissionSet Request Marshaller
    /// </summary>
    public partial class AssignPermissionSetRequestMarshaller : IMarshaller<IRequest, AssignPermissionSetRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((AssignPermissionSetRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AssignPermissionSetRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Assurance");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Assurance/operation/AssignPermissionSet";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetEnvironmentArn())
                {
                    context.Writer.WriteTextString("environmentArn");
                    context.Writer.WriteTextString(publicRequest.EnvironmentArn);
                }
                if (publicRequest.IsSetPermissionSetId())
                {
                    context.Writer.WriteTextString("permissionSetId");
                    context.Writer.WriteTextString(publicRequest.PermissionSetId);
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
                if (publicRequest.IsSetScopes())
                {
                    context.Writer.WriteTextString("scopes");
                    context.Writer.WriteStartArray(publicRequest.Scopes.Count);
                    foreach (var publicRequestScopesListValue in publicRequest.Scopes)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = AssignmentScopeMarshaller.Instance;
                        marshaller.Marshall(publicRequestScopesListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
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

        private static readonly AssignPermissionSetRequestMarshaller _instance = new();

        internal static AssignPermissionSetRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AssignPermissionSetRequestMarshaller Instance => _instance;
    }
}
