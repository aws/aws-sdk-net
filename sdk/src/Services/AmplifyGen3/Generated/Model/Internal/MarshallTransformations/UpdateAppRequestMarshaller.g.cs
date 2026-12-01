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
    /// UpdateApp Request Marshaller
    /// </summary>
    public partial class UpdateAppRequestMarshaller : IMarshaller<IRequest, UpdateAppRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateAppRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateAppRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AmplifyGen3");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2025-09-18";
            request.HttpMethod = "PATCH";

            if (!publicRequest.IsSetAppName())
            {
                throw new AmazonAmplifyGen3Exception("Request object does not have required field AppName set");
            }
            request.AddPathResource("{AppName}", StringUtils.FromString(publicRequest.AppName));

            request.ResourcePath = "/apps/{AppName}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetBackend())
            {
                context.Writer.WritePropertyName("Backend");
                context.Writer.WriteStartObject();

                var marshaller = AppBackendRequestMarshaller.Instance;
                marshaller.Marshall(publicRequest.Backend, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSourceConfig())
            {
                context.Writer.WritePropertyName("SourceConfig");
                context.Writer.WriteStartObject();

                var marshaller = AppUpdateSourceConfigRequestMarshaller.Instance;
                marshaller.Marshall(publicRequest.SourceConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetWeb())
            {
                context.Writer.WritePropertyName("Web");
                context.Writer.WriteStartObject();

                var marshaller = AppUpdateWebConfigRequestMarshaller.Instance;
                marshaller.Marshall(publicRequest.Web, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateAppRequestMarshaller _instance = new();

        internal static UpdateAppRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateAppRequestMarshaller Instance => _instance;
    }
}
