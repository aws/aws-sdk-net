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
    /// Configuration for a DATASET experiment, whose runs test the target against a dataset's
    /// cases. Each run specifies the dataset it tests.
    /// </summary>
    public partial class DatasetExperimentConfig
    {
        /// <summary>
        /// Gets and sets the property CollectTraceStats. Whether to collect statistics from the
        /// agent's spans after each run ends. When true, the service collects them for the run's
        /// cases (models, tools, calls, tokens, latency, and failures) and includes them on the
        /// run as traceStats. When absent or false, runs have no trace stats. When true, the
        /// execution role needs telemetry query permissions, and the queries are billed to the
        /// caller's account. The service verifies the role's access when this is set: the call
        /// fails with TRACE_STATS_ACCESS_DENIED if access is denied, with TRACE_STATS_CHECK_FAILED
        /// if the check fails for another reason, and with TRACE_STATS_UNAVAILABLE where trace
        /// stats are not yet available.
        /// </summary>
        public bool? CollectTraceStats { get; set; }

        /// <summary>
        /// Checks to see if the CollectTraceStats property is set.
        /// </summary>
        internal bool IsSetCollectTraceStats() => this.CollectTraceStats.HasValue;

        /// <summary>
        /// Gets and sets the property ExecutionRoleArn. The ARN of the IAM role that the service
        /// assumes to perform hosted runs and write run records.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string ExecutionRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionRoleArn property is set.
        /// </summary>
        internal bool IsSetExecutionRoleArn() => this.ExecutionRoleArn != null;

        /// <summary>
        /// Gets and sets the property ResultsLogGroup. The name of a Standard-class log group
        /// in the caller's account for run results. Each run writes to its own log stream in
        /// it.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string ResultsLogGroup { get; set; }

        /// <summary>
        /// Checks to see if the ResultsLogGroup property is set.
        /// </summary>
        internal bool IsSetResultsLogGroup() => this.ResultsLogGroup != null;

        /// <summary>
        /// Gets and sets the property TraceLogGroups. The log groups that contain the target's
        /// spans, if they are not in aws/spans. 1 to 10 log groups.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<string> TraceLogGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the TraceLogGroups property is set.
        /// </summary>
        internal bool IsSetTraceLogGroups() => this.TraceLogGroups != null && (this.TraceLogGroups.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
