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
    /// Settings for a provider that obtains credentials from Okta. The Okta organization's
    /// domain determines its endpoints, so <c>oktaDomain</c> is required.
    /// </summary>
    public partial class OktaOAuthConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property ClientAuthenticationConfiguration.
        /// </summary>
        public ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ClientAuthenticationConfiguration property is set.
        /// </summary>
        internal bool IsSetClientAuthenticationConfiguration() => this.ClientAuthenticationConfiguration != null;

        /// <summary>
        /// Gets and sets the property OktaDomain. 
        /// <para>
        /// Okta org domain (e.g. "mycompany.okta.com"). Resolves per-tenant endpoints.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 253)]
        public string OktaDomain { get; set; }

        /// <summary>
        /// Checks to see if the OktaDomain property is set.
        /// </summary>
        internal bool IsSetOktaDomain() => this.OktaDomain != null;

        /// <summary>
        /// Gets and sets the property OnBehalfOfTokenExchangeConfiguration.
        /// </summary>
        public OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OnBehalfOfTokenExchangeConfiguration property is set.
        /// </summary>
        internal bool IsSetOnBehalfOfTokenExchangeConfiguration() => this.OnBehalfOfTokenExchangeConfiguration != null;
    }
}
