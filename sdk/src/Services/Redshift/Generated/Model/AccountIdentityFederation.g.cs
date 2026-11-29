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

namespace Amazon.Redshift.Model
{
    /// <summary>
    /// The account-level identity federation setting for Amazon Redshift in the current Amazon
    /// Web Services Region, which controls how a TIP for IAM federated user's login is handled.
    /// This is the default for provisioned clusters and Redshift Serverless namespaces in
    /// the Region that don't override it.
    /// </summary>
    public partial class AccountIdentityFederation
    {
        /// <summary>
        /// Gets and sets the property Mode. 
        /// <para>
        /// The identity federation mode for the account, which determines how a TIP for IAM federated
        /// user's login is handled. This is the default mode for provisioned clusters and Redshift
        /// Serverless namespaces in the Region that don't override it.
        /// </para>
        ///  
        /// <para>
        /// Default: <c>DEFAULT</c> 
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
        [AWSProperty(Required = true)]
        public IdentityFederationValue Mode { get; set; }

        /// <summary>
        /// Checks to see if the Mode property is set.
        /// </summary>
        internal bool IsSetMode() => this.Mode != null;
    }
}
