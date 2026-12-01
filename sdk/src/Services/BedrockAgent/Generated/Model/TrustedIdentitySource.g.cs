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

namespace Amazon.BedrockAgent.Model
{
    /// <summary>
    /// An identity source that you want a knowledge base to trust for identity-enhanced sessions.
    /// Specify exactly one of <c>identityStoreArn</c> or <c>identityProviderArn</c>.
    /// </summary>
    public partial class TrustedIdentitySource
    {
        /// <summary>
        /// Gets and sets the property IdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of an AWS Identity and Access Management (IAM) Security
        /// Assertion Markup Language (SAML) or OpenID Connect (OIDC) identity provider. The knowledge
        /// base trusts sessions that are federated through this identity provider.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 512)]
        public string IdentityProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the IdentityProviderArn property is set.
        /// </summary>
        internal bool IsSetIdentityProviderArn() => this.IdentityProviderArn != null;

        /// <summary>
        /// Gets and sets the property IdentityStoreArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of an AWS IAM Identity Center identity store. The knowledge
        /// base trusts sessions whose user comes from this identity store.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 62, Max = 256)]
        public string IdentityStoreArn { get; set; }

        /// <summary>
        /// Checks to see if the IdentityStoreArn property is set.
        /// </summary>
        internal bool IsSetIdentityStoreArn() => this.IdentityStoreArn != null;
    }
}
