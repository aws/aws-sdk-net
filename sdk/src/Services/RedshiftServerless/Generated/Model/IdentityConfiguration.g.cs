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

namespace Amazon.RedshiftServerless.Model
{
    /// <summary>
    /// The identity configuration of a namespace.
    /// </summary>
    public partial class IdentityConfiguration
    {
        /// <summary>
        /// Gets and sets the property IdentityFederation. 
        /// <para>
        /// The identity federation setting for the namespace, which controls how a TIP for IAM
        /// federated user's login is handled.
        /// </para>
        /// </summary>
        public IdentityFederationSetting IdentityFederation { get; set; }

        /// <summary>
        /// Checks to see if the IdentityFederation property is set.
        /// </summary>
        internal bool IsSetIdentityFederation() => this.IdentityFederation != null;

        /// <summary>
        /// Gets and sets the property SystemRolesFederation. 
        /// <para>
        /// The system roles federation setting for the namespace, which controls the Amazon Redshift
        /// system-defined roles that an identity provider (IdP) group can grant.
        /// </para>
        /// </summary>
        public SystemRolesFederationSetting SystemRolesFederation { get; set; }

        /// <summary>
        /// Checks to see if the SystemRolesFederation property is set.
        /// </summary>
        internal bool IsSetSystemRolesFederation() => this.SystemRolesFederation != null;
    }
}
