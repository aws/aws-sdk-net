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
    /// Stripe configuration: a restricted API key for the merchant's own Stripe account.
    /// You create the restricted key in the Stripe Dashboard. The key must be a restricted
    /// key (<c>rk_live_</c> or <c>rk_test_</c>); a secret key (<c>sk_</c>) or a publishable
    /// key (<c>pk_</c>) is rejected.
    /// </summary>
    public partial class StripeConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property PublishableKey. 
        /// <para>
        /// The Stripe publishable key, which begins with <c>pk_live_</c> or <c>pk_test_</c>.
        /// Optional. Its mode must match the restricted key's: use <c>pk_test_</c> with <c>rk_test_</c>
        /// and <c>pk_live_</c> with <c>rk_live_</c>.
        /// </para>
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
        /// Gets and sets the property RestrictedKeySource. 
        /// <para>
        /// Where the restricted key is stored. If you provide <c>restrictedKey</c> and omit this
        /// field, <c>MANAGED</c> is used.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MANAGED</c> - AgentCore stores the restricted key that you provide in <c>restrictedKey</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXTERNAL</c> - The restricted key is in your own Amazon Web Services Secrets Manager
        /// secret, referenced by <c>restrictedKeyConfig</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SecretSourceType RestrictedKeySource { get; set; }

        /// <summary>
        /// Checks to see if the RestrictedKeySource property is set.
        /// </summary>
        internal bool IsSetRestrictedKeySource() => this.RestrictedKeySource != null;
    }
}
