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
    /// A payment intent, which represents a buyer's intention to pay a merchant.
    /// </summary>
    public partial class PaymentIntent
    {
        /// <summary>
        /// Gets and sets the property AuthorizedAmount. 
        /// <para>
        /// The amount held at authorization, for the <c>FUTURE</c> capture strategy. It is normally
        /// equal to <c>checkoutDetails.totalAmount</c>.
        /// </para>
        /// </summary>
        public PaymentIntentAmount AuthorizedAmount { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizedAmount property is set.
        /// </summary>
        internal bool IsSetAuthorizedAmount() => this.AuthorizedAmount != null;

        /// <summary>
        /// Gets and sets the property BuyerApprovalStatus. 
        /// <para>
        /// The buyer approval status of the current version of the payment intent. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>BUYER_APPROVAL_REQUIRED</c> - The buyer hasn't started approving the current version
        /// of the payment intent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BUYER_APPROVAL_IN_PROGRESS</c> - The buyer opened the buyer approval URL and hasn't
        /// decided yet.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BUYER_APPROVAL_CONFIRMED</c> - The buyer approved the current version of the payment
        /// intent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BUYER_APPROVAL_REJECTED</c> - The buyer declined the current version of the payment
        /// intent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BUYER_APPROVAL_EXPIRED</c> - The buyer approval expired before the buyer decided.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public BuyerApprovalStatus BuyerApprovalStatus { get; set; }

        /// <summary>
        /// Checks to see if the BuyerApprovalStatus property is set.
        /// </summary>
        internal bool IsSetBuyerApprovalStatus() => this.BuyerApprovalStatus != null;

        /// <summary>
        /// Gets and sets the property CaptureStrategy. 
        /// <para>
        /// When the funds are captured. You set it when you create the payment intent. Valid
        /// values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INSTANT</c> - Captures the funds when the payment intent is authorized.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FUTURE</c> - Holds the funds when the payment intent is authorized, so that you
        /// can capture them later with <c>CapturePaymentIntent</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SETUP</c> - Saves a payment method without charging it. The service starts a Stripe-hosted
        /// Checkout Session in setup mode. Later <c>CapturePaymentIntent</c> calls charge the
        /// saved payment method off-session, one or more times, until the charges reach the total
        /// amount. Use it with the <c>UPTO</c> amount mode. Supported for Stripe payment connectors
        /// only.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public CaptureStrategy CaptureStrategy { get; set; }

        /// <summary>
        /// Checks to see if the CaptureStrategy property is set.
        /// </summary>
        internal bool IsSetCaptureStrategy() => this.CaptureStrategy != null;

        /// <summary>
        /// Gets and sets the property CapturedAmount. 
        /// <para>
        /// The total amount captured across all captures.
        /// </para>
        /// </summary>
        public PaymentIntentAmount CapturedAmount { get; set; }

        /// <summary>
        /// Checks to see if the CapturedAmount property is set.
        /// </summary>
        internal bool IsSetCapturedAmount() => this.CapturedAmount != null;

        /// <summary>
        /// Gets and sets the property Captures. 
        /// <para>
        /// The captures of this payment intent, returned by <c>GetPaymentIntent</c>. The list
        /// is empty until the first capture.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<Capture> Captures { get; set; } = AWSConfigs.InitializeCollections ? new List<Capture>() : null;

        /// <summary>
        /// Checks to see if the Captures property is set.
        /// </summary>
        internal bool IsSetCaptures() => this.Captures != null && (this.Captures.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CheckoutDetails. 
        /// <para>
        /// The checkout details for this payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentCheckoutDetails CheckoutDetails { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutDetails property is set.
        /// </summary>
        internal bool IsSetCheckoutDetails() => this.CheckoutDetails != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time when the payment intent was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property PartnerAuthorizationReference. 
        /// <para>
        /// The payment provider's authorization reference, such as the Stripe PaymentIntent ID,
        /// the PayPal authorization ID, or the Amazon Pay charge ID. It is used to capture or
        /// cancel the payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PartnerAuthorizationReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerAuthorizationReference property is set.
        /// </summary>
        internal bool IsSetPartnerAuthorizationReference() => this.PartnerAuthorizationReference != null;

        /// <summary>
        /// Gets and sets the property PartnerIntentReference. 
        /// <para>
        /// The payment provider's reference for the payment session that <c>InitiatePaymentIntent</c>
        /// created.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PartnerIntentReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerIntentReference property is set.
        /// </summary>
        internal bool IsSetPartnerIntentReference() => this.PartnerIntentReference != null;

        /// <summary>
        /// Gets and sets the property PaymentConnectorId. 
        /// <para>
        /// The ID of the payment connector that you specified when you created the payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 211)]
        public string PaymentConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentConnectorId property is set.
        /// </summary>
        internal bool IsSetPaymentConnectorId() => this.PaymentConnectorId != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. 
        /// <para>
        /// The ID of the payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string PaymentIntentId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentIntentId property is set.
        /// </summary>
        internal bool IsSetPaymentIntentId() => this.PaymentIntentId != null;

        /// <summary>
        /// Gets and sets the property PaymentManagerArn. 
        /// <para>
        /// The ARN of the payment manager that owns this payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 66, Max = 2048)]
        public string PaymentManagerArn { get; set; }

        /// <summary>
        /// Checks to see if the PaymentManagerArn property is set.
        /// </summary>
        internal bool IsSetPaymentManagerArn() => this.PaymentManagerArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the payment intent. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATED</c> - The payment intent was created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INITIATED</c> - The payment intent was initiated with the payment provider.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AUTHORIZED</c> - The funds are authorized (held) but not yet captured. Applies
        /// to the <c>FUTURE</c> capture strategy.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PARTIALLY_CAPTURED</c> - Part of the authorized funds was captured, and more captures
        /// can follow. For the <c>SETUP</c> capture strategy, part of the total amount was charged
        /// off-session, and more charges can follow until the total amount is reached.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CAPTURED</c> - The funds were captured.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - The payment failed, for example because it was declined, the authorization
        /// expired, or a terminal error occurred.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CANCELLED</c> - The payment intent was cancelled before authorization, or its
        /// authorization was voided.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SAVE_PENDING</c> - For the <c>SETUP</c> capture strategy, the Stripe-hosted setup
        /// Checkout Session was created and is waiting for the buyer to save a payment method.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SAVED</c> - For the <c>SETUP</c> capture strategy, a payment method was saved
        /// and can be charged off-session.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SAVE_FAILED</c> - For the <c>SETUP</c> capture strategy, the buyer abandoned or
        /// failed to save a payment method. This status is terminal.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REAUTH_REQUIRED</c> - For the <c>SETUP</c> capture strategy, the first off-session
        /// charge requires the buyer to authenticate again. This status is terminal. A later
        /// charge that requires authentication fails without changing a <c>PARTIALLY_CAPTURED</c>
        /// payment intent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PAYMENT_DECLINED</c> - For the <c>SETUP</c> capture strategy, the first off-session
        /// charge against the saved payment method was declined. This status is terminal. A later
        /// declined charge fails without changing a <c>PARTIALLY_CAPTURED</c> payment intent.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the payment intent was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version of the payment intent that this response represents. Buyer approval applies
        /// to a specific version.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version.HasValue;
    }
}
