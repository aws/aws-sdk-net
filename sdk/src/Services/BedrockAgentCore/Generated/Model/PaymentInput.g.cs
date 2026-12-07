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
    /// The payment input details, which vary by payment type.
    /// </summary>
    public partial class PaymentInput
    {
        /// <summary>
        /// Gets and sets the property AwsBillingX402. 
        /// <para>
        /// Input for an Amazon Web Services Billing x402 payment, which pays an Amazon Web Services
        /// Marketplace seller's quote and charges it to the Amazon Web Services account that
        /// owns the payment manager.
        /// </para>
        /// </summary>
        public AwsBillingX402PaymentInput AwsBillingX402 { get; set; }

        /// <summary>
        /// Checks to see if the AwsBillingX402 property is set.
        /// </summary>
        internal bool IsSetAwsBillingX402() => this.AwsBillingX402 != null;

        /// <summary>
        /// Gets and sets the property CryptoX402. 
        /// <para>
        /// Input for a crypto X402 payment.
        /// </para>
        /// </summary>
        public CryptoX402PaymentInput CryptoX402 { get; set; }

        /// <summary>
        /// Checks to see if the CryptoX402 property is set.
        /// </summary>
        internal bool IsSetCryptoX402() => this.CryptoX402 != null;

        /// <summary>
        /// Gets and sets the property Mpp.
        /// </summary>
        public MppPaymentInput Mpp { get; set; }

        /// <summary>
        /// Checks to see if the Mpp property is set.
        /// </summary>
        internal bool IsSetMpp() => this.Mpp != null;
    }
}
