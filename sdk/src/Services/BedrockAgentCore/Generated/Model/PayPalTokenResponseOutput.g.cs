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
    /// PayPal token response, containing a short-lived OAuth 2.0 access token and the PayPal
    /// environment that the token is valid in.
    /// </summary>
    public partial class PayPalTokenResponseOutput
    {
        /// <summary>
        /// Gets and sets the property BearerToken. 
        /// <para>
        /// A short-lived PayPal OAuth 2.0 access token, created from the client ID and client
        /// secret that the payment credential provider stores. Send it in the <c>Authorization</c>
        /// header of PayPal API requests as a bearer token.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string BearerToken { get; set; }

        /// <summary>
        /// Checks to see if the BearerToken property is set.
        /// </summary>
        internal bool IsSetBearerToken() => this.BearerToken != null;

        /// <summary>
        /// Gets and sets the property Environment. 
        /// <para>
        /// The PayPal environment that the access token is valid in. Use the token only with
        /// that environment's API. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LIVE</c> - The PayPal live environment (<c>https://api-m.paypal.com</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SANDBOX</c> - The PayPal sandbox environment (<c>https://api-m.sandbox.paypal.com</c>).
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public PayPalEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property Scope. 
        /// <para>
        /// The OAuth 2.0 scopes granted to the access token, separated by spaces. Returned when
        /// PayPal provides them.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 2048)]
        public string Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property TokenExpiry. 
        /// <para>
        /// The time when the access token expires, as a Unix timestamp in seconds.
        /// </para>
        /// </summary>
        public long? TokenExpiry { get; set; }

        /// <summary>
        /// Checks to see if the TokenExpiry property is set.
        /// </summary>
        internal bool IsSetTokenExpiry() => this.TokenExpiry.HasValue;
    }
}
