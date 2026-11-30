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
    /// PayPal token response carrying the short-lived OAuth2 bearer and the environment it
    /// is valid in.
    /// </summary>
    public partial class PayPalTokenResponseOutput
    {
        /// <summary>
        /// Gets and sets the property BearerToken. Bearer credential for the Authorization header.
        /// A short-lived OAuth2 access token minted from the merchant's clientId/clientSecret.
        /// The caller applies it as `Authorization: Bearer &lt;bearerToken&gt;`.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string BearerToken { get; set; }

        /// <summary>
        /// Checks to see if the BearerToken property is set.
        /// </summary>
        internal bool IsSetBearerToken() => this.BearerToken != null;

        /// <summary>
        /// Gets and sets the property Environment. The provider's PayPal environment. The bearer
        /// is valid only against this environment's API: https://api-m.paypal.com for LIVE, https://api-m.sandbox.paypal.com
        /// for SANDBOX.
        /// </summary>
        public PayPalEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property Scope. Space-delimited OAuth2 scopes granted to the token,
        /// when PayPal returns them.
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property TokenExpiry. Unix timestamp (seconds) when the bearer token
        /// expires.
        /// </summary>
        public long? TokenExpiry { get; set; }

        /// <summary>
        /// Checks to see if the TokenExpiry property is set.
        /// </summary>
        internal bool IsSetTokenExpiry() => this.TokenExpiry.HasValue;
    }
}
