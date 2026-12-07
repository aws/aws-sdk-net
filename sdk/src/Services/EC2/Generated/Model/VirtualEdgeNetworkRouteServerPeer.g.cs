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
    /// Describes a virtual edge network route server peer. Routes that your instances advertise
    /// over its BGP sessions are added to the routing information base (RIB) of the associated
    /// gateway route table.
    /// </summary>
    public partial class VirtualEdgeNetworkRouteServerPeer
    {
        /// <summary>
        /// Gets and sets the property AmazonSideAsn. 
        /// <para>
        /// The autonomous system number (ASN) for the Amazon side of the BGP session.
        /// </para>
        /// </summary>
        public long? AmazonSideAsn { get; set; }

        /// <summary>
        /// Checks to see if the AmazonSideAsn property is set.
        /// </summary>
        internal bool IsSetAmazonSideAsn() => this.AmazonSideAsn.HasValue;

        /// <summary>
        /// Gets and sets the property AvailabilityZone. 
        /// <para>
        /// The Availability Zone of the route server peer.
        /// </para>
        /// </summary>
        public string AvailabilityZone { get; set; }

        /// <summary>
        /// Checks to see if the AvailabilityZone property is set.
        /// </summary>
        internal bool IsSetAvailabilityZone() => this.AvailabilityZone != null;

        /// <summary>
        /// Gets and sets the property AvailabilityZoneId. 
        /// <para>
        /// The ID of the Availability Zone of the route server peer.
        /// </para>
        /// </summary>
        public string AvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the AvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetAvailabilityZoneId() => this.AvailabilityZoneId != null;

        /// <summary>
        /// Gets and sets the property BgpOptions. 
        /// <para>
        /// The BGP options for the route server peer.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkRouteServerPeerBgpOptions BgpOptions { get; set; }

        /// <summary>
        /// Checks to see if the BgpOptions property is set.
        /// </summary>
        internal bool IsSetBgpOptions() => this.BgpOptions != null;

        /// <summary>
        /// Gets and sets the property Ipv4PeerAddressRange. 
        /// <para>
        /// The IPv4 CIDR block of the instance IP addresses that are authorized to establish
        /// BGP sessions with the route server endpoint.
        /// </para>
        /// </summary>
        public string Ipv4PeerAddressRange { get; set; }

        /// <summary>
        /// Checks to see if the Ipv4PeerAddressRange property is set.
        /// </summary>
        internal bool IsSetIpv4PeerAddressRange() => this.Ipv4PeerAddressRange != null;

        /// <summary>
        /// Gets and sets the property Ipv6PeerAddressRange. 
        /// <para>
        /// The IPv6 CIDR block of the instance IP addresses that are authorized to establish
        /// BGP sessions with the route server endpoint.
        /// </para>
        /// </summary>
        public string Ipv6PeerAddressRange { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6PeerAddressRange property is set.
        /// </summary>
        internal bool IsSetIpv6PeerAddressRange() => this.Ipv6PeerAddressRange != null;

        /// <summary>
        /// Gets and sets the property OwnerId. 
        /// <para>
        /// The ID of the Amazon Web Services account that owns the route server peer.
        /// </para>
        /// </summary>
        public string OwnerId { get; set; }

        /// <summary>
        /// Checks to see if the OwnerId property is set.
        /// </summary>
        internal bool IsSetOwnerId() => this.OwnerId != null;

        /// <summary>
        /// Gets and sets the property RouteServerEndpoint. 
        /// <para>
        /// The route server endpoint that the route server peer connects to.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkRouteServerPeerEndpoint RouteServerEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the RouteServerEndpoint property is set.
        /// </summary>
        internal bool IsSetRouteServerEndpoint() => this.RouteServerEndpoint != null;

        /// <summary>
        /// Gets and sets the property SecondarySubnetId. 
        /// <para>
        /// The ID of the secondary subnet.
        /// </para>
        /// </summary>
        public string SecondarySubnetId { get; set; }

        /// <summary>
        /// Checks to see if the SecondarySubnetId property is set.
        /// </summary>
        internal bool IsSetSecondarySubnetId() => this.SecondarySubnetId != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the route server peer.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkRouteServerPeerState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property StateReason. 
        /// <para>
        /// The reason for the current state of the route server peer.
        /// </para>
        /// </summary>
        public string StateReason { get; set; }

        /// <summary>
        /// Checks to see if the StateReason property is set.
        /// </summary>
        internal bool IsSetStateReason() => this.StateReason != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags assigned to the route server peer.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property VirtualEdgeNetworkRouteServerPeerArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the route server peer.
        /// </para>
        /// </summary>
        public string VirtualEdgeNetworkRouteServerPeerArn { get; set; }

        /// <summary>
        /// Checks to see if the VirtualEdgeNetworkRouteServerPeerArn property is set.
        /// </summary>
        internal bool IsSetVirtualEdgeNetworkRouteServerPeerArn() => this.VirtualEdgeNetworkRouteServerPeerArn != null;

        /// <summary>
        /// Gets and sets the property VirtualEdgeNetworkRouteServerPeerId. 
        /// <para>
        /// The ID of the route server peer.
        /// </para>
        /// </summary>
        public string VirtualEdgeNetworkRouteServerPeerId { get; set; }

        /// <summary>
        /// Checks to see if the VirtualEdgeNetworkRouteServerPeerId property is set.
        /// </summary>
        internal bool IsSetVirtualEdgeNetworkRouteServerPeerId() => this.VirtualEdgeNetworkRouteServerPeerId != null;
    }
}
