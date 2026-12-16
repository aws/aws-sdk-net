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

using Amazon.MarketplaceDiscovery.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.MarketplaceDiscovery.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for OfferTerm Object
    /// </summary>
    public partial class OfferTermUnmarshaller : IJsonUnmarshaller<OfferTerm, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public OfferTerm Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new OfferTerm();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("byolPricingTerm", targetDepth, ref reader))
                {
                    var unmarshaller = ByolPricingTermUnmarshaller.Instance;
                    unmarshalledObject.ByolPricingTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("commitmentTerm", targetDepth, ref reader))
                {
                    var unmarshaller = CommitmentTermUnmarshaller.Instance;
                    unmarshalledObject.CommitmentTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("configurableUpfrontPricingTerm", targetDepth, ref reader))
                {
                    var unmarshaller = ConfigurableUpfrontPricingTermUnmarshaller.Instance;
                    unmarshalledObject.ConfigurableUpfrontPricingTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("fixedUpfrontPricingTerm", targetDepth, ref reader))
                {
                    var unmarshaller = FixedUpfrontPricingTermUnmarshaller.Instance;
                    unmarshalledObject.FixedUpfrontPricingTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("freeTrialPricingTerm", targetDepth, ref reader))
                {
                    var unmarshaller = FreeTrialPricingTermUnmarshaller.Instance;
                    unmarshalledObject.FreeTrialPricingTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("legalTerm", targetDepth, ref reader))
                {
                    var unmarshaller = LegalTermUnmarshaller.Instance;
                    unmarshalledObject.LegalTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("netPaymentTerm", targetDepth, ref reader))
                {
                    var unmarshaller = NetPaymentTermUnmarshaller.Instance;
                    unmarshalledObject.NetPaymentTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("paymentScheduleTerm", targetDepth, ref reader))
                {
                    var unmarshaller = PaymentScheduleTermUnmarshaller.Instance;
                    unmarshalledObject.PaymentScheduleTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("recurringPaymentTerm", targetDepth, ref reader))
                {
                    var unmarshaller = RecurringPaymentTermUnmarshaller.Instance;
                    unmarshalledObject.RecurringPaymentTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("renewalTerm", targetDepth, ref reader))
                {
                    var unmarshaller = RenewalTermUnmarshaller.Instance;
                    unmarshalledObject.RenewalTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("supportTerm", targetDepth, ref reader))
                {
                    var unmarshaller = SupportTermUnmarshaller.Instance;
                    unmarshalledObject.SupportTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("usageBasedPricingTerm", targetDepth, ref reader))
                {
                    var unmarshaller = UsageBasedPricingTermUnmarshaller.Instance;
                    unmarshalledObject.UsageBasedPricingTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("validityTerm", targetDepth, ref reader))
                {
                    var unmarshaller = ValidityTermUnmarshaller.Instance;
                    unmarshalledObject.ValidityTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("variablePaymentTerm", targetDepth, ref reader))
                {
                    var unmarshaller = VariablePaymentTermUnmarshaller.Instance;
                    unmarshalledObject.VariablePaymentTerm = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static OfferTermUnmarshaller _instance = new OfferTermUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static OfferTermUnmarshaller Instance => _instance;
    }
}
