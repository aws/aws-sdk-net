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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// PayPal configuration: the client ID and client secret of the merchant's own PayPal
    /// REST app, which you create in the PayPal Developer Dashboard. AgentCore uses them
    /// to get a short-lived OAuth 2.0 access token when you request a payment token.
    /// </summary>
    public partial class PayPalConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property ClientId. PayPal REST app client ID.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property ClientSecret. Inline client secret. AgentCore stores it
        /// for you (clientSecretSource MANAGED). Mutually exclusive with clientSecretConfig.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 512)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecret property is set.
        /// </summary>
        internal bool IsSetClientSecret() => this.ClientSecret != null;

        /// <summary>
        /// Gets and sets the property ClientSecretConfig. Reference to your Secrets Manager secret
        /// that holds the client secret (EXTERNAL). Mutually exclusive with clientSecret.
        /// </summary>
        public SecretReference ClientSecretConfig { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretConfig property is set.
        /// </summary>
        internal bool IsSetClientSecretConfig() => this.ClientSecretConfig != null;

        /// <summary>
        /// Gets and sets the property ClientSecretSource. 
        /// <para>
        /// Where the client secret is stored. If you provide <c>clientSecret</c> and omit this
        /// field, <c>MANAGED</c> is used.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MANAGED</c> - AgentCore stores the client secret that you provide in <c>clientSecret</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXTERNAL</c> - The client secret is in your own Amazon Web Services Secrets Manager
        /// secret, referenced by <c>clientSecretConfig</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SecretSourceType ClientSecretSource { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretSource property is set.
        /// </summary>
        internal bool IsSetClientSecretSource() => this.ClientSecretSource != null;

        /// <summary>
        /// Gets and sets the property Environment. 
        /// <para>
        /// The PayPal environment that the REST app belongs to.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LIVE</c> - The PayPal production environment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SANDBOX</c> - The PayPal sandbox environment, for testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PayPalEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;
    }
}
