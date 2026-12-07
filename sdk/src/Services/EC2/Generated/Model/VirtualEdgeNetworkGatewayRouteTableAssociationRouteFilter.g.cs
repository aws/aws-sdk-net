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
    /// Describes a route filter for a virtual edge network gateway route table association.
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRouteTableAssociationRouteFilter
    {
        /// <summary>
        /// Gets and sets the property MaxPrefixLength. 
        /// <para>
        /// The maximum prefix length of routes that route server peers can advertise. Routes
        /// that are more specific are filtered out of the forwarding information base (FIB).
        /// </para>
        /// </summary>
        public int? MaxPrefixLength { get; set; }

        /// <summary>
        /// Checks to see if the MaxPrefixLength property is set.
        /// </summary>
        internal bool IsSetMaxPrefixLength() => this.MaxPrefixLength.HasValue;
    }
}
