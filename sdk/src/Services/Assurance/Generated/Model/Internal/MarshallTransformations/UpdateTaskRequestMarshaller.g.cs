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
    /// UpdateTask Request Marshaller
    /// </summary>
    public partial class UpdateTaskRequestMarshaller : IMarshaller<IRequest, UpdateTaskRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateTaskRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateTaskRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Assurance");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Assurance/operation/UpdateTask";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetAssessmentId())
                {
                    context.Writer.WriteTextString("assessmentId");
                    context.Writer.WriteTextString(publicRequest.AssessmentId);
                }
                if (publicRequest.IsSetControlId())
                {
                    context.Writer.WriteTextString("controlId");
                    context.Writer.WriteTextString(publicRequest.ControlId);
                }
                if (publicRequest.IsSetDueAt())
                {
                    context.Writer.WriteTextString("dueAt");
                    context.Writer.WriteDateTime(publicRequest.DueAt.Value);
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
                if (publicRequest.IsSetPriority())
                {
                    context.Writer.WriteTextString("priority");
                    context.Writer.WriteTextString(publicRequest.Priority);
                }
                if (publicRequest.IsSetProject())
                {
                    context.Writer.WriteTextString("project");
                    context.Writer.WriteTextString(publicRequest.Project);
                }
                if (publicRequest.IsSetStatus())
                {
                    context.Writer.WriteTextString("status");
                    context.Writer.WriteTextString(publicRequest.Status);
                }
                if (publicRequest.IsSetTaskId())
                {
                    context.Writer.WriteTextString("taskId");
                    context.Writer.WriteTextString(publicRequest.TaskId);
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

        private static readonly UpdateTaskRequestMarshaller _instance = new();

        internal static UpdateTaskRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateTaskRequestMarshaller Instance => _instance;
    }
}
