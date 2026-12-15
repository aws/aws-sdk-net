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
    /// The checkout details for a payment intent.
    /// </summary>
    public partial class PaymentIntentCheckoutDetails
    {
        /// <summary>
        /// Gets and sets the property AmountBreakdown. 
        /// <para>
        /// The shipping, tax, and discount that make up <c>totalAmount</c> together with the
        /// line items. If you omit it, none of them apply.
        /// </para>
        /// </summary>
        public PaymentIntentAmountBreakdown AmountBreakdown { get; set; }

        /// <summary>
        /// Checks to see if the AmountBreakdown property is set.
        /// </summary>
        internal bool IsSetAmountBreakdown() => this.AmountBreakdown != null;

        /// <summary>
        /// Gets and sets the property AmountMode. 
        /// <para>
        /// How the service interprets <c>totalAmount</c>. If you omit it, the default is <c>EXACT</c>.
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>EXACT</c> - Charges exactly the total amount. This is the default, for a purchase
        /// that the buyer completes now.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UPTO</c> - Treats the total amount as a maximum. Off-session charges can add up
        /// to this amount, and the service rejects any charge that would take the total above
        /// it. Use it with the <c>SETUP</c> capture strategy.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public AmountMode AmountMode { get; set; }

        /// <summary>
        /// Checks to see if the AmountMode property is set.
        /// </summary>
        internal bool IsSetAmountMode() => this.AmountMode != null;

        /// <summary>
        /// Gets and sets the property LineItems. 
        /// <para>
        /// The line items in this payment intent. When you provide line items, the sum of <c>amount</c>
        /// × <c>quantity</c> across them, plus <c>amountBreakdown.shipping</c> and <c>amountBreakdown.tax</c>,
        /// minus <c>amountBreakdown.discount</c>, must equal <c>totalAmount</c>. For a payment
        /// intent that uses the <c>UPTO</c> amount mode, where <c>totalAmount</c> is a maximum,
        /// the sum must not exceed it.
        /// </para>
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
        /// Gets and sets the property Merchant. 
        /// <para>
        /// The merchant (payee) that receives this payment. The service records the merchant
        /// when the buyer approves the payment intent, so the agent doesn't provide it at authorization.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Merchant Merchant { get; set; }

        /// <summary>
        /// Checks to see if the Merchant property is set.
        /// </summary>
        internal bool IsSetMerchant() => this.Merchant != null;

        /// <summary>
        /// Gets and sets the property ReferenceId. 
        /// <para>
        /// Your reference for this payment intent, such as an order number. The service sends
        /// it to the payment provider.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 127)]
        public string ReferenceId { get; set; }

        /// <summary>
        /// Checks to see if the ReferenceId property is set.
        /// </summary>
        internal bool IsSetReferenceId() => this.ReferenceId != null;

        /// <summary>
        /// Gets and sets the property ReturnUrl. 
        /// <para>
        /// The URL to redirect the buyer to after they select a payment method.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Checks to see if the ReturnUrl property is set.
        /// </summary>
        internal bool IsSetReturnUrl() => this.ReturnUrl != null;

        /// <summary>
        /// Gets and sets the property TotalAmount. 
        /// <para>
        /// The total amount of this payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentAmount TotalAmount { get; set; }

        /// <summary>
        /// Checks to see if the TotalAmount property is set.
        /// </summary>
        internal bool IsSetTotalAmount() => this.TotalAmount != null;
    }
}
