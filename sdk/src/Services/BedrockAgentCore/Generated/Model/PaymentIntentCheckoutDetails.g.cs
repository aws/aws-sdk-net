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

namespace Amazon.BedrockAgentCore.Model
{
    /// <summary>
    /// Checkout details for a payment intent
    /// </summary>
    public partial class PaymentIntentCheckoutDetails
    {
        /// <summary>
        /// Gets and sets the property AmountBreakdown. The shipping, tax and discount that make
        /// up `totalAmount` alongside the line items. Optional; absent means none of them apply.
        /// </summary>
        public PaymentIntentAmountBreakdown AmountBreakdown { get; set; }

        /// <summary>
        /// Checks to see if the AmountBreakdown property is set.
        /// </summary>
        internal bool IsSetAmountBreakdown() => this.AmountBreakdown != null;

        /// <summary>
        /// Gets and sets the property AmountMode. How to interpret totalAmount. EXACT (default)
        /// charges totalAmount exactly. UPTO treats totalAmount as a ceiling for the save-and-reuse
        /// flow: off-session charges accumulate up to it, and the service rejects any charge
        /// that would take the total above it. Optional; absent means EXACT, so existing callers
        /// are unaffected.
        /// </summary>
        public AmountMode AmountMode { get; set; }

        /// <summary>
        /// Checks to see if the AmountMode property is set.
        /// </summary>
        internal bool IsSetAmountMode() => this.AmountMode != null;

        /// <summary>
        /// Gets and sets the property LineItems. The line items included in this payment intent.
        /// When present, the service requires the sum of `amount` × `quantity` across them, plus
        /// `amountBreakdown.shipping` and `amountBreakdown.tax`, minus `amountBreakdown.discount`,
        /// to equal `totalAmount`, or, for a SETUP intent whose `totalAmount` is an UPTO ceiling,
        /// not to exceed it.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<PaymentLineItem> LineItems { get; set; } = AWSConfigs.InitializeCollections ? new List<PaymentLineItem>() : null;

        /// <summary>
        /// Checks to see if the LineItems property is set.
        /// </summary>
        internal bool IsSetLineItems() => this.LineItems != null && (this.LineItems.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Merchant. The merchant (payee) that receives this payment.
        /// The service copies it into the Payment Mandate `payee` when the buyer confirms, so
        /// the payee is trusted server state — the agent does not supply it at authorization.
        /// </summary>
        [AWSProperty(Required = true)]
        public Merchant Merchant { get; set; }

        /// <summary>
        /// Checks to see if the Merchant property is set.
        /// </summary>
        internal bool IsSetMerchant() => this.Merchant != null;

        /// <summary>
        /// Gets and sets the property ReferenceId. The merchant's reference identifier. The service
        /// sends it to the payment provider. Optional.
        /// </summary>
        [AWSProperty(Min = 1, Max = 127)]
        public string ReferenceId { get; set; }

        /// <summary>
        /// Checks to see if the ReferenceId property is set.
        /// </summary>
        internal bool IsSetReferenceId() => this.ReferenceId != null;

        /// <summary>
        /// Gets and sets the property ReturnUrl. The URL to redirect to after payment selection.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Checks to see if the ReturnUrl property is set.
        /// </summary>
        internal bool IsSetReturnUrl() => this.ReturnUrl != null;

        /// <summary>
        /// Gets and sets the property TotalAmount. The total amount for this payment intent.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentAmount TotalAmount { get; set; }

        /// <summary>
        /// Checks to see if the TotalAmount property is set.
        /// </summary>
        internal bool IsSetTotalAmount() => this.TotalAmount != null;
    }
}
