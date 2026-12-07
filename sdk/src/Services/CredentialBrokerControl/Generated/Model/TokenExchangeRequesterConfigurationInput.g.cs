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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// How the provider authenticates to the authorization server when making the token exchange
    /// request. Set exactly one member. This is separate from the provider's main client,
    /// so an exchange can present a different client than the one used to obtain the subject
    /// token.
    /// </summary>
    public partial class TokenExchangeRequesterConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property NoClient. 
        /// <para>
        /// Send no client credentials on the exchange request. Takes no parameters.
        /// </para>
        /// </summary>
        public Unit NoClient { get; set; }

        /// <summary>
        /// Checks to see if the NoClient property is set.
        /// </summary>
        internal bool IsSetNoClient() => this.NoClient != null;

        /// <summary>
        /// Gets and sets the property RequesterClientAuthenticationConfiguration. 
        /// <para>
        /// Authenticate the exchange request with these client credentials.
        /// </para>
        /// </summary>
        public ClientAuthenticationConfigurationInput RequesterClientAuthenticationConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the RequesterClientAuthenticationConfiguration property is set.
        /// </summary>
        internal bool IsSetRequesterClientAuthenticationConfiguration() => this.RequesterClientAuthenticationConfiguration != null;
    }
}
