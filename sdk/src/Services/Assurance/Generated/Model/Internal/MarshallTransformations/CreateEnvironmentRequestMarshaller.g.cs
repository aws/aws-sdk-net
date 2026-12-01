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
    /// CreateEnvironment Request Marshaller
    /// </summary>
    public partial class CreateEnvironmentRequestMarshaller : IMarshaller<IRequest, CreateEnvironmentRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateEnvironmentRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateEnvironmentRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Assurance");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Assurance/operation/CreateEnvironment";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetDescription())
                {
                    context.Writer.WriteTextString("description");
                    context.Writer.WriteTextString(publicRequest.Description);
                }
                if (publicRequest.IsSetDomainPrefix())
                {
                    context.Writer.WriteTextString("domainPrefix");
                    context.Writer.WriteTextString(publicRequest.DomainPrefix);
                }
                if (publicRequest.IsSetEnvironmentName())
                {
                    context.Writer.WriteTextString("environmentName");
                    context.Writer.WriteTextString(publicRequest.EnvironmentName);
                }
                if (publicRequest.IsSetEnvironmentScope())
                {
                    context.Writer.WriteTextString("environmentScope");
                    context.Writer.WriteTextString(publicRequest.EnvironmentScope);
                }
                if (publicRequest.IsSetIdentityStore())
                {
                    context.Writer.WriteTextString("identityStore");
                    context.Writer.WriteStartMap(null);

                    var marshaller = IdentityStoreConfigMarshaller.Instance;
                    marshaller.Marshall(publicRequest.IdentityStore, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetKmsKeyArn())
                {
                    context.Writer.WriteTextString("kmsKeyArn");
                    context.Writer.WriteTextString(publicRequest.KmsKeyArn);
                }
                if (publicRequest.IsSetOperatorRole())
                {
                    context.Writer.WriteTextString("operatorRole");
                    context.Writer.WriteTextString(publicRequest.OperatorRole);
                }
                if (publicRequest.IsSetOrganizationalUnitIds())
                {
                    context.Writer.WriteTextString("organizationalUnitIds");
                    context.Writer.WriteStartArray(publicRequest.OrganizationalUnitIds.Count);
                    foreach (var publicRequestOrganizationalUnitIdsListValue in publicRequest.OrganizationalUnitIds)
                    {
                        context.Writer.WriteTextString(publicRequestOrganizationalUnitIdsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetRegions())
                {
                    context.Writer.WriteTextString("regions");
                    context.Writer.WriteStartArray(publicRequest.Regions.Count);
                    foreach (var publicRequestRegionsListValue in publicRequest.Regions)
                    {
                        context.Writer.WriteTextString(publicRequestRegionsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetTags())
                {
                    context.Writer.WriteTextString("tags");
                    context.Writer.WriteStartArray(publicRequest.Tags.Count);
                    foreach (var publicRequestTagsListValue in publicRequest.Tags)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = TagMarshaller.Instance;
                        marshaller.Marshall(publicRequestTagsListValue, context);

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

        private static readonly CreateEnvironmentRequestMarshaller _instance = new();

        internal static CreateEnvironmentRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateEnvironmentRequestMarshaller Instance => _instance;
    }
}
