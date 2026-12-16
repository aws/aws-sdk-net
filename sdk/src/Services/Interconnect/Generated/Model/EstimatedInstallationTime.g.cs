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

namespace Amazon.Interconnect.Model
{
    /// <summary>
    /// Contains the estimated range of time for a partner to install connectivity at the
    /// searched address, expressed as a low and high value with a unit.
    /// </summary>
    public partial class EstimatedInstallationTime
    {
        /// <summary>
        /// Gets and sets the property Max. 
        /// <para>
        /// The high end of the estimated range.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Max { get; set; }

        /// <summary>
        /// Checks to see if the Max property is set.
        /// </summary>
        internal bool IsSetMax() => this.Max.HasValue;

        /// <summary>
        /// Gets and sets the property Min. 
        /// <para>
        /// The low end of the estimated range.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Min { get; set; }

        /// <summary>
        /// Checks to see if the Min property is set.
        /// </summary>
        internal bool IsSetMin() => this.Min.HasValue;

        /// <summary>
        /// Gets and sets the property Unit. 
        /// <para>
        /// The unit of the range. Possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CALENDAR_DAYS</c> – Calendar days.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BUSINESS_DAYS</c> – Business days.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>WEEKS</c> – Weeks.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public EstimatedInstallationTimeUnit Unit { get; set; }

        /// <summary>
        /// Checks to see if the Unit property is set.
        /// </summary>
        internal bool IsSetUnit() => this.Unit != null;
    }
}
