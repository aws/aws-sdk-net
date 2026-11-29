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
    /// Container for the parameters to the DeleteVirtualEdgeNetworkGatewayAllowedAdvertisement
    /// operation. Deletes an allowed advertisement from a virtual edge network gateway. <para>
    /// An allowed advertisement is identified by the ID of the virtual edge network gateway
    /// and its CIDR block. </para> <para> An allowed advertisement must not be used by a
    /// secondary subnet, and must not cover an advertised route, prior to deletion. </para>
    /// </summary>
    public partial class DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementRequest : AmazonEC2Request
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
        /// Gets and sets the property Ipv4CidrBlock. 
        /// <para>
        /// The IPv4 CIDR block of the allowed advertisement. You must specify either <c>Ipv4CidrBlock</c>
        /// or <c>Ipv6CidrBlock</c>, but not both.
        /// </para>
        /// </summary>
        public string Ipv4CidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv4CidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv4CidrBlock() => this.Ipv4CidrBlock != null;

        /// <summary>
        /// Gets and sets the property Ipv6CidrBlock. 
        /// <para>
        /// The IPv6 CIDR block of the allowed advertisement. You must specify either <c>Ipv4CidrBlock</c>
        /// or <c>Ipv6CidrBlock</c>, but not both.
        /// </para>
        /// </summary>
        public string Ipv6CidrBlock { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6CidrBlock property is set.
        /// </summary>
        internal bool IsSetIpv6CidrBlock() => this.Ipv6CidrBlock != null;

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
