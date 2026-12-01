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
    /// UpdateControl Request Marshaller
    /// </summary>
    public partial class UpdateControlRequestMarshaller : IMarshaller<IRequest, UpdateControlRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateControlRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateControlRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Assurance");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Assurance/operation/UpdateControl";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetControlId())
                {
                    context.Writer.WriteTextString("controlId");
                    context.Writer.WriteTextString(publicRequest.ControlId);
                }
                if (publicRequest.IsSetControlIntents())
                {
                    context.Writer.WriteTextString("controlIntents");
                    context.Writer.WriteStartArray(publicRequest.ControlIntents.Count);
                    foreach (var publicRequestControlIntentsListValue in publicRequest.ControlIntents)
                    {
                        context.Writer.WriteTextString(publicRequestControlIntentsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetDescription())
                {
                    context.Writer.WriteTextString("description");
                    context.Writer.WriteTextString(publicRequest.Description);
                }
                if (publicRequest.IsSetDisplayOrder())
                {
                    context.Writer.WriteTextString("displayOrder");
                    context.Writer.WriteInt32(publicRequest.DisplayOrder.Value);
                }
                if (publicRequest.IsSetEnvironmentArn())
                {
                    context.Writer.WriteTextString("environmentArn");
                    context.Writer.WriteTextString(publicRequest.EnvironmentArn);
                }
                if (publicRequest.IsSetFramework())
                {
                    context.Writer.WriteTextString("framework");
                    context.Writer.WriteTextString(publicRequest.Framework);
                }
                if (publicRequest.IsSetFrameworkVersion())
                {
                    context.Writer.WriteTextString("frameworkVersion");
                    context.Writer.WriteTextString(publicRequest.FrameworkVersion);
                }
                if (publicRequest.IsSetParentControlId())
                {
                    context.Writer.WriteTextString("parentControlId");
                    context.Writer.WriteTextString(publicRequest.ParentControlId);
                }
                if (publicRequest.IsSetRequirements())
                {
                    context.Writer.WriteTextString("requirements");
                    context.Writer.WriteStartArray(publicRequest.Requirements.Count);
                    foreach (var publicRequestRequirementsListValue in publicRequest.Requirements)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = RequirementMarshaller.Instance;
                        marshaller.Marshall(publicRequestRequirementsListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetTitle())
                {
                    context.Writer.WriteTextString("title");
                    context.Writer.WriteTextString(publicRequest.Title);
                }
                if (publicRequest.IsSetWorkflowType())
                {
                    context.Writer.WriteTextString("workflowType");
                    context.Writer.WriteTextString(publicRequest.WorkflowType);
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

        private static readonly UpdateControlRequestMarshaller _instance = new();

        internal static UpdateControlRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateControlRequestMarshaller Instance => _instance;
    }
}
