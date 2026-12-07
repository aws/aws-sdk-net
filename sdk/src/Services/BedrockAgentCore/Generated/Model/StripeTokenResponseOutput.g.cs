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
    /// Stripe token response carrying the bearer credential for the Authorization header.
    /// One member, because that is all a bearer partner needs. A MANUAL restricted key does
    /// not expire and only the merchant can revoke it, so there is no expiry to report. Task
    /// 06's QUICK_CREATE tokens do expire; adding an optional expiry member then is additive
    /// and breaks no client.
    /// </summary>
    public partial class StripeTokenResponseOutput
    {
        /// <summary>
        /// Gets and sets the property BearerToken. Bearer credential for the Authorization header.
        /// A merchant-created restricted key (rk_live_* or rk_test_*) for a MANUAL connector.
        /// The caller applies it as `Authorization: Bearer &lt;bearerToken&gt;`.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string BearerToken { get; set; }

        /// <summary>
        /// Checks to see if the BearerToken property is set.
        /// </summary>
        internal bool IsSetBearerToken() => this.BearerToken != null;

        /// <summary>
        /// Gets and sets the property PublishableKey. Stripe publishable key (pk_live_* or pk_test_*).
        /// Present only when one is stored on the provider. Public by design, so the caller returns
        /// it to the browser for the Payment Element.
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PublishableKey { get; set; }

        /// <summary>
        /// Checks to see if the PublishableKey property is set.
        /// </summary>
        internal bool IsSetPublishableKey() => this.PublishableKey != null;
    }
}
