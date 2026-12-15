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
    /// This is the response object from the CreateBuyerApprovalUrl operation.
    /// </summary>
    public partial class CreateBuyerApprovalUrlResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property BuyerApprovalUrl. 
        /// <para>
        /// The URL that opens buyer approval for the payment intent.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 4096)]
        public string BuyerApprovalUrl { get; set; }

        /// <summary>
        /// Checks to see if the BuyerApprovalUrl property is set.
        /// </summary>
        internal bool IsSetBuyerApprovalUrl() => this.BuyerApprovalUrl != null;

        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The time by which the URL must first be opened.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property PaymentIntentId. 
        /// <para>
        /// The ID of the payment intent that the buyer approval URL is for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string PaymentIntentId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentIntentId property is set.
        /// </summary>
        internal bool IsSetPaymentIntentId() => this.PaymentIntentId != null;

        /// <summary>
        /// Gets and sets the property PaymentIntentVersion. 
        /// <para>
        /// The version of the payment intent that the buyer approves through this URL.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? PaymentIntentVersion { get; set; }

        /// <summary>
        /// Checks to see if the PaymentIntentVersion property is set.
        /// </summary>
        internal bool IsSetPaymentIntentVersion() => this.PaymentIntentVersion.HasValue;
    }
}
