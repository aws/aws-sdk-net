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
    /// Container for the parameters to the CreateVirtualEdgeNetworkRouteServerPeer operation.
    /// Creates a virtual edge network route server peer in a secondary subnet. <para> A route
    /// server peer authorizes Border Gateway Protocol (BGP) sessions between a route server
    /// endpoint and your instances that run a BGP daemon in the secondary subnet. </para>
    /// <para> Each secondary subnet has two route server endpoints, <c>endpoint-1</c> and
    /// <c>endpoint-2</c>. Each route server peer connects to one endpoint, so for redundancy,
    /// create a route server peer for each endpoint with the same settings. </para>
    /// </summary>
    public partial class CreateVirtualEdgeNetworkRouteServerPeerRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property AmazonSideAsn. 
        /// <para>
        /// The autonomous system number (ASN) for the Amazon side of the BGP session. The ASN
        /// must be a private ASN in the range 64512-65534 or 4200000000-4294967294.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? AmazonSideAsn { get; set; }

        /// <summary>
        /// Checks to see if the AmazonSideAsn property is set.
        /// </summary>
        internal bool IsSetAmazonSideAsn() => this.AmazonSideAsn.HasValue;

        /// <summary>
        /// Gets and sets the property BgpOptions. 
        /// <para>
        /// The BGP options for the route server peer.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public VirtualEdgeNetworkRouteServerPeerBgpOptionsRequest BgpOptions { get; set; }

        /// <summary>
        /// Checks to see if the BgpOptions property is set.
        /// </summary>
        internal bool IsSetBgpOptions() => this.BgpOptions != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the
        /// request. For more information, see <a href="https://docs.aws.amazon.com/ec2/latest/devguide/ec2-api-idempotency.html">Ensure
        /// Idempotency</a>.
        /// </para>
        /// </summary>
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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
        /// Gets and sets the property Ipv4PeerAddressRange. 
        /// <para>
        /// The IPv4 CIDR block of the instance IP addresses that are authorized to establish
        /// BGP sessions with the route server endpoint. Specify <c>Ipv4PeerAddressRange</c> for
        /// an IPv4 secondary subnet or <c>Ipv6PeerAddressRange</c> for an IPv6 secondary subnet,
        /// but not both. The range must be within the CIDR block of the secondary subnet and
        /// must not include the subnet's reserved IP addresses. It must not overlap the peer
        /// address range of another route server peer on the same route server endpoint. Route
        /// server peers on different endpoints can use the same range, which is the expected
        /// configuration for a redundant pair.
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
        /// BGP sessions with the route server endpoint. Specify <c>Ipv4PeerAddressRange</c> for
        /// an IPv4 secondary subnet or <c>Ipv6PeerAddressRange</c> for an IPv6 secondary subnet,
        /// but not both. The range must be within the CIDR block of the secondary subnet and
        /// must not include the subnet's reserved IP addresses. It must not overlap the peer
        /// address range of another route server peer on the same route server endpoint. Route
        /// server peers on different endpoints can use the same range, which is the expected
        /// configuration for a redundant pair.
        /// </para>
        /// </summary>
        public string Ipv6PeerAddressRange { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6PeerAddressRange property is set.
        /// </summary>
        internal bool IsSetIpv6PeerAddressRange() => this.Ipv6PeerAddressRange != null;

        /// <summary>
        /// Gets and sets the property RouteServerEndpoint. 
        /// <para>
        /// The route server endpoint in the secondary subnet to peer with. Each route server
        /// peer connects to one endpoint, and each endpoint is an independent BGP speaker.
        /// </para>
        ///  
        /// <para>
        /// For redundancy, create a route server peer for each endpoint, with the same peer address
        /// range, ASNs, and BGP options. If you create a peer for only one endpoint, BGP sessions
        /// to the other endpoint don't come up and you have no route server redundancy.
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
        /// The ID of the secondary subnet in which to create the route server peer.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string SecondarySubnetId { get; set; }

        /// <summary>
        /// Checks to see if the SecondarySubnetId property is set.
        /// </summary>
        internal bool IsSetSecondarySubnetId() => this.SecondarySubnetId != null;

        /// <summary>
        /// Gets and sets the property TagSpecifications. 
        /// <para>
        /// The tags to assign to the route server peer.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TagSpecification> TagSpecifications { get; set; } = AWSConfigs.InitializeCollections ? new List<TagSpecification>() : null;

        /// <summary>
        /// Checks to see if the TagSpecifications property is set.
        /// </summary>
        internal bool IsSetTagSpecifications() => this.TagSpecifications != null && (this.TagSpecifications.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
