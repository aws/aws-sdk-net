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
    /// Describes an SSE provider route destination.
    /// </summary>
    public partial class SseRouteSseDestination
    {
        /// <summary>
        /// Gets and sets the property SseRegion. 
        /// <para>
        /// The Region of the SSE provider destination.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string SseRegion { get; set; }

        /// <summary>
        /// Checks to see if the SseRegion property is set.
        /// </summary>
        internal bool IsSetSseRegion() => this.SseRegion != null;

        /// <summary>
        /// Gets and sets the property SseRouteType. 
        /// <para>
        /// The type of SSE provider route. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DEFAULT</c> – A default route that sends traffic from your network to the SSE
        /// provider.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SNAT</c> – A route for the source NAT (SNAT) prefixes that the SSE provider assigned
        /// to your account.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SseRouteType SseRouteType { get; set; }

        /// <summary>
        /// Checks to see if the SseRouteType property is set.
        /// </summary>
        internal bool IsSetSseRouteType() => this.SseRouteType != null;

        /// <summary>
        /// Gets and sets the property SseVendor. 
        /// <para>
        /// The SSE provider.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string SseVendor { get; set; }

        /// <summary>
        /// Checks to see if the SseVendor property is set.
        /// </summary>
        internal bool IsSetSseVendor() => this.SseVendor != null;
    }
}
