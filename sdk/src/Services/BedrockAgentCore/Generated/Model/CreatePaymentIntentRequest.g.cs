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
    /// Container for the parameters to the CreatePaymentIntent operation. Amazon Bedrock
    /// AgentCore Payments (AgentCore Payments) lets you create and manage payment intents,
    /// which represent a buyer's intention to pay a merchant. <c>CreatePaymentIntent</c>
    /// creates a payment intent that records the checkout details, such as the line items,
    /// the total amount, and the return URL, and the payment connector that processes the
    /// payment. <para> Before the payment can proceed, the buyer approves the payment intent
    /// through the URL that <c>CreateBuyerApprovalUrl</c> returns. </para>
    /// </summary>
    public partial class CreatePaymentIntentRequest : AmazonBedrockAgentCoreRequest
    {
        /// <summary>
        /// Gets and sets the property AgentName. 
        /// <para>
        /// The agent name associated with this request, used for observability.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 256)]
        public string AgentName { get; set; }

        /// <summary>
        /// Checks to see if the AgentName property is set.
        /// </summary>
        internal bool IsSetAgentName() => this.AgentName != null;

        /// <summary>
        /// Gets and sets the property CaptureStrategy. 
        /// <para>
        /// When the funds are captured. Valid values:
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
        [AWSProperty(Required = true)]
        public CaptureStrategy CaptureStrategy { get; set; }

        /// <summary>
        /// Checks to see if the CaptureStrategy property is set.
        /// </summary>
        internal bool IsSetCaptureStrategy() => this.CaptureStrategy != null;

        /// <summary>
        /// Gets and sets the property CheckoutDetails. 
        /// <para>
        /// The checkout details for this payment intent, including the line items and the total
        /// amount.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentCheckoutDetails CheckoutDetails { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutDetails property is set.
        /// </summary>
        internal bool IsSetCheckoutDetails() => this.CheckoutDetails != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PaymentConnectorId. 
        /// <para>
        /// The ID of the payment connector that processes this payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 211)]
        public string PaymentConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentConnectorId property is set.
        /// </summary>
        internal bool IsSetPaymentConnectorId() => this.PaymentConnectorId != null;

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
        /// Gets and sets the property UserId. 
        /// <para>
        /// The user ID associated with this payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 120)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
