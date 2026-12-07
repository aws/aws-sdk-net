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
    /// PaymentIntentCheckoutDetails Marshaller
    /// </summary>
    public partial class PaymentIntentCheckoutDetailsMarshaller : IRequestMarshaller<PaymentIntentCheckoutDetails, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PaymentIntentCheckoutDetails requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAmountBreakdown())
            {
                context.Writer.WritePropertyName("amountBreakdown");
                context.Writer.WriteStartObject();

                var marshaller = PaymentIntentAmountBreakdownMarshaller.Instance;
                marshaller.Marshall(requestObject.AmountBreakdown, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetAmountMode())
            {
                context.Writer.WritePropertyName("amountMode");
                context.Writer.WriteStringValue(requestObject.AmountMode);
            }

            if (requestObject.IsSetLineItems())
            {
                context.Writer.WritePropertyName("lineItems");
                context.Writer.WriteStartArray();
                foreach (var requestObjectLineItemsListValue in requestObject.LineItems)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = PaymentLineItemMarshaller.Instance;
                    marshaller.Marshall(requestObjectLineItemsListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMerchant())
            {
                context.Writer.WritePropertyName("merchant");
                context.Writer.WriteStartObject();

                var marshaller = MerchantMarshaller.Instance;
                marshaller.Marshall(requestObject.Merchant, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetReferenceId())
            {
                context.Writer.WritePropertyName("referenceId");
                context.Writer.WriteStringValue(requestObject.ReferenceId);
            }

            if (requestObject.IsSetReturnUrl())
            {
                context.Writer.WritePropertyName("returnUrl");
                context.Writer.WriteStringValue(requestObject.ReturnUrl);
            }

            if (requestObject.IsSetTotalAmount())
            {
                context.Writer.WritePropertyName("totalAmount");
                context.Writer.WriteStartObject();

                var marshaller = PaymentIntentAmountMarshaller.Instance;
                marshaller.Marshall(requestObject.TotalAmount, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PaymentIntentCheckoutDetailsMarshaller Instance = new PaymentIntentCheckoutDetailsMarshaller();
    }
}
