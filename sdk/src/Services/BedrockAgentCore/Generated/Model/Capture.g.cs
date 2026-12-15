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
    /// A capture of funds for a payment intent. <c>CapturePaymentIntent</c> creates a capture,
    /// and so does <c>AuthorizePaymentIntent</c> for the <c>INSTANT</c> capture strategy.
    /// </summary>
    public partial class Capture
    {
        /// <summary>
        /// Gets and sets the property CaptureAmount. 
        /// <para>
        /// The amount captured.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentAmount CaptureAmount { get; set; }

        /// <summary>
        /// Checks to see if the CaptureAmount property is set.
        /// </summary>
        internal bool IsSetCaptureAmount() => this.CaptureAmount != null;

        /// <summary>
        /// Gets and sets the property CaptureId. 
        /// <para>
        /// The ID of the capture.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 23, Max = 23)]
        public string CaptureId { get; set; }

        /// <summary>
        /// Checks to see if the CaptureId property is set.
        /// </summary>
        internal bool IsSetCaptureId() => this.CaptureId != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time when the capture was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property PartnerCaptureReference. 
        /// <para>
        /// The payment provider's reference for the capture, such as the Stripe PaymentIntent
        /// or charge ID, or the PayPal or Amazon Pay capture ID.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PartnerCaptureReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerCaptureReference property is set.
        /// </summary>
        internal bool IsSetPartnerCaptureReference() => this.PartnerCaptureReference != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the capture. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CAPTURE_PENDING</c> - The payment provider accepted the capture but hasn't confirmed
        /// it yet, for example a PayPal capture with the status <c>PENDING</c> or an Amazon Pay
        /// capture with the status <c>Pending</c>. A pending capture isn't counted in the payment
        /// intent's <c>capturedAmount</c> until it settles.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CAPTURED</c> - The funds were captured.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - The capture failed.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public CaptureStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the capture was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
