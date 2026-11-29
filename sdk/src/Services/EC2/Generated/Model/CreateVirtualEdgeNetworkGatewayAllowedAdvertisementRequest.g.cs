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
    /// Container for the parameters to the CreateVirtualEdgeNetworkGatewayAllowedAdvertisement
    /// operation. Creates an allowed advertisement for a virtual edge network gateway. <para>
    /// An allowed advertisement specifies a CIDR block that the virtual edge network gateway
    /// is allowed to advertise, and where the CIDR block can be advertised. </para> <para>
    /// Specify one of the following combinations: </para> <ul> <li> <para> <c>IpamPoolId</c>
    /// and exactly one of <c>Ipv4CidrBlock</c> or <c>Ipv6CidrBlock</c>, to allow a CIDR block
    /// from an IPAM pool. </para> </li> <li> <para> Exactly one of <c>Ipv4NetmaskLength</c>
    /// or <c>Ipv6NetmaskLength</c>, without <c>IpamPoolId</c> or a CIDR block, to have Amazon
    /// allocate a CIDR block of that size for you. </para> </li> </ul>
    /// </summary>
    public partial class CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequest : AmazonEC2Request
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
        /// Gets and sets the property IpamPoolId. 
        /// <para>
        /// The ID of the IPAM pool that manages the CIDR block to advertise. If you specify <c>IpamPoolId</c>,
        /// you must also specify <c>Ipv4CidrBlock</c> or <c>Ipv6CidrBlock</c>.
        /// </para>
        /// </summary>
        public string IpamPoolId { get; set; }

        /// <summary>
        /// Checks to see if the IpamPoolId property is set.
        /// </summary>
        internal bool IsSetIpamPoolId() => this.IpamPoolId != null;

        /// <summary>
        /// Gets and sets the property Ipv4CidrBlock. 
        /// <para>
        /// The IPv4 CIDR block that the virtual edge network gateway is allowed to advertise.
        /// The CIDR block must be within a CIDR provisioned to the IPAM pool that you specify
        /// in <c>IpamPoolId</c>, and its prefix length must be /24 or shorter. The CIDR block
        /// must not overlap with an existing allowed advertisement from the same IPAM pool in
        /// the same Availability Zone.
        /// </para>
        /// </summary>
        public string Ipv4CidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv4CidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv4CidrBlock() => this.Ipv4CidrBlock != null;

        /// <summary>
        /// Gets and sets the property Ipv4NetmaskLength. 
        /// <para>
        /// The netmask length of the IPv4 CIDR block for Amazon to allocate. Valid values are
        /// from 28 to 30. You can't specify <c>Ipv4NetmaskLength</c> with <c>IpamPoolId</c> or
        /// a CIDR block. When you specify a netmask length, the only supported type is <c>internet</c>.
        /// </para>
        /// </summary>
        public int? Ipv4NetmaskLength { get; set; }

        /// <summary>
        /// Checks to see if the Ipv4NetmaskLength property is set.
        /// </summary>
        internal bool IsSetIpv4NetmaskLength() => this.Ipv4NetmaskLength.HasValue;

        /// <summary>
        /// Gets and sets the property Ipv6CidrBlock. 
        /// <para>
        /// The IPv6 CIDR block that the virtual edge network gateway is allowed to advertise.
        /// The CIDR block must be within a CIDR provisioned to the IPAM pool that you specify
        /// in <c>IpamPoolId</c>, and its prefix length must be /48 or shorter. The CIDR block
        /// must not overlap with an existing allowed advertisement from the same IPAM pool in
        /// the same Availability Zone.
        /// </para>
        /// </summary>
        public string Ipv6CidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6CidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv6CidrBlock() => this.Ipv6CidrBlock != null;

        /// <summary>
        /// Gets and sets the property Ipv6NetmaskLength. 
        /// <para>
        /// The netmask length of the IPv6 CIDR block for Amazon to allocate. Valid values are
        /// from 52 to 64. You can't specify <c>Ipv6NetmaskLength</c> with <c>IpamPoolId</c> or
        /// a CIDR block. When you specify a netmask length, the only supported type is <c>internet</c>.
        /// </para>
        /// </summary>
        public int? Ipv6NetmaskLength { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6NetmaskLength property is set.
        /// </summary>
        internal bool IsSetIpv6NetmaskLength() => this.Ipv6NetmaskLength.HasValue;

        /// <summary>
        /// Gets and sets the property Types. 
        /// <para>
        /// The locations where the CIDR block can be advertised. <c>internet</c> also includes
        /// <c>aws-global-network</c>, so you can't specify both.
        /// </para>
        ///  
        /// <para>
        /// If you specify a netmask length instead of an IPAM pool and CIDR block, the only supported
        /// type is <c>internet</c>. The type defaults to <c>internet</c> if you omit this parameter.
        /// Otherwise, you must specify at least one type.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> Types { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Types property is set.
        /// </summary>
        internal bool IsSetTypes() => this.Types != null && (this.Types.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property VirtualEdgeNetworkGatewayId. 
        /// <para>
        /// The ID of the virtual edge network gateway.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string VirtualEdgeNetworkGatewayId { get; set; }

        /// <summary>
        /// Checks to see if the VirtualEdgeNetworkGatewayId property is set.
        /// </summary>
        internal bool IsSetVirtualEdgeNetworkGatewayId() => this.VirtualEdgeNetworkGatewayId != null;
    }
}
