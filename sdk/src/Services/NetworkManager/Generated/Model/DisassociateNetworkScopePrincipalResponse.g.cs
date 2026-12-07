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
    /// This is the response object from the DisassociateNetworkScopePrincipal operation.
    /// </summary>
    public partial class DisassociateNetworkScopePrincipalResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property NetworkScopeId. 
        /// <para>
        /// The ID of the network scope.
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
        /// The principal.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 68)]
        public string Principal { get; set; }

        /// <summary>
        /// Checks to see if the Principal property is set.
        /// </summary>
        internal bool IsSetPrincipal() => this.Principal != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the principal, which is <c>DISASSOCIATING</c> while the principal is
        /// being removed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkScopePrincipalState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property StateReason. 
        /// <para>
        /// The reason for the current state of the principal, if a reason applies. A reason is
        /// included only when the removal has already started and is blocked by a prerequisite
        /// that you must complete.
        /// </para>
        /// </summary>
        public NetworkScopePrincipalStateReason StateReason { get; set; }

        /// <summary>
        /// Checks to see if the StateReason property is set.
        /// </summary>
        internal bool IsSetStateReason() => this.StateReason != null;
    }
}
