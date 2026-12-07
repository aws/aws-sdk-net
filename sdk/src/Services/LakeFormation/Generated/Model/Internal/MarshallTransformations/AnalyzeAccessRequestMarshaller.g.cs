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

using Amazon.LakeFormation.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.LakeFormation.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AnalyzeAccess Request Marshaller
    /// </summary>
    public partial class AnalyzeAccessRequestMarshaller : IMarshaller<IRequest, AnalyzeAccessRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((AnalyzeAccessRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AnalyzeAccessRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.LakeFormation");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-03-31";
            request.HttpMethod = "POST";

            request.ResourcePath = "/AnalyzeAccess";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetContextAttributes())
            {
                context.Writer.WritePropertyName("ContextAttributes");
                context.Writer.WriteStartArray();
                foreach (var publicRequestContextAttributesListValue in publicRequest.ContextAttributes)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = ContextAttributeMarshaller.Instance;
                    marshaller.Marshall(publicRequestContextAttributesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetGroups())
            {
                context.Writer.WritePropertyName("Groups");
                context.Writer.WriteStartArray();
                foreach (var publicRequestGroupsListValue in publicRequest.Groups)
                {
                    context.Writer.WriteStringValue(publicRequestGroupsListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetPrincipal())
            {
                context.Writer.WritePropertyName("Principal");
                context.Writer.WriteStartObject();

                var marshaller = DataLakePrincipalMarshaller.Instance;
                marshaller.Marshall(publicRequest.Principal, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetResource())
            {
                context.Writer.WritePropertyName("Resource");
                context.Writer.WriteStartObject();

                var marshaller = ResourceMarshaller.Instance;
                marshaller.Marshall(publicRequest.Resource, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly AnalyzeAccessRequestMarshaller _instance = new();

        internal static AnalyzeAccessRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AnalyzeAccessRequestMarshaller Instance => _instance;
    }
}
