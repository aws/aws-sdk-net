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

namespace Amazon.Budgets.Model
{
    /// <summary>
    /// A principal whose spend you want to query.
    /// </summary>
    public partial class SpendPrincipal
    {
        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the principal. The value depends on the principal type:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For an Identity Center user, specify the user ID.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For an IAM principal, specify the ARN of the IAM root user, IAM user or role, or the
        /// STS assumed-role or federated-user ARN.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 2048)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The kind of principal. Valid values are <c>IDENTITY_CENTER_USER</c> and <c>IAM_PRINCIPAL</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SpendPrincipalType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
