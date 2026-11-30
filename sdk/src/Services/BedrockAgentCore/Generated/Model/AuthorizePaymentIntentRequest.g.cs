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
    /// Container for the parameters to the AuthorizePaymentIntent operation. Authorize a
    /// payment intent with its stored payment connector. Completes provider authorization
    /// and transitions the intent to AUTHORIZED (captureStrategy=FUTURE — funds held) or
    /// CAPTURED (captureStrategy=INSTANT — funds captured). For Stripe this is a server-side
    /// verify of the browser-confirmed authorization; for PayPal/Amazon Pay it is a mandatory
    /// server call that produces the authorization/charge-permission. The partnerCallbackResult
    /// varies by partner: - Stripe: not required (confirmed client-side) - PayPal: not required
    /// - Amazon Pay: amazonCheckoutSessionId (required) Authentication: IAM or OAuth
    /// </summary>
    public partial class AuthorizePaymentIntentRequest : AmazonBedrockAgentCoreRequest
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
        /// Gets and sets the property ClientToken. Idempotency token to ensure request uniqueness.
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PartnerCallbackResult. Optional callback result returned
        /// by the payment partner after browser interaction. Stripe and PayPal do not require
        /// it in the current flow; Amazon Pay uses it.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string PartnerCallbackResult { get; set; }

        /// <summary>
        /// Checks to see if the PartnerCallbackResult property is set.
        /// </summary>
        internal bool IsSetPartnerCallbackResult() => this.PartnerCallbackResult != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. The ID of the payment intent to authorize
        /// (must be in INITIATED status).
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
