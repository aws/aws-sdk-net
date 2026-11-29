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

using Amazon.AppMonetization.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateAppPaymentRegistration Request Marshaller
    /// </summary>
    public partial class UpdateAppPaymentRegistrationRequestMarshaller : IMarshaller<IRequest, UpdateAppPaymentRegistrationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateAppPaymentRegistrationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateAppPaymentRegistrationRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.AppMonetization");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-07-26";
            request.HttpMethod = "PATCH";

            if (string.IsNullOrEmpty(publicRequest.Scope))
            {
                throw new AmazonAppMonetizationException("Request object does not have required field Scope set");
            }

            if (publicRequest.IsSetScope())
            {
                request.Parameters.Add("scope", StringUtils.FromString(publicRequest.Scope));
            }

            if (!publicRequest.IsSetAppId())
            {
                throw new AmazonAppMonetizationException("Request object does not have required field AppId set");
            }
            request.AddPathResource("{appId}", StringUtils.FromString(publicRequest.AppId));

            request.ResourcePath = "/apps/{appId}/payment";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetDeveloperAddress())
            {
                context.Writer.WritePropertyName("developerAddress");
                context.Writer.WriteStartObject();

                var marshaller = DeveloperAddressMarshaller.Instance;
                marshaller.Marshall(publicRequest.DeveloperAddress, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetDisplayName())
            {
                context.Writer.WritePropertyName("displayName");
                context.Writer.WriteStringValue(publicRequest.DisplayName);
            }
            if (publicRequest.IsSetEmail())
            {
                context.Writer.WritePropertyName("email");
                context.Writer.WriteStringValue(publicRequest.Email);
            }
            if (publicRequest.IsSetInvoiceLogo())
            {
                context.Writer.WritePropertyName("invoiceLogo");
                StringUtils.WriteBase64StringValue(context.Writer, publicRequest.InvoiceLogo);
            }
            if (publicRequest.IsSetLegalName())
            {
                context.Writer.WritePropertyName("legalName");
                context.Writer.WriteStringValue(publicRequest.LegalName);
            }
            if (publicRequest.IsSetPaymentRegistrationId())
            {
                context.Writer.WritePropertyName("paymentRegistrationId");
                context.Writer.WriteStringValue(publicRequest.PaymentRegistrationId);
            }
            if (publicRequest.IsSetSupportEmail())
            {
                context.Writer.WritePropertyName("supportEmail");
                context.Writer.WriteStringValue(publicRequest.SupportEmail);
            }
            if (publicRequest.IsSetSupportPhone())
            {
                context.Writer.WritePropertyName("supportPhone");
                context.Writer.WriteStringValue(publicRequest.SupportPhone);
            }
            if (publicRequest.IsSetTaxRegistrationNumber())
            {
                context.Writer.WritePropertyName("taxRegistrationNumber");
                context.Writer.WriteStringValue(publicRequest.TaxRegistrationNumber);
            }
            if (publicRequest.IsSetTaxRegistrations())
            {
                context.Writer.WritePropertyName("taxRegistrations");
                context.Writer.WriteStartArray();
                foreach (var publicRequestTaxRegistrationsListValue in publicRequest.TaxRegistrations)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = TaxRegistrationMarshaller.Instance;
                    marshaller.Marshall(publicRequestTaxRegistrationsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            request.UseQueryString = true;

            return request;
        }

        private static readonly UpdateAppPaymentRegistrationRequestMarshaller _instance = new();

        internal static UpdateAppPaymentRegistrationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateAppPaymentRegistrationRequestMarshaller Instance => _instance;
    }
}
