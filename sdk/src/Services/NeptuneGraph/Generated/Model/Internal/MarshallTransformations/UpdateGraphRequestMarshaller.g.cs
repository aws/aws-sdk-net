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
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
using System.Buffers;

using Amazon.NeptuneGraph.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.NeptuneGraph.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateGraph Request Marshaller
    /// </summary>
    public partial class UpdateGraphRequestMarshaller : IMarshaller<IRequest, UpdateGraphRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateGraphRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateGraphRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.NeptuneGraph");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2023-11-29";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetGraphIdentifier())
            {
                throw new AmazonNeptuneGraphException("Request object does not have required field GraphIdentifier set");
            }
            request.AddPathResource("{graphIdentifier}", StringUtils.FromString(publicRequest.GraphIdentifier));

            request.ResourcePath = "/graphs/{graphIdentifier}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetComputeConfiguration())
            {
                context.Writer.WritePropertyName("computeConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ComputeConfigurationMarshaller.Instance;
                marshaller.Marshall(publicRequest.ComputeConfiguration, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDeletionProtection())
            {
                context.Writer.WritePropertyName("deletionProtection");
                context.Writer.WriteBooleanValue(publicRequest.DeletionProtection.Value);
            }
            if (publicRequest.IsSetProvisionedMemory())
            {
                context.Writer.WritePropertyName("provisionedMemory");
                context.Writer.WriteNumberValue(publicRequest.ProvisionedMemory.Value);
            }
            if (publicRequest.IsSetPublicConnectivity())
            {
                context.Writer.WritePropertyName("publicConnectivity");
                context.Writer.WriteBooleanValue(publicRequest.PublicConnectivity.Value);
            }
            if (publicRequest.IsSetReplicaCount())
            {
                context.Writer.WritePropertyName("replicaCount");
                context.Writer.WriteNumberValue(publicRequest.ReplicaCount.Value);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateGraphRequestMarshaller _instance = new();

        internal static UpdateGraphRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateGraphRequestMarshaller Instance => _instance;
    }
}
