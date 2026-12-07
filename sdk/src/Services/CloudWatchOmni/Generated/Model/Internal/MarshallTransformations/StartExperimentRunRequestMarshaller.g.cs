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

using Amazon.CloudWatchOmni.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// StartExperimentRun Request Marshaller
    /// </summary>
    public partial class StartExperimentRunRequestMarshaller : IMarshaller<IRequest, StartExperimentRunRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((StartExperimentRunRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(StartExperimentRunRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CloudWatchOmni");
            request.Headers["smithy-protocol"] = "rpc-v2-cbor";
            request.Headers["Content-Type"] = "application/cbor";
            request.Headers["Accept"] = "application/cbor";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-01-01";
            request.HttpMethod = "POST";

            request.ResourcePath = "service/CloudWatchOmniFrontend/operation/StartExperimentRun";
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
                if (publicRequest.IsSetControl())
                {
                    context.Writer.WriteTextString("control");
                    context.Writer.WriteStartMap(null);

                    var marshaller = ControlSourceMarshaller.Instance;
                    marshaller.Marshall(publicRequest.Control, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetDataset())
                {
                    context.Writer.WriteTextString("dataset");
                    context.Writer.WriteStartMap(null);

                    var marshaller = ExperimentRunDatasetMarshaller.Instance;
                    marshaller.Marshall(publicRequest.Dataset, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetDescription())
                {
                    context.Writer.WriteTextString("description");
                    context.Writer.WriteTextString(publicRequest.Description);
                }
                if (publicRequest.IsSetEvaluators())
                {
                    context.Writer.WriteTextString("evaluators");
                    context.Writer.WriteStartArray(publicRequest.Evaluators.Count);
                    foreach (var publicRequestEvaluatorsListValue in publicRequest.Evaluators)
                    {
                        context.Writer.WriteStartMap(null);

                        var marshaller = ExperimentEvaluatorMarshaller.Instance;
                        marshaller.Marshall(publicRequestEvaluatorsListValue, context);

                        context.Writer.WriteEndMap();
                    }
                    context.Writer.WriteEndArray();
                }
                if (publicRequest.IsSetExperimentId())
                {
                    context.Writer.WriteTextString("experimentId");
                    context.Writer.WriteTextString(publicRequest.ExperimentId);
                }
                if (publicRequest.IsSetMetadata())
                {
                    context.Writer.WriteTextString("metadata");
                    context.Writer.WriteStartMap(null);
                    foreach (var publicRequestMetadataKvp in publicRequest.Metadata)
                    {
                        context.Writer.WriteTextString(publicRequestMetadataKvp.Key);
                        var publicRequestMetadataValue = publicRequestMetadataKvp.Value;
                        context.Writer.WriteTextString(publicRequestMetadataValue);
                    }
                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetRule())
                {
                    context.Writer.WriteTextString("rule");
                    context.Writer.WriteStartMap(null);

                    var marshaller = ExperimentRuleMarshaller.Instance;
                    marshaller.Marshall(publicRequest.Rule, context);

                    context.Writer.WriteEndMap();
                }
                if (publicRequest.IsSetTarget())
                {
                    context.Writer.WriteTextString("target");
                    context.Writer.WriteStartMap(null);

                    var marshaller = TargetConfigMarshaller.Instance;
                    marshaller.Marshall(publicRequest.Target, context);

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

        private static readonly StartExperimentRunRequestMarshaller _instance = new();

        internal static StartExperimentRunRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static StartExperimentRunRequestMarshaller Instance => _instance;
    }
}
