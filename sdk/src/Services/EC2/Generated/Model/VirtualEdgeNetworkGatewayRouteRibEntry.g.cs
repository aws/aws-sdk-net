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
    /// Describes a route in the routing information base (RIB) of a virtual edge network
    /// gateway route table.
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRouteRibEntry
    {
        /// <summary>
        /// Gets and sets the property AnnouncementTarget. 
        /// <para>
        /// The highest target to which the route is announced. <c>local</c> announces the route
        /// within the virtual edge network only. <c>aws-global-network</c> also announces it
        /// to the Amazon Web Services global network. <c>internet</c> also announces it to the
        /// internet.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteAnnouncementTarget AnnouncementTarget { get; set; }

        /// <summary>
        /// Checks to see if the AnnouncementTarget property is set.
        /// </summary>
        internal bool IsSetAnnouncementTarget() => this.AnnouncementTarget != null;

        /// <summary>
        /// Gets and sets the property AsPathLength. 
        /// <para>
        /// The length of the BGP AS path of the route.
        /// </para>
        /// </summary>
        public int? AsPathLength { get; set; }

        /// <summary>
        /// Checks to see if the AsPathLength property is set.
        /// </summary>
        internal bool IsSetAsPathLength() => this.AsPathLength.HasValue;

        /// <summary>
        /// Gets and sets the property BorderScope. 
        /// <para>
        /// The scope of the route announcement on the Amazon Web Services network. <c>region</c>
        /// announces it within the edge location's Amazon Web Services Region. <c>continental</c>
        /// announces it within the edge location's continent. <c>global</c> announces it worldwide.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteBorderScope BorderScope { get; set; }

        /// <summary>
        /// Checks to see if the BorderScope property is set.
        /// </summary>
        internal bool IsSetBorderScope() => this.BorderScope != null;

        /// <summary>
        /// Gets and sets the property Filtered. 
        /// <para>
        /// Indicates whether the route is filtered out of the forwarding information base (FIB).
        /// </para>
        /// </summary>
        public bool? Filtered { get; set; }

        /// <summary>
        /// Checks to see if the Filtered property is set.
        /// </summary>
        internal bool IsSetFiltered() => this.Filtered.HasValue;

        /// <summary>
        /// Gets and sets the property FilteredReason. 
        /// <para>
        /// The reason that the route is filtered out of the FIB.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>another-route-preferred</c> – BGP best-path selection prefers another route for
        /// the same prefix (higher local preference, shorter AS path, or lower MED).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>bogon-or-martian</c> – The route is for a bogon or martian prefix (an address
        /// range that shouldn't appear on the public internet) and is announced beyond the virtual
        /// edge network. Bogon prefixes include 0.0.0.0/0, 10.0.0.0/8, 100.64.0.0/10, 127.0.0.0/8,
        /// 169.254.0.0/16, 172.16.0.0/12, 192.0.2.0/24, 192.168.0.0/16, 198.51.100.0/24, 203.0.113.0/24,
        /// 240.0.0.0/4, ::/0, 2001:db8::/32, and fc00::/7.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>dampened</c> – The route is suppressed because it was repeatedly announced and
        /// withdrawn.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>internal-error</c> – The route is filtered because of an internal error.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>invalid-prepend-value</c> – The AS path prepend value is invalid. The prepend
        /// value must be between 1 and 3.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>invalid-scope-community-value</c> – The route carries a community with ASN 16509
        /// and an unsupported function or value, or a public prefix doesn't carry an announcement
        /// community. The supported announcement communities are <c>16509:1:1000000</c>, <c>16509:1:2100000</c>,
        /// <c>16509:1:2200000</c>, <c>16509:1:2300000</c>, <c>16509:1:3110000</c>, <c>16509:1:3210000</c>,
        /// and <c>16509:1:3310000</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>prefix-length-exceeded</c> – The route is more specific than the maximum prefix
        /// length of the route filter or the maximum prefix length for its announcement target.
        /// The maximum prefix length for IPv4 is /32 for <c>local</c>, /28 for <c>aws-global-network</c>,
        /// and /24 for <c>internet</c>. For IPv6, the maximum prefix length is /128 for <c>local</c>,
        /// /64 for <c>aws-global-network</c>, and /48 for <c>internet</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>prefix-limit-exceeded</c> – The secondary network has reached the maximum number
        /// of routes learned from route server peers for the announcement target.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>prefix-not-allowed</c> – The route is for a public prefix that isn't covered by
        /// an allowed advertisement of the virtual edge network gateway.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>private-prefix-requires-community</c> – The route is for a private prefix and
        /// isn't limited to the virtual edge network. Private prefixes are 10.0.0.0/8, 172.16.0.0/12,
        /// 192.168.0.0/16, and 100.64.0.0/10 for IPv4, and unique local address prefixes in fd00::/8
        /// outside fd00::/16 for IPv6. A private prefix must carry the <c>NO_EXPORT</c> community,
        /// the blackhole community <c>65535:666</c>, or the community <c>16509:1:1000000</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>route-propagation-disabled</c> – Route propagation is disabled for the route table
        /// association.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>transit-violation</c> – A prefix learned from Direct Connect is re-advertised
        /// beyond the virtual edge network.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteFilteredReason FilteredReason { get; set; }

        /// <summary>
        /// Checks to see if the FilteredReason property is set.
        /// </summary>
        internal bool IsSetFilteredReason() => this.FilteredReason != null;

        /// <summary>
        /// Gets and sets the property InternetScope. 
        /// <para>
        /// The scope of the route announcement on the internet. <c>city</c> announces it to the
        /// internet from the edge location's metro only.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteInternetScope InternetScope { get; set; }

        /// <summary>
        /// Checks to see if the InternetScope property is set.
        /// </summary>
        internal bool IsSetInternetScope() => this.InternetScope != null;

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
        /// Gets and sets the property LocalPref. 
        /// <para>
        /// The BGP local preference of the route.
        /// </para>
        /// </summary>
        public int? LocalPref { get; set; }

        /// <summary>
        /// Checks to see if the LocalPref property is set.
        /// </summary>
        internal bool IsSetLocalPref() => this.LocalPref.HasValue;

        /// <summary>
        /// Gets and sets the property Med. 
        /// <para>
        /// The BGP multi-exit discriminator (MED) of the route.
        /// </para>
        /// </summary>
        public int? Med { get; set; }

        /// <summary>
        /// Checks to see if the Med property is set.
        /// </summary>
        internal bool IsSetMed() => this.Med.HasValue;

        /// <summary>
        /// Gets and sets the property Mtu. 
        /// <para>
        /// The maximum transmission unit (MTU), in bytes, for the route.
        /// </para>
        /// </summary>
        public int? Mtu { get; set; }

        /// <summary>
        /// Checks to see if the Mtu property is set.
        /// </summary>
        internal bool IsSetMtu() => this.Mtu.HasValue;

        /// <summary>
        /// Gets and sets the property Origin. 
        /// <para>
        /// The origin of the route. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>create-virtual-edge-network-gateway-route</c> – A static route.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>route-server-peer-endpoint-1</c> – A route learned from a route server peer on
        /// route server endpoint 1.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>route-server-peer-endpoint-2</c> – A route learned from a route server peer on
        /// route server endpoint 2.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteOrigin Origin { get; set; }

        /// <summary>
        /// Checks to see if the Origin property is set.
        /// </summary>
        internal bool IsSetOrigin() => this.Origin != null;

        /// <summary>
        /// Gets and sets the property PrependCount. 
        /// <para>
        /// The number of times the AS path is prepended for the route, from 1 to 3. The value
        /// is 0 for blackhole routes.
        /// </para>
        /// </summary>
        public int? PrependCount { get; set; }

        /// <summary>
        /// Checks to see if the PrependCount property is set.
        /// </summary>
        internal bool IsSetPrependCount() => this.PrependCount.HasValue;

        /// <summary>
        /// Gets and sets the property RoutePreference. 
        /// <para>
        /// The route preference of the route.
        /// </para>
        /// </summary>
        public int? RoutePreference { get; set; }

        /// <summary>
        /// Checks to see if the RoutePreference property is set.
        /// </summary>
        internal bool IsSetRoutePreference() => this.RoutePreference.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of a route learned from a route server peer. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>active</c> – Both route server endpoints report the same route.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>mismatch</c> – Only one route server endpoint reports the route, or the endpoints
        /// report different versions of it.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Static routes don't have a status.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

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
    }
}
