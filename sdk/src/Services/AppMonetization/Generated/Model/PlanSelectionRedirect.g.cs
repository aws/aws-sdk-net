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
    /// A redirect to the hosted pricing page for the buyer to select a plan.
    /// </summary>
    public partial class PlanSelectionRedirect
    {
        /// <summary>
        /// Gets and sets the property ExpiresAt. The time when the single-use link in `pricingUrl`
        /// expires, 10 minutes after it was created.
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property PricingUrl. A hosted pricing page URL that carries a session
        /// token or a single-use link in its fragment. The link works once, until expiresAt or
        /// the end of the session if sooner.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string PricingUrl { get; set; }

        /// <summary>
        /// Checks to see if the PricingUrl property is set.
        /// </summary>
        internal bool IsSetPricingUrl() => this.PricingUrl != null;

        /// <summary>
        /// Gets and sets the property SessionToken. The checkout session token carried in the
        /// fragment of pricingUrl. Absent when pricingUrl carries a single-use link instead.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string SessionToken { get; set; }

        /// <summary>
        /// Checks to see if the SessionToken property is set.
        /// </summary>
        internal bool IsSetSessionToken() => this.SessionToken != null;
    }
}
