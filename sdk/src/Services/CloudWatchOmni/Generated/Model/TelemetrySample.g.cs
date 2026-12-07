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
    /// Omni and is subject to change. One sample from a telemetry stream attached to an anomaly.
    /// For a log anomaly this is a real log line of the matched pattern. The structure is
    /// reused for other anomaly sample types; when a sample type records its own time it
    /// populates `recordedAt`, and when it does not (log lines today) the member is absent.
    /// </summary>
    public partial class TelemetrySample
    {
        /// <summary>
        /// Gets and sets the property Message. The sample text, as it was recorded.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 1500)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property RecordedAt. Time the sample was recorded. Absent for log
        /// samples — the service does not store a per-line time, so the member is omitted. Present
        /// when a sample type records one.
        /// </summary>
        public DateTime? RecordedAt { get; set; }

        /// <summary>
        /// Checks to see if the RecordedAt property is set.
        /// </summary>
        internal bool IsSetRecordedAt() => this.RecordedAt.HasValue;
    }
}
