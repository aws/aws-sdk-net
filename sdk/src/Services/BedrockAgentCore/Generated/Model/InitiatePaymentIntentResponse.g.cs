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
    /// This is the response object from the InitiatePaymentIntent operation.
    /// </summary>
    public partial class InitiatePaymentIntentResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property PartnerIntentData. 
        /// <para>
        /// The data that your checkout page needs to show the payment provider's payment experience.
        /// </para>
        ///  
        /// <para>
        /// For the <c>SETUP</c> capture strategy, this contains the URL of the Stripe-hosted
        /// Checkout Session where the buyer saves a payment method without being charged. <c>InitiatePaymentIntent</c>
        /// creates this Checkout Session; <c>CreatePaymentIntent</c> doesn't.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public Amazon.Runtime.Documents.Document PartnerIntentData { get; set; }

        /// <summary>
        /// Checks to see if the PartnerIntentData property is set.
        /// </summary>
        internal bool IsSetPartnerIntentData() => !this.PartnerIntentData.IsNull();

        /// <summary>
        /// Gets and sets the property PartnerIntentReference. 
        /// <para>
        /// The payment provider's reference for the payment session, which your checkout page
        /// uses to show the provider's payment experience.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string PartnerIntentReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerIntentReference property is set.
        /// </summary>
        internal bool IsSetPartnerIntentReference() => this.PartnerIntentReference != null;

        /// <summary>
        /// Gets and sets the property PaymentConnectorId. 
        /// <para>
        /// The ID of the payment connector that the payment intent was initiated with.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 211)]
        public string PaymentConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentConnectorId property is set.
        /// </summary>
        internal bool IsSetPaymentConnectorId() => this.PaymentConnectorId != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. 
        /// <para>
        /// The ID of the payment intent that was initiated.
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
        /// The ARN of the payment manager.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 66, Max = 2048)]
        public string PaymentManagerArn { get; set; }

        /// <summary>
        /// Checks to see if the PaymentManagerArn property is set.
        /// </summary>
        internal bool IsSetPaymentManagerArn() => this.PaymentManagerArn != null;
    }
}
