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

using Amazon.BedrockAgentCoreControl.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCoreControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PaymentProviderConfigurationInput Marshaller
    /// </summary>
    public partial class PaymentProviderConfigurationInputMarshaller : IRequestMarshaller<PaymentProviderConfigurationInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PaymentProviderConfigurationInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAmazonPayConfiguration())
            {
                context.Writer.WritePropertyName("amazonPayConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AmazonPayConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.AmazonPayConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetCoinbaseCdpConfiguration())
            {
                context.Writer.WritePropertyName("coinbaseCdpConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CoinbaseCdpConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.CoinbaseCdpConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetPayPalConfiguration())
            {
                context.Writer.WritePropertyName("payPalConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = PayPalConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.PayPalConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStripeConfiguration())
            {
                context.Writer.WritePropertyName("stripeConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = StripeConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.StripeConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStripePrivyConfiguration())
            {
                context.Writer.WritePropertyName("stripePrivyConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = StripePrivyConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.StripePrivyConfiguration, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PaymentProviderConfigurationInputMarshaller Instance = new PaymentProviderConfigurationInputMarshaller();
    }
}
