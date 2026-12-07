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
    /// A capture of previously-authorized funds against a payment intent. Created by CapturePaymentIntent
    /// (FUTURE) or at Authorize (INSTANT).
    /// </summary>
    public partial class Capture
    {
        /// <summary>
        /// Gets and sets the property CaptureAmount. The amount captured.
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntentAmount CaptureAmount { get; set; }

        /// <summary>
        /// Checks to see if the CaptureAmount property is set.
        /// </summary>
        internal bool IsSetCaptureAmount() => this.CaptureAmount != null;

        /// <summary>
        /// Gets and sets the property CaptureId. The AgentCore identifier for this capture.
        /// </summary>
        [AWSProperty(Required = true, Min = 23, Max = 23)]
        public string CaptureId { get; set; }

        /// <summary>
        /// Checks to see if the CaptureId property is set.
        /// </summary>
        internal bool IsSetCaptureId() => this.CaptureId != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The timestamp when this capture was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property PartnerCaptureReference. The provider capture reference
        /// (Stripe the pi/charge, PayPal/Amazon Pay capture id).
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PartnerCaptureReference { get; set; }

        /// <summary>
        /// Checks to see if the PartnerCaptureReference property is set.
        /// </summary>
        internal bool IsSetPartnerCaptureReference() => this.PartnerCaptureReference != null;

        /// <summary>
        /// Gets and sets the property Status. The status of this capture.
        /// </summary>
        [AWSProperty(Required = true)]
        public CaptureStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The timestamp when this capture was last updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
