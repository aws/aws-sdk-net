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
    /// Describes the Bidirectional Forwarding Detection (BFD) configuration for a virtual
    /// edge network route server peer.
    /// </summary>
    public partial class VirtualEdgeNetworkRouteServerPeerBfdConfigurationRequest
    {
        /// <summary>
        /// Gets and sets the property Duration. 
        /// <para>
        /// The minimum interval, in milliseconds, between BFD control packets. Valid values are
        /// from 100 to 30000. The default is 100.
        /// </para>
        /// </summary>
        public int? Duration { get; set; }

        /// <summary>
        /// Checks to see if the Duration property is set.
        /// </summary>
        internal bool IsSetDuration() => this.Duration.HasValue;

        /// <summary>
        /// Gets and sets the property Multiplier. 
        /// <para>
        /// The number of consecutive BFD control packets that can be missed before the peer is
        /// considered unavailable. Valid values are from 3 to 10. The default is 3.
        /// </para>
        /// </summary>
        public int? Multiplier { get; set; }

        /// <summary>
        /// Checks to see if the Multiplier property is set.
        /// </summary>
        internal bool IsSetMultiplier() => this.Multiplier.HasValue;
    }
}
