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
    /// PayPal configuration - the merchant's own PayPal REST app (clientId/clientSecret created
    /// in the PayPal Developer Dashboard). AgentCore mints a short-lived OAuth2 access token
    /// from these credentials when you request a token. https://developer.paypal.com/api/rest/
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
        /// Gets and sets the property ClientSecretSource. Where the client secret is stored:
        /// MANAGED (inline) or EXTERNAL (Secrets Manager reference).
        /// </summary>
        public SecretSourceType ClientSecretSource { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretSource property is set.
        /// </summary>
        internal bool IsSetClientSecretSource() => this.ClientSecretSource != null;

        /// <summary>
        /// Gets and sets the property Environment. PayPal environment: LIVE or SANDBOX.
        /// </summary>
        [AWSProperty(Required = true)]
        public PayPalEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;
    }
}
