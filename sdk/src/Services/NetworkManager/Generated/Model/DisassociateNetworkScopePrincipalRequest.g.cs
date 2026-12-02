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

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Container for the parameters to the DisassociateNetworkScopePrincipal operation. Disassociates
    /// a principal from a network scope. The network scope must be in the <c>AVAILABLE</c>
    /// state. This operation is idempotent: if the principal is already <c>DISASSOCIATING</c>,
    /// the operation returns it unchanged. When the removal is complete, the principal is
    /// deleted, and later requests return <c>ResourceNotFoundException</c>. The principal
    /// is returned in a transitional state. To track it, call <c>ListNetworkScopePrincipals</c>.
    /// An association becomes <c>ASSOCIATED</c> or <c>FAILED</c>. A disassociated principal
    /// is removed and is no longer returned.
    /// </summary>
    public partial class DisassociateNetworkScopePrincipalRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property NetworkScopeId. 
        /// <para>
        /// The ID of the network scope to disassociate the principal from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public string NetworkScopeId { get; set; }

        /// <summary>
        /// Checks to see if the NetworkScopeId property is set.
        /// </summary>
        internal bool IsSetNetworkScopeId() => this.NetworkScopeId != null;

        /// <summary>
        /// Gets and sets the property Principal. 
        /// <para>
        /// The principal to disassociate.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 68)]
        public string Principal { get; set; }

        /// <summary>
        /// Checks to see if the Principal property is set.
        /// </summary>
        internal bool IsSetPrincipal() => this.Principal != null;
    }
}
