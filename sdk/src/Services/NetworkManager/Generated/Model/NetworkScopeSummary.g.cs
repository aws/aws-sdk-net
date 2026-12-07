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
    /// Describes a network scope returned by <c>ListNetworkScopes</c>.
    /// </summary>
    public partial class NetworkScopeSummary
    {
        /// <summary>
        /// Gets and sets the property AccessMode. 
        /// <para>
        /// How the network scope admits principals. Each principal must be the ID of an AWS account
        /// that has the AWS Network Manager service-linked role. With <c>ACCOUNTS</c>, the account
        /// can be any AWS account. With <c>ORGANIZATIONS</c>, the account that owns the network
        /// scope must be the management account or a delegated administrator for AWS Network
        /// Manager in its organization, and each principal must be an active member account of
        /// that organization. A delegated administrator can't add the management account. You
        /// choose the access mode when you create the network scope, and you can't change it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkScopeAccessMode AccessMode { get; set; }

        /// <summary>
        /// Checks to see if the AccessMode property is set.
        /// </summary>
        internal bool IsSetAccessMode() => this.AccessMode != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time that the network scope was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the network scope.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NetworkScopeArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the network scope.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 500)]
        public string NetworkScopeArn { get; set; }

        /// <summary>
        /// Checks to see if the NetworkScopeArn property is set.
        /// </summary>
        internal bool IsSetNetworkScopeArn() => this.NetworkScopeArn != null;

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
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the network scope. To see the Regions of the network scope, call <c>GetNetworkScope</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkScopeState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property StateReason. 
        /// <para>
        /// The reason for the current state of the network scope, if a reason applies.
        /// </para>
        /// </summary>
        public NetworkScopeStateReason StateReason { get; set; }

        /// <summary>
        /// Checks to see if the StateReason property is set.
        /// </summary>
        internal bool IsSetStateReason() => this.StateReason != null;
    }
}
