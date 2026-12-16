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
    /// Container for the parameters to the CapturePaymentIntent operation. Captures funds
    /// for a payment intent. For the <c>FUTURE</c> capture strategy, this operation captures
    /// funds that were held at authorization. For the <c>SETUP</c> capture strategy, it charges
    /// the saved payment method off-session. You don't call this operation for the <c>INSTANT</c>
    /// capture strategy, which captures the funds at authorization. <para> The payment intent
    /// moves to <c>CAPTURED</c> when the full amount is captured, or to <c>PARTIALLY_CAPTURED</c>
    /// when part of it is. Supported for Stripe, PayPal, and Amazon Pay payment connectors.
    /// Amazon Pay supports one capture per authorization. </para> <para> If the payment provider
    /// accepts the capture but hasn't settled it yet, for example a PayPal capture with the
    /// status <c>PENDING</c>, the capture is returned with the status <c>CAPTURE_PENDING</c>.
    /// A pending capture isn't counted in the payment intent's <c>capturedAmount</c>, and
    /// the payment intent status doesn't change. Don't retry with a new <c>clientToken</c>,
    /// because the capture already exists with the payment provider. Later <c>CapturePaymentIntent</c>
    /// calls refresh pending captures, and <c>GetPaymentIntent</c> lists them. </para>
    /// </summary>
    public partial class CapturePaymentIntentRequest : AmazonBedrockAgentCoreRequest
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
        /// Gets and sets the property CaptureAmount. 
        /// <para>
        /// The amount to capture. If you omit it, the service captures the remaining authorized
        /// amount, or, for the <c>SETUP</c> capture strategy, charges the rest of the total amount.
        /// </para>
        /// </summary>
        public PaymentIntentAmount CaptureAmount { get; set; }

        /// <summary>
        /// Checks to see if the CaptureAmount property is set.
        /// </summary>
        internal bool IsSetCaptureAmount() => this.CaptureAmount != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier for this capture. The Amazon Web Services SDKs
        /// and the Amazon Web Services CLI generate one automatically.
        /// </para>
        ///  
        /// <para>
        /// Because you can capture a payment intent more than once, the token is what distinguishes
        /// a retry from a new capture. To retry a capture, use the same <c>clientToken</c>: the
        /// original result is returned, and the payment provider doesn't charge the buyer again.
        /// A new <c>clientToken</c> always requests a new capture.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. 
        /// <para>
        /// The ID of the payment intent to capture. The payment intent must be in the <c>AUTHORIZED</c>
        /// or <c>PARTIALLY_CAPTURED</c> status, or, for the <c>SETUP</c> capture strategy, in
        /// the <c>SAVED</c> status.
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
