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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// The rate at which an SLO is spending its error budget over a recent window.
    /// </summary>
    public partial class SloReportBurnRate
    {
        /// <summary>
        /// Gets and sets the property EstimatedExhaustionTime. When the error budget runs out
        /// if this burn rate continues. A projection, not a guarantee. Absent when the budget
        /// is used up or the rate does not exhaust it before the window ends.
        /// </summary>
        public DateTime? EstimatedExhaustionTime { get; set; }

        /// <summary>
        /// Checks to see if the EstimatedExhaustionTime property is set.
        /// </summary>
        internal bool IsSetEstimatedExhaustionTime() => this.EstimatedExhaustionTime.HasValue;

        /// <summary>
        /// Gets and sets the property Value. The rate of budget spend over the window. 1 means
        /// on pace to use exactly the budget over the SLO's window. Absent when there was no
        /// traffic in it.
        /// </summary>
        public double? Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value.HasValue;

        /// <summary>
        /// Gets and sets the property WindowMinutes. The window actually used, in minutes: the
        /// requested window, shortened to the time the SLO's current SLI took effect when it
        /// reaches back before it.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? WindowMinutes { get; set; }

        /// <summary>
        /// Checks to see if the WindowMinutes property is set.
        /// </summary>
        internal bool IsSetWindowMinutes() => this.WindowMinutes.HasValue;
    }
}
