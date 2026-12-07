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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// This is the response object from the CreateOneTimeCheckoutSession operation.
    /// </summary>
    public partial class CreateOneTimeCheckoutSessionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CheckoutSessionId. The ID of the created checkout session.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CheckoutSessionId { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutSessionId property is set.
        /// </summary>
        internal bool IsSetCheckoutSessionId() => this.CheckoutSessionId != null;

        /// <summary>
        /// Gets and sets the property CheckoutUrl. An absolute HTTP or HTTPS URL the buyer's
        /// browser is redirected to in order to complete payment.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string CheckoutUrl { get; set; }

        /// <summary>
        /// Checks to see if the CheckoutUrl property is set.
        /// </summary>
        internal bool IsSetCheckoutUrl() => this.CheckoutUrl != null;

        /// <summary>
        /// Gets and sets the property ExpiresAt. The time when the checkout session expires.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;
    }
}
