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
    /// Omni and is subject to change. A metric whose event volume fell away. The observed
    /// and expected volume are in `measurement`; these are the fields specific to how the
    /// drop was judged.
    /// </summary>
    public partial class MetricCountDrop
    {
        /// <summary>
        /// Gets and sets the property TailProbability. Probability of seeing this many zero buckets
        /// under the learned zero rate.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public double? TailProbability { get; set; }

        /// <summary>
        /// Checks to see if the TailProbability property is set.
        /// </summary>
        internal bool IsSetTailProbability() => this.TailProbability.HasValue;

        /// <summary>
        /// Gets and sets the property ZeroCount. Buckets in the examined window that reported
        /// exactly zero, out of `measurement.sampleCount`.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? ZeroCount { get; set; }

        /// <summary>
        /// Checks to see if the ZeroCount property is set.
        /// </summary>
        internal bool IsSetZeroCount() => this.ZeroCount.HasValue;
    }
}
