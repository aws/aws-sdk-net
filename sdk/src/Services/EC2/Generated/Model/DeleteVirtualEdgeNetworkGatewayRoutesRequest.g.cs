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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteVirtualEdgeNetworkGatewayRoutes operation.
    /// Deletes one or more static routes from a virtual edge network gateway route table.
    /// <para> You identify each route by its destination CIDR block. Route deletions are
    /// atomic: either all of the specified routes are deleted or none of them are. </para>
    /// </summary>
    public partial class DeleteVirtualEdgeNetworkGatewayRoutesRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Checks whether you have the required permissions for the action, without actually
        /// making the request, and provides an error response. If you have the required permissions,
        /// the error response is <c>DryRunOperation</c>. Otherwise, it is <c>UnauthorizedOperation</c>.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property Ipv4DestinationCidrBlocks. 
        /// <para>
        /// The IPv4 destination CIDR blocks of the routes to delete. You must specify either
        /// <c>Ipv4DestinationCidrBlocks</c> or <c>Ipv6DestinationCidrBlocks</c>, but not both.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> Ipv4DestinationCidrBlocks { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Ipv4DestinationCidrBlocks property is set.
        /// </summary>
        internal bool IsSetIpv4DestinationCidrBlocks() => this.Ipv4DestinationCidrBlocks != null && (this.Ipv4DestinationCidrBlocks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Ipv6DestinationCidrBlocks. 
        /// <para>
        /// The IPv6 destination CIDR blocks of the routes to delete. You must specify either
        /// <c>Ipv4DestinationCidrBlocks</c> or <c>Ipv6DestinationCidrBlocks</c>, but not both.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> Ipv6DestinationCidrBlocks { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Ipv6DestinationCidrBlocks property is set.
        /// </summary>
        internal bool IsSetIpv6DestinationCidrBlocks() => this.Ipv6DestinationCidrBlocks != null && (this.Ipv6DestinationCidrBlocks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property VirtualEdgeNetworkGatewayRouteTableId. 
        /// <para>
        /// The ID of the virtual edge network gateway route table.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string VirtualEdgeNetworkGatewayRouteTableId { get; set; }

        /// <summary>
        /// Checks to see if the VirtualEdgeNetworkGatewayRouteTableId property is set.
        /// </summary>
        internal bool IsSetVirtualEdgeNetworkGatewayRouteTableId() => this.VirtualEdgeNetworkGatewayRouteTableId != null;
    }
}
