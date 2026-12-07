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
    /// StartResourceActivitiesQuery Request Marshaller
    /// </summary>
    public partial class StartResourceActivitiesQueryRequestMarshaller : IMarshaller<IRequest, StartResourceActivitiesQueryRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((StartResourceActivitiesQueryRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(StartResourceActivitiesQueryRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Assurance");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/Assurance/operation/StartResourceActivitiesQuery";
            var writer = CborWriterPool.Rent();
            try
            {
                writer.WriteStartMap(null);
                var context = new CborMarshallerContext(request, writer);
                if (publicRequest.IsSetActorArn())
                {
                    context.Writer.WriteTextString("actorArn");
                    context.Writer.WriteTextString(publicRequest.ActorArn);
                }
                if (publicRequest.IsSetAggregationLevels())
                {
                    context.Writer.WriteTextString("aggregationLevels");
                    context.Writer.WriteStartArray(publicRequest.AggregationLevels.Count);
                    foreach (var publicRequestAggregationLevelsListValue in publicRequest.AggregationLevels)
                    {
                        context.Writer.WriteTextString(publicRequestAggregationLevelsListValue);
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetEndTime())
                {
                    context.Writer.WriteTextString("endTime");
                    context.Writer.WriteDateTime(publicRequest.EndTime.Value);
                }
                if (publicRequest.IsSetEnvironmentArn())
                {
                    context.Writer.WriteTextString("environmentArn");
                    context.Writer.WriteTextString(publicRequest.EnvironmentArn);
                }
                if (publicRequest.IsSetFilters())
                {
                    context.Writer.WriteTextString("filters");
                    context.Writer.WriteStartArray(publicRequest.Filters.Count);
                    foreach (var publicRequestFiltersListValue in publicRequest.Filters)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = ResourceActivitiesFilterMarshaller.Instance;
                        marshaller.Marshall(publicRequestFiltersListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetProject())
                {
                    context.Writer.WriteTextString("project");
                    context.Writer.WriteTextString(publicRequest.Project);
                }
                if (publicRequest.IsSetStartTime())
                {
                    context.Writer.WriteTextString("startTime");
                    context.Writer.WriteDateTime(publicRequest.StartTime.Value);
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

        private static readonly StartResourceActivitiesQueryRequestMarshaller _instance = new();

        internal static StartResourceActivitiesQueryRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static StartResourceActivitiesQueryRequestMarshaller Instance => _instance;
    }
}
