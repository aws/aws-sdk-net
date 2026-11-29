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
    /// Container for the parameters to the DescribeVirtualEdgeNetworkGatewayRouteTableRib
    /// operation. Describes the routing information base (RIB) of a virtual edge network
    /// gateway route table. <para> The RIB contains all candidate routes for the route table,
    /// including static routes and routes learned from route server peers. For each route,
    /// <c>filtered</c> indicates whether the route is filtered out of the forwarding information
    /// base (FIB), and <c>filteredReason</c> indicates why. To view only the routes that
    /// are applied to traffic, use <a>DescribeVirtualEdgeNetworkGatewayRouteTableFib</a>.
    /// </para>
    /// </summary>
    public partial class DescribeVirtualEdgeNetworkGatewayRouteTableRibRequest : AmazonEC2Request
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
        /// Gets and sets the property Filters. 
        /// <para>
        /// The filters. The following are the possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>announcement-target</c> – The highest target to which the route is announced (<c>local</c>
        /// | <c>aws-global-network</c> | <c>internet</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>border-scope</c> – The border scope of the route (<c>region</c> | <c>continental</c>
        /// | <c>global</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>filtered</c> – Indicates whether the route is filtered out of the FIB (<c>true</c>
        /// | <c>false</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>filtered-reason</c> – The reason that the route is filtered out of the FIB (<c>another-route-preferred</c>
        /// | <c>bogon-or-martian</c> | <c>dampened</c> | <c>internal-error</c> | <c>invalid-prepend-value</c>
        /// | <c>invalid-scope-community-value</c> | <c>prefix-length-exceeded</c> | <c>prefix-limit-exceeded</c>
        /// | <c>prefix-not-allowed</c> | <c>private-prefix-requires-community</c> | <c>route-propagation-disabled</c>
        /// | <c>transit-violation</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>internet-scope</c> – The internet scope of the route (<c>city</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ipv4-destination-cidr-block</c> – The IPv4 destination CIDR block of the route.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ipv6-destination-cidr-block</c> – The IPv6 destination CIDR block of the route.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>mtu</c> – The maximum transmission unit (MTU) of the route.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>origin</c> – The origin of the route (<c>create-virtual-edge-network-gateway-route</c>
        /// | <c>route-server-peer-endpoint-1</c> | <c>route-server-peer-endpoint-2</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>prepend-count</c> – The number of AS path prepends for the route.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>route-preference</c> – The preference used to choose between routes to the same
        /// destination, where a lower value wins.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>status</c> – The status of the route (<c>active</c> | <c>mismatch</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>target-type</c> – The target type of the route (<c>blackhole</c> | <c>internet</c>
        /// | <c>subnet</c>).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>target.ipv4-address</c> – The IPv4 address of a route target.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>target.ipv6-address</c> – The IPv6 address of a route target.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>target.secondary-interface-id</c> – The ID of the secondary interface of a route
        /// target.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>target.secondary-subnet-id</c> – The ID of the secondary subnet of a route target.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Filter> Filters { get; set; } = AWSConfigs.InitializeCollections ? new List<Filter>() : null;

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null && (this.Filters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results to return with a single call. To retrieve the remaining
        /// results, make another call with the returned <c>nextToken</c> value.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 5, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The token for the next page of results.
        /// </para>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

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
