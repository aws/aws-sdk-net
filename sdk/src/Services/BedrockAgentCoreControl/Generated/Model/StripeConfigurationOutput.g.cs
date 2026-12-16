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
    /// Stripe configuration output, with the ARN of the secret that holds the restricted
    /// key.
    /// </summary>
    public partial class StripeConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property ConnectedAccountId. The Stripe account the restricted key
        /// belongs to. Reserved, and not populated yet: resolving it needs a Stripe GET /v1/account
        /// call the service does not make. Treat it as server-written and immutable — no request
        /// member sets it, and an update carries the stored value forward untouched. The check
        /// that a rotated key still belongs to the same Stripe account is NOT implemented, so
        /// do not rely on this field as a control.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ConnectedAccountId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectedAccountId property is set.
        /// </summary>
        internal bool IsSetConnectedAccountId() => this.ConnectedAccountId != null;

        /// <summary>
        /// Gets and sets the property PublishableKey. 
        /// <para>
        /// The Stripe publishable key. Present only if you provided one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string PublishableKey { get; set; }

        /// <summary>
        /// Checks to see if the PublishableKey property is set.
        /// </summary>
        internal bool IsSetPublishableKey() => this.PublishableKey != null;

        /// <summary>
        /// Gets and sets the property RestrictedKeyArn. Secrets Manager ARN of the restricted
        /// key. Always present: a MANUAL provider either points at the merchant's own secret
        /// (EXTERNAL) or at the service-linked secret AgentCore wrote (MANAGED).
        /// </summary>
        [AWSProperty(Required = true)]
        public Secret RestrictedKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the RestrictedKeyArn property is set.
        /// </summary>
        internal bool IsSetRestrictedKeyArn() => this.RestrictedKeyArn != null;

        /// <summary>
        /// Gets and sets the property RestrictedKeyJsonKey. 
        /// <para>
        /// The key in the secret's JSON value that holds the restricted key. Present only when
        /// the secret stores the restricted key under a named key.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string RestrictedKeyJsonKey { get; set; }

        /// <summary>
        /// Checks to see if the RestrictedKeyJsonKey property is set.
        /// </summary>
        internal bool IsSetRestrictedKeyJsonKey() => this.RestrictedKeyJsonKey != null;

        /// <summary>
        /// Gets and sets the property RestrictedKeySource. 
        /// <para>
        /// Where the restricted key is stored.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MANAGED</c> - AgentCore stores the restricted key.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXTERNAL</c> - The restricted key is in your own Amazon Web Services Secrets Manager
        /// secret.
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
