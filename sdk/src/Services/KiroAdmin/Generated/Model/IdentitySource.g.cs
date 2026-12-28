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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// The identity source of a profile. Specify exactly one of the members.
    /// </summary>
    public partial class IdentitySource
    {
        /// <summary>
        /// Gets and sets the property ExternalIdentitySource. Use an external OpenID Connect
        /// (OIDC) identity provider.
        /// </summary>
        public ExternalIdentitySource ExternalIdentitySource { get; set; }

        /// <summary>
        /// Checks to see if the ExternalIdentitySource property is set.
        /// </summary>
        internal bool IsSetExternalIdentitySource() => this.ExternalIdentitySource != null;

        /// <summary>
        /// Gets and sets the property SsoIdentitySource. Use an IAM Identity Center instance.
        /// </summary>
        public SSOIdentitySource SsoIdentitySource { get; set; }

        /// <summary>
        /// Checks to see if the SsoIdentitySource property is set.
        /// </summary>
        internal bool IsSetSsoIdentitySource() => this.SsoIdentitySource != null;
    }
}
