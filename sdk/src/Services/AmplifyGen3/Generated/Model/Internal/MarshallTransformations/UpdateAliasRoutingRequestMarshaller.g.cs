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

using Amazon.AmplifyGen3.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AmplifyGen3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateAliasRouting Request Marshaller
    /// </summary>
    public partial class UpdateAliasRoutingRequestMarshaller : IMarshaller<IRequest, UpdateAliasRoutingRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateAliasRoutingRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateAliasRoutingRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AmplifyGen3");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-09-18";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetAliasName())
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field AliasName set");
            }
            request.AddPathResource("{AliasName}", StringUtils.FromString(publicRequest.AliasName));

            if (!publicRequest.IsSetAppName())
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field AppName set");
            }
            request.AddPathResource("{AppName}", StringUtils.FromString(publicRequest.AppName));

            if (!publicRequest.IsSetEnvironmentName())
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field EnvironmentName set");
            }
            request.AddPathResource("{EnvironmentName}", StringUtils.FromString(publicRequest.EnvironmentName));

            request.ResourcePath = "/apps/{AppName}/environments/{EnvironmentName}/aliases/{AliasName}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetGradualRolloutConfig())
            {
                context.Writer.WritePropertyName("GradualRolloutConfig");
                context.Writer.WriteStartObject();

                var marshaller = GradualRolloutConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.GradualRolloutConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetRoutingConfig())
            {
                context.Writer.WritePropertyName("RoutingConfig");
                context.Writer.WriteStartArray();
                foreach (var publicRequestRoutingConfigListValue in publicRequest.RoutingConfig)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = RoutingConfigEntryMarshaller.Instance;
                    marshaller.Marshall(publicRequestRoutingConfigListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateAliasRoutingRequestMarshaller _instance = new();

        internal static UpdateAliasRoutingRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateAliasRoutingRequestMarshaller Instance => _instance;
    }
}
