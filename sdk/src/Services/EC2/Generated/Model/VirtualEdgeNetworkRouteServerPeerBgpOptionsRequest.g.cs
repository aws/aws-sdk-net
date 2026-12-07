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
    /// Describes the BGP options for a virtual edge network route server peer.
    /// </summary>
    public partial class VirtualEdgeNetworkRouteServerPeerBgpOptionsRequest
    {
        /// <summary>
        /// Gets and sets the property BfdConfiguration. 
        /// <para>
        /// The BFD configuration for the peer. You can specify this only when <c>PeerLivenessDetection</c>
        /// is <c>bfd</c>.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkRouteServerPeerBfdConfigurationRequest BfdConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the BfdConfiguration property is set.
        /// </summary>
        internal bool IsSetBfdConfiguration() => this.BfdConfiguration != null;

        /// <summary>
        /// Gets and sets the property PeerAsn. 
        /// <para>
        /// The autonomous system number (ASN) of the peer. The ASN must be a private ASN in the
        /// range 64512-65534 or 4200000000-4294967294.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? PeerAsn { get; set; }

        /// <summary>
        /// Checks to see if the PeerAsn property is set.
        /// </summary>
        internal bool IsSetPeerAsn() => this.PeerAsn.HasValue;

        /// <summary>
        /// Gets and sets the property PeerLivenessDetection. 
        /// <para>
        /// The method used to detect whether the peer is available. The default is <c>bgp-keepalive</c>.
        /// </para>
        /// </summary>
        public VirtualEdgeNetworkRouteServerPeerLivenessDetection PeerLivenessDetection { get; set; }

        /// <summary>
        /// Checks to see if the PeerLivenessDetection property is set.
        /// </summary>
        internal bool IsSetPeerLivenessDetection() => this.PeerLivenessDetection != null;
    }
}
