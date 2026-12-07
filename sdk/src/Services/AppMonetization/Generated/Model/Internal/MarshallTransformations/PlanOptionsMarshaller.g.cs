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
    /// PlanOptions Marshaller
    /// </summary>
    public partial class PlanOptionsMarshaller : IRequestMarshaller<PlanOptions, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PlanOptions requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAnnualPlanInclusion())
            {
                context.Writer.WritePropertyName("annualPlanInclusion");
                context.Writer.WriteStringValue(requestObject.AnnualPlanInclusion);
            }

            if (requestObject.IsSetCreditPackInclusion())
            {
                context.Writer.WritePropertyName("creditPackInclusion");
                context.Writer.WriteStringValue(requestObject.CreditPackInclusion);
            }

            if (requestObject.IsSetFreeTierInclusion())
            {
                context.Writer.WritePropertyName("freeTierInclusion");
                context.Writer.WriteStringValue(requestObject.FreeTierInclusion);
            }

            if (requestObject.IsSetMaxTierInclusion())
            {
                context.Writer.WritePropertyName("maxTierInclusion");
                context.Writer.WriteStringValue(requestObject.MaxTierInclusion);
            }

            if (requestObject.IsSetPlanPrices())
            {
                context.Writer.WritePropertyName("planPrices");
                context.Writer.WriteStartArray();
                foreach (var requestObjectPlanPricesListValue in requestObject.PlanPrices)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = PlanPriceMarshaller.Instance;
                    marshaller.Marshall(requestObjectPlanPricesListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetPricingModelPreference())
            {
                context.Writer.WritePropertyName("pricingModelPreference");
                context.Writer.WriteStringValue(requestObject.PricingModelPreference);
            }

            if (requestObject.IsSetPublishedPrice())
            {
                context.Writer.WritePropertyName("publishedPrice");
                context.Writer.WriteStartObject();

                var marshaller = PublishedPriceMarshaller.Instance;
                marshaller.Marshall(requestObject.PublishedPrice, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PlanOptionsMarshaller Instance = new PlanOptionsMarshaller();
    }
}
