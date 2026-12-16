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

using Amazon.PaymentCryptographyData.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.PaymentCryptographyData.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// TranslatePinData Request Marshaller
    /// </summary>
    public partial class TranslatePinDataRequestMarshaller : IMarshaller<IRequest, TranslatePinDataRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((TranslatePinDataRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(TranslatePinDataRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.PaymentCryptographyData");
            request.Headers["Content-Type"] = "application/json";
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2022-02-03";
            request.HttpMethod = "POST";

            request.ResourcePath = "/pindata/translate";
#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            using var writer = new Utf8JsonWriter(((PooledContentStream)request.ContentStream).BufferWriter);
#else
            using var memoryStream = new MemoryStream();
            using var writer = new Utf8JsonWriter(memoryStream);
#endif
            writer.WriteStartObject();
            var context = new JsonMarshallerContext(request, writer);
            if (publicRequest.IsSetEncryptedPinBlock())
            {
                context.Writer.WritePropertyName("EncryptedPinBlock");
                context.Writer.WriteStringValue(publicRequest.EncryptedPinBlock);
            }
            if (publicRequest.IsSetIncomingAs2805Attributes())
            {
                context.Writer.WritePropertyName("IncomingAs2805Attributes");
                context.Writer.WriteStartObject();

                var marshaller = As2805PekDerivationAttributesMarshaller.Instance;
                marshaller.Marshall(publicRequest.IncomingAs2805Attributes, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetIncomingDukptAttributes())
            {
                context.Writer.WritePropertyName("IncomingDukptAttributes");
                context.Writer.WriteStartObject();

                var marshaller = DukptDerivationAttributesMarshaller.Instance;
                marshaller.Marshall(publicRequest.IncomingDukptAttributes, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetIncomingKeyIdentifier())
            {
                context.Writer.WritePropertyName("IncomingKeyIdentifier");
                context.Writer.WriteStringValue(publicRequest.IncomingKeyIdentifier);
            }
            if (publicRequest.IsSetIncomingTranslationAttributes())
            {
                context.Writer.WritePropertyName("IncomingTranslationAttributes");
                context.Writer.WriteStartObject();

                var marshaller = TranslationIsoFormatsMarshaller.Instance;
                marshaller.Marshall(publicRequest.IncomingTranslationAttributes, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetIncomingWrappedKey())
            {
                context.Writer.WritePropertyName("IncomingWrappedKey");
                context.Writer.WriteStartObject();

                var marshaller = WrappedKeyMarshaller.Instance;
                marshaller.Marshall(publicRequest.IncomingWrappedKey, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetIncomingZkaAttributes())
            {
                context.Writer.WritePropertyName("IncomingZkaAttributes");
                context.Writer.WriteStartObject();

                var marshaller = IncomingZkaPekDerivationAttributesMarshaller.Instance;
                marshaller.Marshall(publicRequest.IncomingZkaAttributes, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetOutgoingDukptAttributes())
            {
                context.Writer.WritePropertyName("OutgoingDukptAttributes");
                context.Writer.WriteStartObject();

                var marshaller = DukptDerivationAttributesMarshaller.Instance;
                marshaller.Marshall(publicRequest.OutgoingDukptAttributes, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetOutgoingKeyIdentifier())
            {
                context.Writer.WritePropertyName("OutgoingKeyIdentifier");
                context.Writer.WriteStringValue(publicRequest.OutgoingKeyIdentifier);
            }
            if (publicRequest.IsSetOutgoingTranslationAttributes())
            {
                context.Writer.WritePropertyName("OutgoingTranslationAttributes");
                context.Writer.WriteStartObject();

                var marshaller = TranslationIsoFormatsMarshaller.Instance;
                marshaller.Marshall(publicRequest.OutgoingTranslationAttributes, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetOutgoingWrappedKey())
            {
                context.Writer.WritePropertyName("OutgoingWrappedKey");
                context.Writer.WriteStartObject();

                var marshaller = WrappedKeyMarshaller.Instance;
                marshaller.Marshall(publicRequest.OutgoingWrappedKey, context);

                context.Writer.WriteEndObject();
            }
            if (publicRequest.IsSetOutgoingZkaAttributes())
            {
                context.Writer.WritePropertyName("OutgoingZkaAttributes");
                context.Writer.WriteStartObject();

                var marshaller = OutgoingZkaPekDerivationAttributesMarshaller.Instance;
                marshaller.Marshall(publicRequest.OutgoingZkaAttributes, context);

                context.Writer.WriteEndObject();
            }

            writer.WriteEndObject();
            writer.Flush();
#if NETFRAMEWORK
            request.Content = memoryStream.ToArray();
#endif

            return request;
        }

        private static readonly TranslatePinDataRequestMarshaller _instance = new();

        internal static TranslatePinDataRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static TranslatePinDataRequestMarshaller Instance => _instance;
    }
}
