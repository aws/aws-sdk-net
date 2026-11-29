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

using Amazon.AppMonetization.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PlanDefinition Marshaller
    /// </summary>
    public partial class PlanDefinitionMarshaller : IRequestMarshaller<PlanDefinition, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PlanDefinition requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBillingCycle())
            {
                context.Writer.WritePropertyName("billingCycle");
                context.Writer.WriteStringValue(requestObject.BillingCycle);
            }

            if (requestObject.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(requestObject.Description);
            }

            if (requestObject.IsSetIncludedQuotas())
            {
                context.Writer.WritePropertyName("includedQuotas");
                context.Writer.WriteStartObject();
                foreach (var requestObjectIncludedQuotasKvp in requestObject.IncludedQuotas)
                {
                    context.Writer.WritePropertyName(requestObjectIncludedQuotasKvp.Key);
                    var requestObjectIncludedQuotasValue = requestObjectIncludedQuotasKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = AppQuotaConfigMarshaller.Instance;
                    marshaller.Marshall(requestObjectIncludedQuotasValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetPaymentFailurePolicy())
            {
                context.Writer.WritePropertyName("paymentFailurePolicy");
                context.Writer.WriteStartObject();

                var marshaller = PaymentFailurePolicyMarshaller.Instance;
                marshaller.Marshall(requestObject.PaymentFailurePolicy, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSubscriptionPrice())
            {
                context.Writer.WritePropertyName("subscriptionPrice");
                context.Writer.WriteStartObject();

                var marshaller = PriceMarshaller.Instance;
                marshaller.Marshall(requestObject.SubscriptionPrice, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTaxCode())
            {
                context.Writer.WritePropertyName("taxCode");
                context.Writer.WriteStringValue(requestObject.TaxCode);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PlanDefinitionMarshaller Instance = new PlanDefinitionMarshaller();
    }
}
