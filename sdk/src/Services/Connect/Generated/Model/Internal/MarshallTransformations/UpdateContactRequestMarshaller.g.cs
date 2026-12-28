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

using Amazon.Connect.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.Connect.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateContact Request Marshaller
    /// </summary>
    public partial class UpdateContactRequestMarshaller : IMarshaller<IRequest, UpdateContactRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateContactRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateContactRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Connect");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-08-08";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetContactId())
            {
                throw new AmazonConnectException("Request object does not have required field ContactId set");
            }
            request.AddPathResource("{ContactId}", StringUtils.FromString(publicRequest.ContactId));

            if (!publicRequest.IsSetInstanceId())
            {
                throw new AmazonConnectException("Request object does not have required field InstanceId set");
            }
            request.AddPathResource("{InstanceId}", StringUtils.FromString(publicRequest.InstanceId));

            request.ResourcePath = "/contacts/{InstanceId}/{ContactId}";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAdditionalRecipients())
            {
                context.Writer.WritePropertyName("AdditionalRecipients");
                context.Writer.WriteStartObject();

                var marshaller = NullableAdditionalRecipientsMarshaller.Instance;
                marshaller.Marshall(publicRequest.AdditionalRecipients, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetAgentContactHandlingConfig())
            {
                context.Writer.WritePropertyName("AgentContactHandlingConfig");
                context.Writer.WriteStartObject();

                var marshaller = AgentContactHandlingConfigMarshaller.Instance;
                marshaller.Marshall(publicRequest.AgentContactHandlingConfig, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetCustomerEndpoint())
            {
                context.Writer.WritePropertyName("CustomerEndpoint");
                context.Writer.WriteStartObject();

                var marshaller = EndpointMarshaller.Instance;
                marshaller.Marshall(publicRequest.CustomerEndpoint, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDescription())
            {
                context.Writer.WritePropertyName("Description");
                context.Writer.WriteStringValue(publicRequest.Description);
            }
            if (publicRequest.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStringValue(publicRequest.Name);
            }
            if (publicRequest.IsSetQueueInfo())
            {
                context.Writer.WritePropertyName("QueueInfo");
                context.Writer.WriteStartObject();

                var marshaller = QueueInfoInputMarshaller.Instance;
                marshaller.Marshall(publicRequest.QueueInfo, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetReferences())
            {
                context.Writer.WritePropertyName("References");
                context.Writer.WriteStartObject();
                foreach (var publicRequestReferencesKvp in publicRequest.References)
                {
                    context.Writer.WritePropertyName(publicRequestReferencesKvp.Key);
                    var publicRequestReferencesValue = publicRequestReferencesKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = ReferenceMarshaller.Instance;
                    marshaller.Marshall(publicRequestReferencesValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSegmentAttributes())
            {
                context.Writer.WritePropertyName("SegmentAttributes");
                context.Writer.WriteStartObject();
                foreach (var publicRequestSegmentAttributesKvp in publicRequest.SegmentAttributes)
                {
                    context.Writer.WritePropertyName(publicRequestSegmentAttributesKvp.Key);
                    var publicRequestSegmentAttributesValue = publicRequestSegmentAttributesKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = SegmentAttributeValueMarshaller.Instance;
                    marshaller.Marshall(publicRequestSegmentAttributesValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSystemEndpoint())
            {
                context.Writer.WritePropertyName("SystemEndpoint");
                context.Writer.WriteStartObject();

                var marshaller = EndpointMarshaller.Instance;
                marshaller.Marshall(publicRequest.SystemEndpoint, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetUserInfo())
            {
                context.Writer.WritePropertyName("UserInfo");
                context.Writer.WriteStartObject();

                var marshaller = UserInfoMarshaller.Instance;
                marshaller.Marshall(publicRequest.UserInfo, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly UpdateContactRequestMarshaller _instance = new();

        internal static UpdateContactRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateContactRequestMarshaller Instance => _instance;
    }
}
