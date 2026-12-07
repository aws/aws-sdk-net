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
    /// The identity federation setting for a namespace, which controls how a TIP for IAM
    /// federated user's login is handled, and whether it is inherited from the account.
    /// </summary>
    public partial class IdentityFederationSetting
    {
        /// <summary>
        /// Gets and sets the property Inherited. 
        /// <para>
        /// Whether the identity federation mode is inherited from the account. If <c>false</c>,
        /// the account-level mode is overridden for this namespace.
        /// </para>
        /// </summary>
        public bool? Inherited { get; set; }

        /// <summary>
        /// Checks to see if the Inherited property is set.
        /// </summary>
        internal bool IsSetInherited() => this.Inherited.HasValue;

        /// <summary>
        /// Gets and sets the property Mode. 
        /// <para>
        /// The identity federation mode for the namespace, which determines how a TIP for IAM
        /// federated user's login is handled.
        /// </para>
        ///  
        /// <para>
        /// Valid values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DEFAULT</c> – Preserves existing IAM role-based access and records the IAM federated
        /// user's subject in <a href="https://docs.aws.amazon.com/redshift/latest/dg/r_STL_CONNECTION_LOG.html">STL_CONNECTION_LOG</a>.
        /// If the IAM role has no database user, the federated user logs in as the database user
        /// with the same name, which is created if it doesn't exist. The login fails if that
        /// database user exists but is not enabled for federation. Does not associate IdP groups
        /// with database roles.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FEDERATED</c> – Logs the IAM federated user in as the database user with the same
        /// name, or creates that user if none exists. Does not associate IdP groups with database
        /// roles.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FEDERATED_WITH_GROUPS</c> – Everything in <c>FEDERATED</c>. In addition, associates
        /// each IdP group with the existing database role with the same name. Associates a group
        /// with a system-defined role only if the system roles federation setting allows it.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public IdentityFederationMode Mode { get; set; }

        /// <summary>
        /// Checks to see if the Mode property is set.
        /// </summary>
        internal bool IsSetMode() => this.Mode != null;
    }
}
