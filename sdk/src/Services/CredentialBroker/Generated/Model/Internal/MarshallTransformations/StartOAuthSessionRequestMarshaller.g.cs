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

using Amazon.CredentialBroker.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.CredentialBroker.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// StartOAuthSession Request Marshaller
    /// </summary>
    public partial class StartOAuthSessionRequestMarshaller : IMarshaller<IRequest, StartOAuthSessionRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((StartOAuthSessionRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(StartOAuthSessionRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.CredentialBroker");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-07-01";
            request.HttpMethod = "POST";

            request.ResourcePath = "/StartOAuthSession";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetAudiences())
            {
                context.Writer.WritePropertyName("audiences");
                context.Writer.WriteStartArray();
                foreach (var publicRequestAudiencesListValue in publicRequest.Audiences)
                {
                    context.Writer.WriteStringValue(publicRequestAudiencesListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetCredentialProviderArn())
            {
                context.Writer.WritePropertyName("credentialProviderArn");
                context.Writer.WriteStringValue(publicRequest.CredentialProviderArn);
            }
            if (publicRequest.IsSetCustomParameters())
            {
                context.Writer.WritePropertyName("customParameters");
                context.Writer.WriteStartObject();
                foreach (var publicRequestCustomParametersKvp in publicRequest.CustomParameters)
                {
                    context.Writer.WritePropertyName(publicRequestCustomParametersKvp.Key);
                    var publicRequestCustomParametersValue = publicRequestCustomParametersKvp.Value;
                    context.Writer.WriteStringValue(publicRequestCustomParametersValue);
                }
                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetCustomState())
            {
                context.Writer.WritePropertyName("customState");
                context.Writer.WriteStringValue(publicRequest.CustomState);
            }
            if (publicRequest.IsSetResources())
            {
                context.Writer.WritePropertyName("resources");
                context.Writer.WriteStartArray();
                foreach (var publicRequestResourcesListValue in publicRequest.Resources)
                {
                    context.Writer.WriteStringValue(publicRequestResourcesListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetScopes())
            {
                context.Writer.WritePropertyName("scopes");
                context.Writer.WriteStartArray();
                foreach (var publicRequestScopesListValue in publicRequest.Scopes)
                {
                    context.Writer.WriteStringValue(publicRequestScopesListValue);
                }
                context.Writer.WriteEndArray();
            }
            if (publicRequest.IsSetSessionBindingUrl())
            {
                context.Writer.WritePropertyName("sessionBindingUrl");
                context.Writer.WriteStringValue(publicRequest.SessionBindingUrl);
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly StartOAuthSessionRequestMarshaller _instance = new();

        internal static StartOAuthSessionRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static StartOAuthSessionRequestMarshaller Instance => _instance;
    }
}
