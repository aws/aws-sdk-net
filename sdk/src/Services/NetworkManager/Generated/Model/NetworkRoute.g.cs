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
    /// Describes a network route.
    /// </summary>
    public partial class NetworkRoute
    {
        /// <summary>
        /// Gets and sets the property DestinationCidrBlock. 
        /// <para>
        /// A unique identifier for the route, such as a CIDR block.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string DestinationCidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the DestinationCidrBlock property is set.
        /// </summary>
        internal bool IsSetDestinationCidrBlock() => this.DestinationCidrBlock != null;

        /// <summary>
        /// Gets and sets the property Destinations. 
        /// <para>
        /// The destinations.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<NetworkRouteDestination> Destinations { get; set; } = AWSConfigs.InitializeCollections ? new List<NetworkRouteDestination>() : null;

        /// <summary>
        /// Checks to see if the Destinations property is set.
        /// </summary>
        internal bool IsSetDestinations() => this.Destinations != null && (this.Destinations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DryRunChangeState. 
        /// <para>
        /// How the route changes when the policy version is applied, compared to the current
        /// routes of the core network. Only <c>ListCoreNetworkDryRunRoutes</c> returns this value.
        /// </para>
        ///  
        /// <para>
        /// Possible values:
        /// </para>
        ///  
        /// <para>
        ///  <c>ADDED</c> - The policy version adds the route.
        /// </para>
        ///  
        /// <para>
        ///  <c>REMOVED</c> - The policy version removes the route.
        /// </para>
        ///  
        /// <para>
        ///  <c>UPDATED</c> - The policy version changes the route.
        /// </para>
        ///  
        /// <para>
        ///  <c>NO_CHANGES</c> - The policy version doesn't change the route.
        /// </para>
        /// </summary>
        public DryRunChangeState DryRunChangeState { get; set; }

        /// <summary>
        /// Checks to see if the DryRunChangeState property is set.
        /// </summary>
        internal bool IsSetDryRunChangeState() => this.DryRunChangeState != null;

        /// <summary>
        /// Gets and sets the property IsOverlappingRoute. 
        /// <para>
        /// Indicates whether the route overlaps with another route, so that the route used to
        /// forward traffic can't be determined. Only <c>ListCoreNetworkDryRunRoutes</c> returns
        /// this value.
        /// </para>
        /// </summary>
        public bool? IsOverlappingRoute { get; set; }

        /// <summary>
        /// Checks to see if the IsOverlappingRoute property is set.
        /// </summary>
        internal bool IsSetIsOverlappingRoute() => this.IsOverlappingRoute.HasValue;

        /// <summary>
        /// Gets and sets the property PrefixListId. 
        /// <para>
        /// The ID of the prefix list.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string PrefixListId { get; set; }

        /// <summary>
        /// Checks to see if the PrefixListId property is set.
        /// </summary>
        internal bool IsSetPrefixListId() => this.PrefixListId != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The route state. The possible values are <c>ACTIVE</c>, <c>BLACKHOLE</c>, and <c>PENDING_DEPLOYMENT</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>PENDING_DEPLOYMENT</c> - The route might not be installed, because routing policies
        /// or service insertion act on an overlapping CIDR block. The route is resolved only
        /// after the policy version is deployed. Only <c>ListCoreNetworkDryRunRoutes</c> returns
        /// this value.
        /// </para>
        /// </summary>
        public RouteState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The route type. The possible values are <c>PROPAGATED</c>, <c>STATIC</c>, and <c>SYSTEM</c>.
        /// A <c>SYSTEM</c> route is installed by the core network for the NAT CIDR block of an
        /// attachment's NAT rule.
        /// </para>
        /// </summary>
        public RouteType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
