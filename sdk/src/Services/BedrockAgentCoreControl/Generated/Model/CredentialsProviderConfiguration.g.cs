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
    /// The configuration for a payment connector. Specifies the payment provider type and
    /// either its associated credential provider or, for an Amazon Web Services Billing payment
    /// connector, its billing configuration.
    /// </summary>
    public partial class CredentialsProviderConfiguration
    {
        /// <summary>
        /// Gets and sets the property AmazonPay. 
        /// <para>
        /// The credential provider configuration for an Amazon Pay payment connector.
        /// </para>
        /// </summary>
        public PaymentCredentialProviderConfiguration AmazonPay { get; set; }

        /// <summary>
        /// Checks to see if the AmazonPay property is set.
        /// </summary>
        internal bool IsSetAmazonPay() => this.AmazonPay != null;

        /// <summary>
        /// Gets and sets the property AwsBilling. 
        /// <para>
        /// The configuration for an Amazon Web Services Billing payment connector. The service
        /// sets this configuration when it creates the connector and returns it in responses.
        /// Don't specify it when you create an Amazon Web Services Billing payment connector.
        /// </para>
        /// </summary>
        public AwsBillingConnectorConfiguration AwsBilling { get; set; }

        /// <summary>
        /// Checks to see if the AwsBilling property is set.
        /// </summary>
        internal bool IsSetAwsBilling() => this.AwsBilling != null;

        /// <summary>
        /// Gets and sets the property CoinbaseCDP. 
        /// <para>
        /// The credential provider configuration for a Coinbase CDP payment connector.
        /// </para>
        /// </summary>
        public PaymentCredentialProviderConfiguration CoinbaseCDP { get; set; }

        /// <summary>
        /// Checks to see if the CoinbaseCDP property is set.
        /// </summary>
        internal bool IsSetCoinbaseCDP() => this.CoinbaseCDP != null;

        /// <summary>
        /// Gets and sets the property PayPal. 
        /// <para>
        /// The credential provider configuration for a PayPal payment connector.
        /// </para>
        /// </summary>
        public PaymentCredentialProviderConfiguration PayPal { get; set; }

        /// <summary>
        /// Checks to see if the PayPal property is set.
        /// </summary>
        internal bool IsSetPayPal() => this.PayPal != null;

        /// <summary>
        /// Gets and sets the property Stripe. 
        /// <para>
        /// The credential provider configuration for a Stripe payment connector.
        /// </para>
        /// </summary>
        public PaymentCredentialProviderConfiguration Stripe { get; set; }

        /// <summary>
        /// Checks to see if the Stripe property is set.
        /// </summary>
        internal bool IsSetStripe() => this.Stripe != null;

        /// <summary>
        /// Gets and sets the property StripePrivy. 
        /// <para>
        /// The credential provider configuration for a Stripe Privy payment connector.
        /// </para>
        /// </summary>
        public PaymentCredentialProviderConfiguration StripePrivy { get; set; }

        /// <summary>
        /// Checks to see if the StripePrivy property is set.
        /// </summary>
        internal bool IsSetStripePrivy() => this.StripePrivy != null;
    }
}
