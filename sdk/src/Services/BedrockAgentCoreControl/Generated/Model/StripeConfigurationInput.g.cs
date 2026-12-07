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
    /// Stripe configuration - a restricted key the merchant creates in the Stripe Dashboard.
    /// Stripe documents these as restricted API keys: https://docs.stripe.com/keys/restricted-api-keys
    /// The key is supplied only as a Secrets Manager reference. AgentCore accepts a restricted
    /// key (`rk_live_*` or `rk_test_*`) and rejects a secret key (`sk_*`) or a publishable
    /// key (`pk_*`). Rotate by pointing restrictedKeyConfig at a new secret version.
    /// </summary>
    public partial class StripeConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property PublishableKey. Stripe publishable key (pk_live_* or pk_test_*).
        /// Optional. Public by Stripe's design, so it is stored as a plain attribute on the provider
        /// record, never in Secrets Manager. Its mode must match the restricted key's (pk_test_
        /// with rk_test_, pk_live_ with rk_live_).
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PublishableKey { get; set; }

        /// <summary>
        /// Checks to see if the PublishableKey property is set.
        /// </summary>
        internal bool IsSetPublishableKey() => this.PublishableKey != null;

        /// <summary>
        /// Gets and sets the property RestrictedKey. The restricted key value, supplied inline.
        /// Use this when AgentCore should own the secret (MANAGED): the service stores the value
        /// in a service-linked Secrets Manager secret. Mutually exclusive with restrictedKeyConfig.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 512)]
        public string RestrictedKey { get; set; }

        /// <summary>
        /// Checks to see if the RestrictedKey property is set.
        /// </summary>
        internal bool IsSetRestrictedKey() => this.RestrictedKey != null;

        /// <summary>
        /// Gets and sets the property RestrictedKeyConfig. Secrets Manager reference to a restricted
        /// key the merchant owns (EXTERNAL). Preferred over restrictedKey: the value never travels
        /// through this API, so it stays out of the CloudTrail request body and out of shell
        /// history. Mutually exclusive with restrictedKey.
        /// </summary>
        public SecretReference RestrictedKeyConfig { get; set; }

        /// <summary>
        /// Checks to see if the RestrictedKeyConfig property is set.
        /// </summary>
        internal bool IsSetRestrictedKeyConfig() => this.RestrictedKeyConfig != null;

        /// <summary>
        /// Gets and sets the property RestrictedKeySource. Who owns the Secrets Manager secret:
        /// MANAGED for AgentCore, EXTERNAL for the merchant. Optional — supply restrictedKey
        /// inline and MANAGED is implied, matching CoinbaseCDP and StripePrivy.
        /// </summary>
        public SecretSourceType RestrictedKeySource { get; set; }

        /// <summary>
        /// Checks to see if the RestrictedKeySource property is set.
        /// </summary>
        internal bool IsSetRestrictedKeySource() => this.RestrictedKeySource != null;
    }
}
