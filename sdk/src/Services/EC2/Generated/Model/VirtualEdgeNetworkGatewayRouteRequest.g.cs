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
    /// Describes a static route to create in a virtual edge network gateway route table.
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRouteRequest
    {
        /// <summary>
        /// Gets and sets the property Ipv4DestinationCidrBlock. 
        /// <para>
        /// The IPv4 CIDR block used for the destination match. You must specify either <c>Ipv4DestinationCidrBlock</c>
        /// or <c>Ipv6DestinationCidrBlock</c>, but not both, and it must match the address family
        /// of the route table.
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
        /// The IPv6 CIDR block used for the destination match. You must specify either <c>Ipv4DestinationCidrBlock</c>
        /// or <c>Ipv6DestinationCidrBlock</c>, but not both, and it must match the address family
        /// of the route table.
        /// </para>
        /// </summary>
        public string Ipv6DestinationCidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6DestinationCidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv6DestinationCidrBlock() => this.Ipv6DestinationCidrBlock != null;

        /// <summary>
        /// Gets and sets the property ReachabilityScopes. 
        /// <para>
        /// The reachability scopes of the route, which determine where the route is advertised.
        /// You can specify reachability scopes only for routes with the target type <c>subnet</c>.
        /// If you don't specify a reachability scope, the route isn't advertised.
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
        /// takes precedence. Valid values are from 0 to 255. The default is 1.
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
        /// The targets of the route. For the target type <c>subnet</c>, you must specify at least
        /// one target. For the target types <c>blackhole</c> and <c>internet</c>, you can't specify
        /// targets.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<VirtualEdgeNetworkGatewayRouteTargetRequest> Targets { get; set; } = AWSConfigs.InitializeCollections ? new List<VirtualEdgeNetworkGatewayRouteTargetRequest>() : null;

        /// <summary>
        /// Checks to see if the Targets property is set.
        /// </summary>
        internal bool IsSetTargets() => this.Targets != null && (this.Targets.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
