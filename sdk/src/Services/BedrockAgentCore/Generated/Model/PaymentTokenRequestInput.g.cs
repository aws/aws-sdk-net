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
    /// Vendor-specific token request configuration.
    /// </summary>
    public partial class PaymentTokenRequestInput
    {
        /// <summary>
        /// Gets and sets the property CoinbaseCdpTokenRequest. 
        /// <para>
        /// The Coinbase CDP token request.
        /// </para>
        /// </summary>
        public CoinbaseCdpTokenRequestInput CoinbaseCdpTokenRequest { get; set; }

        /// <summary>
        /// Checks to see if the CoinbaseCdpTokenRequest property is set.
        /// </summary>
        internal bool IsSetCoinbaseCdpTokenRequest() => this.CoinbaseCdpTokenRequest != null;

        /// <summary>
        /// Gets and sets the property PayPalTokenRequest. 
        /// <para>
        /// The PayPal token request. Returns a short-lived PayPal OAuth 2.0 access token.
        /// </para>
        /// </summary>
        public PayPalTokenRequestInput PayPalTokenRequest { get; set; }

        /// <summary>
        /// Checks to see if the PayPalTokenRequest property is set.
        /// </summary>
        internal bool IsSetPayPalTokenRequest() => this.PayPalTokenRequest != null;

        /// <summary>
        /// Gets and sets the property StripePrivyTokenRequest. 
        /// <para>
        /// The Stripe Privy token request.
        /// </para>
        /// </summary>
        public StripePrivyTokenRequestInput StripePrivyTokenRequest { get; set; }

        /// <summary>
        /// Checks to see if the StripePrivyTokenRequest property is set.
        /// </summary>
        internal bool IsSetStripePrivyTokenRequest() => this.StripePrivyTokenRequest != null;

        /// <summary>
        /// Gets and sets the property StripeTokenRequest. 
        /// <para>
        /// The Stripe token request. Returns the Stripe restricted key that the payment credential
        /// provider stores.
        /// </para>
        /// </summary>
        public StripeTokenRequestInput StripeTokenRequest { get; set; }

        /// <summary>
        /// Checks to see if the StripeTokenRequest property is set.
        /// </summary>
        internal bool IsSetStripeTokenRequest() => this.StripeTokenRequest != null;
    }
}
