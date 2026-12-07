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
    /// Container for the parameters to the CreateVirtualEdgeNetworkGatewayRouteTableAssociation
    /// operation. Associates a virtual edge network gateway route table with a secondary
    /// subnet. <para> The secondary subnet must be in the same secondary network as the route
    /// table. The address family of the route table must match the address family of the
    /// secondary subnet CIDR block. </para>
    /// </summary>
    public partial class CreateVirtualEdgeNetworkGatewayRouteTableAssociationRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property BgpOptions. 
        /// <para>
        /// The BGP options for routes advertised by route server peers in the secondary subnet.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteTableAssociationBgpOptionsRequest BgpOptions { get; set; }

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
        /// Gets and sets the property SecondarySubnetId. 
        /// <para>
        /// The ID of the secondary subnet.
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
        /// The tags to assign to the virtual edge network gateway route table association.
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
