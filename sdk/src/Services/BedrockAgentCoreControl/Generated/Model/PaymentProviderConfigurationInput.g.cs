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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// Provider configuration input — contains secrets for creation and update. Varies by
    /// vendor type.
    /// </summary>
    public partial class PaymentProviderConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property AmazonPayConfiguration. 
        /// <para>
        /// The Amazon Pay configuration.
        /// </para>
        /// </summary>
        public AmazonPayConfigurationInput AmazonPayConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AmazonPayConfiguration property is set.
        /// </summary>
        internal bool IsSetAmazonPayConfiguration() => this.AmazonPayConfiguration != null;

        /// <summary>
        /// Gets and sets the property CoinbaseCdpConfiguration. 
        /// <para>
        /// The Coinbase CDP configuration.
        /// </para>
        /// </summary>
        public CoinbaseCdpConfigurationInput CoinbaseCdpConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CoinbaseCdpConfiguration property is set.
        /// </summary>
        internal bool IsSetCoinbaseCdpConfiguration() => this.CoinbaseCdpConfiguration != null;

        /// <summary>
        /// Gets and sets the property PayPalConfiguration. 
        /// <para>
        /// The PayPal configuration.
        /// </para>
        /// </summary>
        public PayPalConfigurationInput PayPalConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the PayPalConfiguration property is set.
        /// </summary>
        internal bool IsSetPayPalConfiguration() => this.PayPalConfiguration != null;

        /// <summary>
        /// Gets and sets the property StripeConfiguration. 
        /// <para>
        /// The Stripe configuration.
        /// </para>
        /// </summary>
        public StripeConfigurationInput StripeConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the StripeConfiguration property is set.
        /// </summary>
        internal bool IsSetStripeConfiguration() => this.StripeConfiguration != null;

        /// <summary>
        /// Gets and sets the property StripePrivyConfiguration. 
        /// <para>
        /// The Stripe Privy configuration.
        /// </para>
        /// </summary>
        public StripePrivyConfigurationInput StripePrivyConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the StripePrivyConfiguration property is set.
        /// </summary>
        internal bool IsSetStripePrivyConfiguration() => this.StripePrivyConfiguration != null;
    }
}
