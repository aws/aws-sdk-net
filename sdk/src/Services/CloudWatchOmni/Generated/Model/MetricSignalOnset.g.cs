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
    /// Omni and is subject to change. A metric that started reporting after a period of absence.
    /// </summary>
    public partial class MetricSignalOnset
    {
        /// <summary>
        /// Gets and sets the property AbsentMinutes. Minutes the metric was absent before it
        /// returned.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? AbsentMinutes { get; set; }

        /// <summary>
        /// Checks to see if the AbsentMinutes property is set.
        /// </summary>
        internal bool IsSetAbsentMinutes() => this.AbsentMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property FirstValue. The first value reported after the gap.
        /// </summary>
        public double? FirstValue { get; set; }

        /// <summary>
        /// Checks to see if the FirstValue property is set.
        /// </summary>
        internal bool IsSetFirstValue() => this.FirstValue.HasValue;
    }
}
