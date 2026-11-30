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
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

using Amazon.BedrockAgentCore.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCore.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PaymentTokenRequestInput Marshaller
    /// </summary>
    public partial class PaymentTokenRequestInputMarshaller : IRequestMarshaller<PaymentTokenRequestInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PaymentTokenRequestInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCoinbaseCdpTokenRequest())
            {
                context.Writer.WritePropertyName("coinbaseCdpTokenRequest");
                context.Writer.WriteStartObject();

                var marshaller = CoinbaseCdpTokenRequestInputMarshaller.Instance;
                marshaller.Marshall(requestObject.CoinbaseCdpTokenRequest, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetPayPalTokenRequest())
            {
                context.Writer.WritePropertyName("payPalTokenRequest");
                context.Writer.WriteStartObject();

                var marshaller = PayPalTokenRequestInputMarshaller.Instance;
                marshaller.Marshall(requestObject.PayPalTokenRequest, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStripePrivyTokenRequest())
            {
                context.Writer.WritePropertyName("stripePrivyTokenRequest");
                context.Writer.WriteStartObject();

                var marshaller = StripePrivyTokenRequestInputMarshaller.Instance;
                marshaller.Marshall(requestObject.StripePrivyTokenRequest, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStripeTokenRequest())
            {
                context.Writer.WritePropertyName("stripeTokenRequest");
                context.Writer.WriteStartObject();

                var marshaller = StripeTokenRequestInputMarshaller.Instance;
                marshaller.Marshall(requestObject.StripeTokenRequest, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PaymentTokenRequestInputMarshaller Instance = new PaymentTokenRequestInputMarshaller();
    }
}
