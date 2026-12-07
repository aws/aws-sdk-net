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
    /// Represents a payment intent
    /// </summary>
    public partial class PaymentIntent
    {
        /// <summary>
        /// Gets and sets the property AuthorizedAmount. The amount held at Authorize (for FUTURE);
        /// normally equal to checkoutDetails.totalAmount.
        /// </summary>
        public PaymentIntentAmount AuthorizedAmount { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizedAmount property is set.
        /// </summary>
        internal bool IsSetAuthorizedAmount() => this.AuthorizedAmount != null;

        /// <summary>
        /// Gets and sets the property BuyerApprovalStatus. Buyer Approval state for the current
        /// PaymentIntent version.
        /// </summary>
        [AWSProperty(Required = true)]
        public BuyerApprovalStatus BuyerApprovalStatus { get; set; }

        /// <summary>
        /// Checks to see if the BuyerApprovalStatus property is set.
        /// </summary>
        internal bool IsSetBuyerApprovalStatus() => this.BuyerApprovalStatus != null;

        /// <summary>
        /// Gets and sets the property CaptureStrategy. The capture timing strategy for this intent
        /// (INSTANT | FUTURE). Set at CreatePaymentIntent.
        /// </summary>
        public CaptureStrategy CaptureStrategy { get; set; }

        /// <summary>
        /// Checks to see if the CaptureStrategy property is set.
        /// </summary>
        internal bool IsSetCaptureStrategy() => this.CaptureStrategy != null;

        /// <summary>
        /// Gets and sets the property CapturedAmount. The cumulative amount captured across all
        /// captures (aggregate roll-up).
        /// </summary>
        public PaymentIntentAmount CapturedAmount { get; set; }

        /// <summary>
        /// Checks to see if the CapturedAmount property is set.
        /// </summary>
        internal bool IsSetCapturedAmount() => this.CapturedAmount != null;

        /// <summary>
        /// Gets and sets the property Captures. The captures created against this intent (populated
        /// on Get). Empty until first capture.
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
        /// Gets and sets the property CheckoutDetails. The checkout details for this payment
        /// intent.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentCheckoutDetails CheckoutDetails { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutDetails property is set.
        /// </summary>
        internal bool IsSetCheckoutDetails() => this.CheckoutDetails != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The timestamp when this payment intent was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property PartnerAuthorizationReference. The provider authorization
        /// reference produced at Authorize (Stripe pi_, PayPal authorization_id, Amazon Pay chargeId).
        /// Consumed by CapturePaymentIntent and CancelPaymentIntent.
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PartnerAuthorizationReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerAuthorizationReference property is set.
        /// </summary>
        internal bool IsSetPartnerAuthorizationReference() => this.PartnerAuthorizationReference != null;

        /// <summary>
        /// Gets and sets the property PartnerIntentReference. The PSP session reference created
        /// by InitiatePaymentIntent.
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PartnerIntentReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerIntentReference property is set.
        /// </summary>
        internal bool IsSetPartnerIntentReference() => this.PartnerIntentReference != null;

        /// <summary>
        /// Gets and sets the property PaymentConnectorId. The single connector selected when
        /// this payment intent was created.
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 211)]
        public string PaymentConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentConnectorId property is set.
        /// </summary>
        internal bool IsSetPaymentConnectorId() => this.PaymentConnectorId != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. The unique identifier for this payment
        /// intent.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string PaymentIntentId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentIntentId property is set.
        /// </summary>
        internal bool IsSetPaymentIntentId() => this.PaymentIntentId != null;

        /// <summary>
        /// Gets and sets the property PaymentManagerArn. The ARN of the payment manager that
        /// owns this payment intent.
        /// </summary>
        [AWSProperty(Required = true, Min = 66, Max = 2048)]
        public string PaymentManagerArn { get; set; }

        /// <summary>
        /// Checks to see if the PaymentManagerArn property is set.
        /// </summary>
        internal bool IsSetPaymentManagerArn() => this.PaymentManagerArn != null;

        /// <summary>
        /// Gets and sets the property Status. The current status of this payment intent.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The timestamp when this payment intent was last
        /// updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Version. The immutable version represented by this response.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version.HasValue;
    }
}
