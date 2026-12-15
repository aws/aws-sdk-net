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
    /// Stripe token response, containing the restricted key and, when the payment credential
    /// provider stores one, the publishable key.
    /// </summary>
    public partial class StripeTokenResponseOutput
    {
        /// <summary>
        /// Gets and sets the property BearerToken. 
        /// <para>
        /// The Stripe restricted key that the payment credential provider stores, with the <c>rk_live_</c>
        /// or <c>rk_test_</c> prefix. Send it in the <c>Authorization</c> header of Stripe API
        /// requests as a bearer token.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string BearerToken { get; set; }

        /// <summary>
        /// Checks to see if the BearerToken property is set.
        /// </summary>
        internal bool IsSetBearerToken() => this.BearerToken != null;

        /// <summary>
        /// Gets and sets the property PublishableKey. 
        /// <para>
        /// The Stripe publishable key, with the <c>pk_live_</c> or <c>pk_test_</c> prefix. Returned
        /// only when the payment credential provider stores one. A publishable key is meant for
        /// browser code, such as the Stripe Payment Element.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PublishableKey { get; set; }

        /// <summary>
        /// Checks to see if the PublishableKey property is set.
        /// </summary>
        internal bool IsSetPublishableKey() => this.PublishableKey != null;
    }
}
