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

using Amazon.DataZone.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.DataZone.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateSubscriptionGrant Request Marshaller
    /// </summary>
    public partial class CreateSubscriptionGrantRequestMarshaller : IMarshaller<IRequest, CreateSubscriptionGrantRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateSubscriptionGrantRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateSubscriptionGrantRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.DataZone");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2018-05-10";
            request.HttpMethod = "POST";

            if (!publicRequest.IsSetDomainIdentifier())
            {
                throw new AmazonDataZoneException("Request object does not have required field DomainIdentifier set");
            }
            request.AddPathResource("{domainIdentifier}", StringUtils.FromString(publicRequest.DomainIdentifier));

            request.ResourcePath = "/v2/domains/{domainIdentifier}/subscription-grants";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAssetTargetNames())
            {
                context.Writer.WritePropertyName("assetTargetNames");
                context.Writer.WriteStartArray();
                foreach (var publicRequestAssetTargetNamesListValue in publicRequest.AssetTargetNames)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = AssetTargetNameMapMarshaller.Instance;
                    marshaller.Marshall(publicRequestAssetTargetNamesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetClientToken())
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(publicRequest.ClientToken);
            }
            else
            {
                context.Writer.WritePropertyName("clientToken");
                context.Writer.WriteStringValue(Guid.NewGuid().ToString());
            }
            if (publicRequest.IsSetEnvironmentIdentifier())
            {
                context.Writer.WritePropertyName("environmentIdentifier");
                context.Writer.WriteStringValue(publicRequest.EnvironmentIdentifier);
            }
            if (publicRequest.IsSetGrantedEntity())
            {
                context.Writer.WritePropertyName("grantedEntity");
                context.Writer.WriteStartObject();

                var marshaller = GrantedEntityInputMarshaller.Instance;
                marshaller.Marshall(publicRequest.GrantedEntity, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSubscribedLocation())
            {
                context.Writer.WritePropertyName("subscribedLocation");
                context.Writer.WriteStartObject();

                var marshaller = SubscribedLocationMarshaller.Instance;
                marshaller.Marshall(publicRequest.SubscribedLocation, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSubscribedPrincipal())
            {
                context.Writer.WritePropertyName("subscribedPrincipal");
                context.Writer.WriteStartObject();

                var marshaller = SubscribedPrincipalInputMarshaller.Instance;
                marshaller.Marshall(publicRequest.SubscribedPrincipal, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetSubscriptionTargetIdentifier())
            {
                context.Writer.WritePropertyName("subscriptionTargetIdentifier");
                context.Writer.WriteStringValue(publicRequest.SubscriptionTargetIdentifier);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly CreateSubscriptionGrantRequestMarshaller _instance = new();

        internal static CreateSubscriptionGrantRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateSubscriptionGrantRequestMarshaller Instance => _instance;
    }
}
