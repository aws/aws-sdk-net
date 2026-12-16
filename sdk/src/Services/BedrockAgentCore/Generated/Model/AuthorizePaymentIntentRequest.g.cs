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
    /// Container for the parameters to the AuthorizePaymentIntent operation. Authorizes a
    /// payment intent with its payment connector. For the <c>FUTURE</c> capture strategy,
    /// the funds are held and the payment intent moves to <c>AUTHORIZED</c>. For the <c>INSTANT</c>
    /// capture strategy, the funds are captured and the payment intent moves to <c>CAPTURED</c>.
    /// <para> For Stripe, this operation verifies the authorization that the buyer confirmed
    /// in the browser. For PayPal and Amazon Pay, this operation creates the authorization
    /// with the payment provider. </para>
    /// </summary>
    public partial class AuthorizePaymentIntentRequest : AmazonBedrockAgentCoreRequest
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
        /// Gets and sets the property PartnerCallbackResult. 
        /// <para>
        /// The result that the payment provider returns after the buyer completes the provider's
        /// checkout. The content depends on the payment provider:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Amazon Pay - Required. The Amazon Pay checkout session ID.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// PayPal - Not required.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Stripe - Not required. The buyer confirms the payment in the browser.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string PartnerCallbackResult { get; set; }

        /// <summary>
        /// Checks to see if the PartnerCallbackResult property is set.
        /// </summary>
        internal bool IsSetPartnerCallbackResult() => this.PartnerCallbackResult != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. 
        /// <para>
        /// The ID of the payment intent to authorize. The payment intent must be in the <c>INITIATED</c>
        /// status.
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
