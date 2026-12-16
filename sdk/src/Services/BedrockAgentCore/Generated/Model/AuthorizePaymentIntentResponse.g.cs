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
    /// This is the response object from the AuthorizePaymentIntent operation.
    /// </summary>
    public partial class AuthorizePaymentIntentResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Capture. 
        /// <para>
        /// The capture created at authorization, for the <c>INSTANT</c> capture strategy.
        /// </para>
        /// </summary>
        public Capture Capture { get; set; }

        /// <summary>
        /// Checks to see if the Capture property is set.
        /// </summary>
        internal bool IsSetCapture() => this.Capture != null;

        /// <summary>
        /// Gets and sets the property PaymentIntent. 
        /// <para>
        /// The updated payment intent. Its status is <c>AUTHORIZED</c> for the <c>FUTURE</c>
        /// capture strategy and <c>CAPTURED</c> for the <c>INSTANT</c> capture strategy. Its
        /// <c>partnerAuthorizationReference</c> contains the payment provider's authorization
        /// reference.
        /// </para>
        ///  
        /// <para>
        /// For the <c>INSTANT</c> capture strategy, if the payment provider accepted the capture
        /// but hasn't settled it (capture status <c>CAPTURE_PENDING</c>), the payment intent
        /// stays <c>INITIATED</c>. Call <c>AuthorizePaymentIntent</c> again to refresh it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PaymentIntent PaymentIntent { get; set; }

        /// <summary>
        /// Checks to see if the PaymentIntent property is set.
        /// </summary>
        internal bool IsSetPaymentIntent() => this.PaymentIntent != null;
    }
}
