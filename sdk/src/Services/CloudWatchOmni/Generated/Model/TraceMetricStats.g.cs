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
    /// A per-case metric, with its statistics across the cases with spans.
    /// </summary>
    public partial class TraceMetricStats
    {
        /// <summary>
        /// Gets and sets the property Count. The number of cases with spans that had a value.
        /// The statistics are computed over these cases.
        /// </summary>
        [AWSProperty(Required = true, Min = 0)]
        public int? Count { get; set; }

        /// <summary>
        /// Checks to see if the Count property is set.
        /// </summary>
        internal bool IsSetCount() => this.Count.HasValue;

        /// <summary>
        /// Gets and sets the property Mean. The mean across the cases. Absent when count is 0.
        /// </summary>
        public double? Mean { get; set; }

        /// <summary>
        /// Checks to see if the Mean property is set.
        /// </summary>
        internal bool IsSetMean() => this.Mean.HasValue;

        /// <summary>
        /// Gets and sets the property Name. The metric these statistics are for.
        /// </summary>
        [AWSProperty(Required = true)]
        public TraceMetricName Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property P50. The median across the cases. Absent when count is
        /// 0.
        /// </summary>
        public double? P50 { get; set; }

        /// <summary>
        /// Checks to see if the P50 property is set.
        /// </summary>
        internal bool IsSetP50() => this.P50.HasValue;

        /// <summary>
        /// Gets and sets the property P90. The 90th percentile across the cases. Absent when
        /// count is 0.
        /// </summary>
        public double? P90 { get; set; }

        /// <summary>
        /// Checks to see if the P90 property is set.
        /// </summary>
        internal bool IsSetP90() => this.P90.HasValue;

        /// <summary>
        /// Gets and sets the property Version. The version of the metric's definition. Two runs'
        /// stats are comparable only at equal versions.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version.HasValue;
    }
}
