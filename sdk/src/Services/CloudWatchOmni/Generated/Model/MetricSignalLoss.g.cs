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
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. A metric that stopped reporting.
    /// </summary>
    public partial class MetricSignalLoss
    {
        /// <summary>
        /// Gets and sets the property LastReportedAt. When the metric last reported a value.
        /// </summary>
        public DateTime? LastReportedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastReportedAt property is set.
        /// </summary>
        internal bool IsSetLastReportedAt() => this.LastReportedAt.HasValue;

        /// <summary>
        /// Gets and sets the property LastValue. The last value reported before the gap.
        /// </summary>
        public double? LastValue { get; set; }

        /// <summary>
        /// Checks to see if the LastValue property is set.
        /// </summary>
        internal bool IsSetLastValue() => this.LastValue.HasValue;

        /// <summary>
        /// Gets and sets the property MissingMinutes. Minutes with no data as of this occurrence.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? MissingMinutes { get; set; }

        /// <summary>
        /// Checks to see if the MissingMinutes property is set.
        /// </summary>
        internal bool IsSetMissingMinutes() => this.MissingMinutes.HasValue;
    }
}
