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

namespace Amazon.GroundStation.Model
{
    /// <summary>
    /// Describes the signal bandwidth.
    /// </summary>
    public partial class FrequencyBandwidth
    {
        /// <summary>
        /// Gets and sets the property Units. 
        /// <para>
        /// Signal bandwidth units.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BandwidthUnits Units { get; set; }

        /// <summary>
        /// Checks to see if the Units property is set.
        /// </summary>
        internal bool IsSetUnits() => this.Units != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// Specifies the signal bandwidth value. Valid values depend on the <c>Config</c> type
        /// and on the antenna capabilities at the ground station used for the contact. For the
        /// bandwidths supported at public ground stations, see the <a href="https://docs.aws.amazon.com/ground-station/latest/ug/locations.capabilities.html">AWS
        /// Ground Station Site Capabilities</a>. If you have access to a Dedicated Antenna, the
        /// Dedicated Antenna contract holder can provide this information.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public double? Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value.HasValue;
    }
}
