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

using Amazon.SecurityHub.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.SecurityHub.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutProviderParameters Request Marshaller
    /// </summary>
    public partial class PutProviderParametersRequestMarshaller : IMarshaller<IRequest, PutProviderParametersRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutProviderParametersRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutProviderParametersRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.SecurityHub");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-10-26";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetMessageId())
            {
                throw new AmazonSecurityHubException("Request object does not have required field MessageId set");
            }
            request.AddPathResource("{MessageId}", StringUtils.FromString(publicRequest.MessageId));

            request.ResourcePath = "/providerparameters/{MessageId}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetClientToken())
            {
                context.Writer.WritePropertyName("ClientToken");
                context.Writer.WriteStringValue(publicRequest.ClientToken);
            }
            else
            {
                context.Writer.WritePropertyName("ClientToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetCustomerAccountId())
            {
                context.Writer.WritePropertyName("CustomerAccountId");
                context.Writer.WriteStringValue(publicRequest.CustomerAccountId);
            }
            if (publicRequest.IsSetFailedReason())
            {
                context.Writer.WritePropertyName("FailedReason");
                context.Writer.WriteStringValue(publicRequest.FailedReason);
            }
            if (publicRequest.IsSetProviderParameters())
            {
                context.Writer.WritePropertyName("ProviderParameters");
                context.Writer.WriteStartArray();
                foreach (var publicRequestProviderParametersListValue in publicRequest.ProviderParameters)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = ProviderParameterMarshaller.Instance;
                    marshaller.Marshall(publicRequestProviderParametersListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetProvisioningStatus())
            {
                context.Writer.WritePropertyName("ProvisioningStatus");
                context.Writer.WriteStringValue(publicRequest.ProvisioningStatus);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly PutProviderParametersRequestMarshaller _instance = new();

        internal static PutProviderParametersRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutProviderParametersRequestMarshaller Instance => _instance;
    }
}
