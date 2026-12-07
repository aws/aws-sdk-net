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
    /// Describes a destination of an SSE connect route. Exactly one of the members is set.
    /// </summary>
    public partial class SseConnectRouteDestination
    {
        /// <summary>
        /// Gets and sets the property CoreNetworkDestination. 
        /// <para>
        /// The core network destination, if the route points to an SSE connect core network attachment.
        /// </para>
        /// </summary>
        public SseRouteCoreNetworkDestination CoreNetworkDestination { get; set; }

        /// <summary>
        /// Checks to see if the CoreNetworkDestination property is set.
        /// </summary>
        internal bool IsSetCoreNetworkDestination() => this.CoreNetworkDestination != null;

        /// <summary>
        /// Gets and sets the property SseDestination. 
        /// <para>
        /// The SSE provider destination, if the route points to the SSE provider.
        /// </para>
        /// </summary>
        public SseRouteSseDestination SseDestination { get; set; }

        /// <summary>
        /// Checks to see if the SseDestination property is set.
        /// </summary>
        internal bool IsSetSseDestination() => this.SseDestination != null;

        /// <summary>
        /// Gets and sets the property TransitGatewayDestination. 
        /// <para>
        /// The transit gateway destination, if the route points to an SSE connect transit gateway
        /// attachment.
        /// </para>
        /// </summary>
        public SseRouteTransitGatewayDestination TransitGatewayDestination { get; set; }

        /// <summary>
        /// Checks to see if the TransitGatewayDestination property is set.
        /// </summary>
        internal bool IsSetTransitGatewayDestination() => this.TransitGatewayDestination != null;
    }
}
