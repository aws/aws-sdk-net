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
    /// Vendor-specific token response configuration.
    /// </summary>
    public partial class PaymentTokenResponseOutput
    {
        /// <summary>
        /// Gets and sets the property CoinbaseCdpTokenResponse. 
        /// <para>
        /// The Coinbase CDP token response.
        /// </para>
        /// </summary>
        public CoinbaseCdpTokenResponseOutput CoinbaseCdpTokenResponse { get; set; }

        /// <summary>
        /// Checks to see if the CoinbaseCdpTokenResponse property is set.
        /// </summary>
        internal bool IsSetCoinbaseCdpTokenResponse() => this.CoinbaseCdpTokenResponse != null;

        /// <summary>
        /// Gets and sets the property PayPalTokenResponse. 
        /// <para>
        /// The PayPal token response, containing a short-lived OAuth 2.0 access token and its
        /// PayPal environment.
        /// </para>
        /// </summary>
        public PayPalTokenResponseOutput PayPalTokenResponse { get; set; }

        /// <summary>
        /// Checks to see if the PayPalTokenResponse property is set.
        /// </summary>
        internal bool IsSetPayPalTokenResponse() => this.PayPalTokenResponse != null;

        /// <summary>
        /// Gets and sets the property StripePrivyTokenResponse. 
        /// <para>
        /// The Stripe Privy token response.
        /// </para>
        /// </summary>
        public StripePrivyTokenResponseOutput StripePrivyTokenResponse { get; set; }

        /// <summary>
        /// Checks to see if the StripePrivyTokenResponse property is set.
        /// </summary>
        internal bool IsSetStripePrivyTokenResponse() => this.StripePrivyTokenResponse != null;

        /// <summary>
        /// Gets and sets the property StripeTokenResponse. 
        /// <para>
        /// The Stripe token response, containing the Stripe restricted key.
        /// </para>
        /// </summary>
        public StripeTokenResponseOutput StripeTokenResponse { get; set; }

        /// <summary>
        /// Checks to see if the StripeTokenResponse property is set.
        /// </summary>
        internal bool IsSetStripeTokenResponse() => this.StripeTokenResponse != null;
    }
}
