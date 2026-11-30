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
    /// CredentialsProviderConfiguration Marshaller
    /// </summary>
    public partial class CredentialsProviderConfigurationMarshaller : IRequestMarshaller<CredentialsProviderConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(CredentialsProviderConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAmazonPay())
            {
                context.Writer.WritePropertyName("amazonPay");
                context.Writer.WriteStartObject();

                var marshaller = PaymentCredentialProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.AmazonPay, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetAwsBilling())
            {
                context.Writer.WritePropertyName("awsBilling");
                context.Writer.WriteStartObject();

                var marshaller = AwsBillingConnectorConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.AwsBilling, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetCoinbaseCDP())
            {
                context.Writer.WritePropertyName("coinbaseCDP");
                context.Writer.WriteStartObject();

                var marshaller = PaymentCredentialProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.CoinbaseCDP, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetPayPal())
            {
                context.Writer.WritePropertyName("payPal");
                context.Writer.WriteStartObject();

                var marshaller = PaymentCredentialProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.PayPal, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStripe())
            {
                context.Writer.WritePropertyName("stripe");
                context.Writer.WriteStartObject();

                var marshaller = PaymentCredentialProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.Stripe, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStripePrivy())
            {
                context.Writer.WritePropertyName("stripePrivy");
                context.Writer.WriteStartObject();

                var marshaller = PaymentCredentialProviderConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.StripePrivy, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CredentialsProviderConfigurationMarshaller Instance = new CredentialsProviderConfigurationMarshaller();
    }
}
