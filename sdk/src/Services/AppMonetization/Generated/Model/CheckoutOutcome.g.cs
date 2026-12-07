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

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// The outcome of a subscription checkout. Exactly one member is set.
    /// </summary>
    public partial class CheckoutOutcome
    {
        /// <summary>
        /// Gets and sets the property PaymentNotRequired. The plan change needs no payment: a
        /// scheduled downgrade (effectiveAt is the next period boundary) or a change applied
        /// immediately or a no-op (effectiveAt is now).
        /// </summary>
        public SubscriptionChange PaymentNotRequired { get; set; }

        /// <summary>
        /// Checks to see if the PaymentNotRequired property is set.
        /// </summary>
        internal bool IsSetPaymentNotRequired() => this.PaymentNotRequired != null;

        /// <summary>
        /// Gets and sets the property PaymentRequired. The money must be collected (an upgrade
        /// with an amount due now, or a paid target that needs a card captured). Redirect the
        /// buyer to checkoutUrl.
        /// </summary>
        public CheckoutRedirect PaymentRequired { get; set; }

        /// <summary>
        /// Checks to see if the PaymentRequired property is set.
        /// </summary>
        internal bool IsSetPaymentRequired() => this.PaymentRequired != null;

        /// <summary>
        /// Gets and sets the property PlanSelectionRequired. The buyer must select a plan on
        /// the hosted pricing page at pricingUrl before checkout can proceed, because no planId
        /// was supplied.
        /// </summary>
        public PlanSelectionRedirect PlanSelectionRequired { get; set; }

        /// <summary>
        /// Checks to see if the PlanSelectionRequired property is set.
        /// </summary>
        internal bool IsSetPlanSelectionRequired() => this.PlanSelectionRequired != null;
    }
}
