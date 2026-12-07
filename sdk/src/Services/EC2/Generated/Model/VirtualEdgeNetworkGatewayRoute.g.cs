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
    /// Describes a static route in a virtual edge network gateway route table.
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRoute
    {
        /// <summary>
        /// Gets and sets the property Ipv4DestinationCidrBlock. 
        /// <para>
        /// The IPv4 CIDR block used for the destination match.
        /// </para>
        /// </summary>
        public string Ipv4DestinationCidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv4DestinationCidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv4DestinationCidrBlock() => this.Ipv4DestinationCidrBlock != null;

        /// <summary>
        /// Gets and sets the property Ipv6DestinationCidrBlock. 
        /// <para>
        /// The IPv6 CIDR block used for the destination match.
        /// </para>
        /// </summary>
        public string Ipv6DestinationCidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6DestinationCidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv6DestinationCidrBlock() => this.Ipv6DestinationCidrBlock != null;

        /// <summary>
        /// Gets and sets the property Mtu. 
        /// <para>
        /// The maximum transmission unit (MTU), in bytes, for the route. The MTU is 1500 for
        /// routes with the target type <c>internet</c>, and 8500 for other routes.
        /// </para>
        /// </summary>
        public int? Mtu { get; set; }

        /// <summary>
        /// Checks to see if the Mtu property is set.
        /// </summary>
        internal bool IsSetMtu() => this.Mtu.HasValue;

        /// <summary>
        /// Gets and sets the property OwnerId. 
        /// <para>
        /// The ID of the Amazon Web Services account that owns the route.
        /// </para>
        /// </summary>
        public string OwnerId { get; set; }

        /// <summary>
        /// Checks to see if the OwnerId property is set.
        /// </summary>
        internal bool IsSetOwnerId() => this.OwnerId != null;

        /// <summary>
        /// Gets and sets the property ReachabilityScopes. 
        /// <para>
        /// The reachability scopes of the route, which determine where the route is advertised.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> ReachabilityScopes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ReachabilityScopes property is set.
        /// </summary>
        internal bool IsSetReachabilityScopes() => this.ReachabilityScopes != null && (this.ReachabilityScopes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RoutePreference. 
        /// <para>
        /// The route preference. The gateway uses the most specific route that matches a destination.
        /// When routes for the same destination conflict, the route with the lowest route preference
        /// takes precedence. The default is 1 for static routes and 100 for routes learned from
        /// route server peers.
        /// </para>
        /// </summary>
        public int? RoutePreference { get; set; }

        /// <summary>
        /// Checks to see if the RoutePreference property is set.
        /// </summary>
        internal bool IsSetRoutePreference() => this.RoutePreference.HasValue;

        /// <summary>
        /// Gets and sets the property TargetType. 
        /// <para>
        /// The type of target for the route, which determines where the gateway forwards matching
        /// traffic. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>blackhole</c> – Drops matching traffic.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>internet</c> – Forwards matching traffic to the internet.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>subnet</c> – Forwards matching traffic to a secondary subnet.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteTargetType TargetType { get; set; }

        /// <summary>
        /// Checks to see if the TargetType property is set.
        /// </summary>
        internal bool IsSetTargetType() => this.TargetType != null;

        /// <summary>
        /// Gets and sets the property Targets. 
        /// <para>
        /// The targets that the route forwards traffic to. A target is one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A blackhole, which drops the traffic.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An IP address.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A secondary subnet.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The internet.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<VirtualEdgeNetworkGatewayRouteTarget> Targets { get; set; } = AWSConfigs.InitializeCollections ? new List<VirtualEdgeNetworkGatewayRouteTarget>() : null;

        /// <summary>
        /// Checks to see if the Targets property is set.
        /// </summary>
        internal bool IsSetTargets() => this.Targets != null && (this.Targets.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property VirtualEdgeNetworkGatewayRouteTableId. 
        /// <para>
        /// The ID of the virtual edge network gateway route table.
        /// </para>
        /// </summary>
        public string VirtualEdgeNetworkGatewayRouteTableId { get; set; }

        /// <summary>
        /// Checks to see if the VirtualEdgeNetworkGatewayRouteTableId property is set.
        /// </summary>
        internal bool IsSetVirtualEdgeNetworkGatewayRouteTableId() => this.VirtualEdgeNetworkGatewayRouteTableId != null;
    }
}
