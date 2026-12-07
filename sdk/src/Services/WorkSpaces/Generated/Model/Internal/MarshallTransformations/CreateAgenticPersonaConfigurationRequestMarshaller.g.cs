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

using Amazon.WorkSpaces.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.WorkSpaces.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateAgenticPersonaConfiguration Request Marshaller
    /// </summary>
    public partial class CreateAgenticPersonaConfigurationRequestMarshaller : IMarshaller<IRequest, CreateAgenticPersonaConfigurationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateAgenticPersonaConfigurationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateAgenticPersonaConfigurationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.WorkSpaces");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2015-04-08";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/WorkspacesService/operation/CreateAgenticPersonaConfiguration";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAgentEnforcedPolicyId())
                {
                    context.Writer.WriteTextString("AgentEnforcedPolicyId");
                    context.Writer.WriteTextString(publicRequest.AgentEnforcedPolicyId);
                }
                if (publicRequest.IsSetAgenticConnectorIds())
                {
                    context.Writer.WriteTextString("AgenticConnectorIds");
                    context.Writer.WriteStartArray(publicRequest.AgenticConnectorIds.Count);
                    foreach (var publicRequestAgenticConnectorIdsListValue in publicRequest.AgenticConnectorIds)
                    {
                        context.Writer.WriteTextString(publicRequestAgenticConnectorIdsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetAgenticContextIds())
                {
                    context.Writer.WriteTextString("AgenticContextIds");
                    context.Writer.WriteStartArray(publicRequest.AgenticContextIds.Count);
                    foreach (var publicRequestAgenticContextIdsListValue in publicRequest.AgenticContextIds)
                    {
                        context.Writer.WriteTextString(publicRequestAgenticContextIdsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetAgenticManagementMode())
                {
                    context.Writer.WriteTextString("AgenticManagementMode");
                    context.Writer.WriteTextString(publicRequest.AgenticManagementMode);
                }
                if (publicRequest.IsSetClientToken())
                {
                    context.Writer.WriteTextString("ClientToken");
                    context.Writer.WriteTextString(publicRequest.ClientToken);
                }
                else
                {
                    context.Writer.WriteTextString("ClientToken");
                    context.Writer.WriteTextString(Guid.NewGuid().ToString());
                }
                if (publicRequest.IsSetDescription())
                {
                    context.Writer.WriteTextString("Description");
                    context.Writer.WriteTextString(publicRequest.Description);
                }
                if (publicRequest.IsSetModelIds())
                {
                    context.Writer.WriteTextString("ModelIds");
                    context.Writer.WriteStartArray(publicRequest.ModelIds.Count);
                    foreach (var publicRequestModelIdsListValue in publicRequest.ModelIds)
                    {
                        context.Writer.WriteTextString(publicRequestModelIdsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetName())
                {
                    context.Writer.WriteTextString("Name");
                    context.Writer.WriteTextString(publicRequest.Name);
                }
                if (publicRequest.IsSetTags())
                {
                    context.Writer.WriteTextString("Tags");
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
                if (publicRequest.IsSetWorkspaceEnforcedPolicyId())
                {
                    context.Writer.WriteTextString("WorkspaceEnforcedPolicyId");
                    context.Writer.WriteTextString(publicRequest.WorkspaceEnforcedPolicyId);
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

        private static readonly CreateAgenticPersonaConfigurationRequestMarshaller _instance = new();

        internal static CreateAgenticPersonaConfigurationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateAgenticPersonaConfigurationRequestMarshaller Instance => _instance;
    }
}
