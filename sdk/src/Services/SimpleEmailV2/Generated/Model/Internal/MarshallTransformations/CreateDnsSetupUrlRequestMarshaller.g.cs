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

using Amazon.SimpleEmailV2.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.SimpleEmailV2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateDnsSetupUrl Request Marshaller
    /// </summary>
    public partial class CreateDnsSetupUrlRequestMarshaller : IMarshaller<IRequest, CreateDnsSetupUrlRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateDnsSetupUrlRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateDnsSetupUrlRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.SimpleEmailV2");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2019-09-27";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetEmailIdentity())
            {
                throw new AmazonSimpleEmailServiceV2Exception("Request object does not have required field EmailIdentity set");
            }
            request.AddPathResource("{EmailIdentity}", StringUtils.FromString(publicRequest.EmailIdentity));

            request.ResourcePath = "/v2/email/identities/{EmailIdentity}/dns-setup-url";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetBimi())
            {
                context.Writer.WritePropertyName("Bimi");
                context.Writer.WriteStartObject();

                var marshaller = DnsSetupBimiMarshaller.Instance;
                marshaller.Marshall(publicRequest.Bimi, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDkim())
            {
                context.Writer.WritePropertyName("Dkim");
                context.Writer.WriteStartObject();

                var marshaller = DnsSetupDkimMarshaller.Instance;
                marshaller.Marshall(publicRequest.Dkim, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDmarc())
            {
                context.Writer.WritePropertyName("Dmarc");
                context.Writer.WriteStartObject();

                var marshaller = DnsSetupDmarcMarshaller.Instance;
                marshaller.Marshall(publicRequest.Dmarc, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetMailFrom())
            {
                context.Writer.WritePropertyName("MailFrom");
                context.Writer.WriteStartObject();

                var marshaller = DnsSetupMailFromMarshaller.Instance;
                marshaller.Marshall(publicRequest.MailFrom, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetTracking())
            {
                context.Writer.WritePropertyName("Tracking");
                context.Writer.WriteStartObject();

                var marshaller = DnsSetupTrackingMarshaller.Instance;
                marshaller.Marshall(publicRequest.Tracking, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateDnsSetupUrlRequestMarshaller _instance = new();

        internal static CreateDnsSetupUrlRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateDnsSetupUrlRequestMarshaller Instance => _instance;
    }
}
