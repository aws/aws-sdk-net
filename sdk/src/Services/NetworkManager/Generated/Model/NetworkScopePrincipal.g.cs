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
    /// Describes a principal associated with a network scope.
    /// </summary>
    public partial class NetworkScopePrincipal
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
        /// Gets and sets the property PrincipalRegions. 
        /// <para>
        /// The AWS Regions of the network scope. A principal always has all of the Regions of
        /// the network scope. If the account isn't covered in a Region for a reason that you
        /// must fix, <c>StateReason</c> says so.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<string> PrincipalRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the PrincipalRegions property is set.
        /// </summary>
        internal bool IsSetPrincipalRegions() => this.PrincipalRegions != null && (this.PrincipalRegions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the principal. The possible values are the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ASSOCIATING</c>: The principal is being associated with the network scope.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ASSOCIATED</c>: The principal is associated with the network scope.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c>: The principal isn't covered in any Region of the network scope. If
        /// you must fix the cause, <c>StateReason</c> describes it. The association is retried,
        /// and the principal becomes <c>ASSOCIATED</c> when it's covered in at least one Region.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISASSOCIATING</c>: The principal is being disassociated from the network scope.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISASSOCIATED</c>: The principal is disassociated from the network scope. The
        /// network scope then removes the principal, so <c>ListNetworkScopePrincipals</c> no
        /// longer returns it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INACTIVE</c>: The principal no longer qualifies for the network scope, because
        /// the account left the organization or the network scope's owner lost its standing in
        /// the organization. The network scope keeps the principal but doesn't cover it, and
        /// <c>StateReason</c> describes the cause. The principal returns to <c>ASSOCIATING</c>
        /// when the cause is resolved. This state applies only to network scopes with the <c>ORGANIZATIONS</c>
        /// access mode.
        /// </para>
        ///  </li> </ul>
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
        /// The reason for the current state of the principal. A reason is always returned for
        /// a principal in the <c>INACTIVE</c> state. For a principal in the <c>FAILED</c> state,
        /// or in the <c>ASSOCIATED</c> state when it covers only some of the Regions of the network
        /// scope, a reason is returned when the cause is one that you must fix. A reason is also
        /// returned for a principal in the <c>DISASSOCIATING</c> state when you must complete
        /// a prerequisite to finish removing it.
        /// </para>
        /// </summary>
        public NetworkScopePrincipalStateReason StateReason { get; set; }

        /// <summary>
        /// Checks to see if the StateReason property is set.
        /// </summary>
        internal bool IsSetStateReason() => this.StateReason != null;
    }
}
