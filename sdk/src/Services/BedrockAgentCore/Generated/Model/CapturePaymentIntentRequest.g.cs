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
    /// Container for the parameters to the CapturePaymentIntent operation. Capture previously-authorized
    /// funds for a payment intent (FUTURE capture strategy). Settles funds held at Authorize
    /// using the intent's partnerAuthorizationReference. Transitions the intent to CAPTURED
    /// (full/final) or PARTIALLY_CAPTURED. Not used for INSTANT intents (already captured
    /// at Authorize). Supported for Stripe and PayPal. If the provider accepts the capture
    /// but has not settled it yet (e.g. PayPal capture status PENDING), the capture is returned
    /// with status CAPTURE_PENDING, it is not counted in the intent's capturedAmount, and
    /// the intent status is unchanged. Do not retry with a new clientToken: the capture already
    /// exists at the provider. Any later CapturePaymentIntent call first refreshes pending
    /// captures, and GetPaymentIntent lists them. Authentication: IAM or OAuth
    /// </summary>
    public partial class CapturePaymentIntentRequest : AmazonBedrockAgentCoreRequest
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
        /// Gets and sets the property CaptureAmount. The amount to capture. Omit to capture the
        /// remaining authorized amount.
        /// </summary>
        public PaymentIntentAmount CaptureAmount { get; set; }

        /// <summary>
        /// Checks to see if the CaptureAmount property is set.
        /// </summary>
        internal bool IsSetCaptureAmount() => this.CaptureAmount != null;

        /// <summary>
        /// Gets and sets the property ClientToken. Idempotency token identifying this capture.
        /// AWS SDKs and the CLI generate one automatically. An intent can be captured more than
        /// once (partial captures), so the service cannot tell a retry from a new capture on
        /// its own: the token is what makes them distinguishable. Reuse the same clientToken
        /// when retrying the same capture (the original result is returned and the provider is
        /// not charged again); a new clientToken always requests a new capture.
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. The ID of the payment intent to capture
        /// (must be in AUTHORIZED or PARTIALLY_CAPTURED status).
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
