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
    /// Container for the parameters to the CreatePaymentIntent operation. Create a new payment
    /// intent. A payment intent represents a customer's intention to make a payment. It captures
    /// the checkout details (line items, total amount, return URL) and serves as the entry
    /// point for the traditional payment flow before a specific connector is selected. Authentication:
    /// IAM or OAuth
    /// </summary>
    public partial class CreatePaymentIntentRequest : AmazonBedrockAgentCoreRequest
    {
        /// <summary>
        /// Gets and sets the property AgentName. The agent name associated with this request,
        /// used for observability.
        /// </summary>
        [AWSProperty(Max = 256)]
        public string AgentName { get; set; }

        /// <summary>
        /// Checks to see if the AgentName property is set.
        /// </summary>
        internal bool IsSetAgentName() => this.AgentName != null;

        /// <summary>
        /// Gets and sets the property CaptureStrategy. The capture timing strategy (INSTANT |
        /// FUTURE).
        /// </summary>
        [AWSProperty(Required = true)]
        public CaptureStrategy CaptureStrategy { get; set; }

        /// <summary>
        /// Checks to see if the CaptureStrategy property is set.
        /// </summary>
        internal bool IsSetCaptureStrategy() => this.CaptureStrategy != null;

        /// <summary>
        /// Gets and sets the property CheckoutDetails. The checkout details for this payment
        /// intent including line items and total amount.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentCheckoutDetails CheckoutDetails { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutDetails property is set.
        /// </summary>
        internal bool IsSetCheckoutDetails() => this.CheckoutDetails != null;

        /// <summary>
        /// Gets and sets the property ClientToken. Idempotency token to ensure request uniqueness.
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PaymentConnectorId. The connector used for this payment
        /// intent.
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 211)]
        public string PaymentConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentConnectorId property is set.
        /// </summary>
        internal bool IsSetPaymentConnectorId() => this.PaymentConnectorId != null;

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
        /// Gets and sets the property UserId. The user ID associated with this payment intent.
        /// </summary>
        [AWSProperty(Max = 120)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
