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

namespace Amazon.DLM.Model
{
    /// <summary>
    /// <b>[MultiAvailabilityZone policies only]</b> Specifies the interval at which the
    /// policy copies snapshots to the destination Regions.
    /// </summary>
    public partial class CopyInterval
    {
        /// <summary>
        /// Gets and sets the property Interval. 
        /// <para>
        /// The interval between copies, in the unit that you specify for <c>IntervalUnit</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Interval { get; set; }

        /// <summary>
        /// Checks to see if the Interval property is set.
        /// </summary>
        internal bool IsSetInterval() => this.Interval.HasValue;

        /// <summary>
        /// Gets and sets the property IntervalUnit. 
        /// <para>
        /// The unit of time for the copy interval.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>HOURS</c>; The interval is specified in hours.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DAYS</c>; The interval is specified in days.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public CopyIntervalUnitValues IntervalUnit { get; set; }

        /// <summary>
        /// Checks to see if the IntervalUnit property is set.
        /// </summary>
        internal bool IsSetIntervalUnit() => this.IntervalUnit != null;
    }
}
