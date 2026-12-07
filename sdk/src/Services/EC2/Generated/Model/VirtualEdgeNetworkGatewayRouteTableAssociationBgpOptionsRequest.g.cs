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
    /// Describes the BGP options for routes advertised by route server peers in the associated
    /// secondary subnet.
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRouteTableAssociationBgpOptionsRequest
    {
        /// <summary>
        /// Gets and sets the property RouteFilter. 
        /// <para>
        /// The route filter for routes that route server peers advertise.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkGatewayRouteTableAssociationRouteFilterRequest RouteFilter { get; set; }

        /// <summary>
        /// Checks to see if the RouteFilter property is set.
        /// </summary>
        internal bool IsSetRouteFilter() => this.RouteFilter != null;

        /// <summary>
        /// Gets and sets the property RoutePropagationEnabled. 
        /// <para>
        /// Indicates whether to propagate routes that route server peers advertise to the forwarding
        /// information base (FIB). If <c>false</c>, route server peers can establish BGP sessions
        /// and their routes are added to the routing information base (RIB), but the routes are
        /// filtered out of the FIB. The default is <c>true</c>.
        /// </para>
        /// </summary>
        public bool? RoutePropagationEnabled { get; set; }

        /// <summary>
        /// Checks to see if the RoutePropagationEnabled property is set.
        /// </summary>
        internal bool IsSetRoutePropagationEnabled() => this.RoutePropagationEnabled.HasValue;
    }
}
