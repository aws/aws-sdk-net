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
    /// Statistics from the agent's spans for a run's cases, read after the run ended. Informational
    /// only; it is never used for the verdict or for access control. Only spans from the
    /// service of the experiment's target are read, and for reported runs, only from its
    /// environment.
    /// </summary>
    public partial class RunTraceStats
    {
        /// <summary>
        /// Gets and sets the property Attributes. The values each span attribute took across
        /// the cases with spans, up to 20 attributes.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<TraceAttributeStats> Attributes { get; set; } = AWSConfigs.InitializeCollections ? new List<TraceAttributeStats>() : null;

        /// <summary>
        /// Checks to see if the Attributes property is set.
        /// </summary>
        internal bool IsSetAttributes() => this.Attributes != null && (this.Attributes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CasesRead. The number of cases with a traced turn that
        /// were read. All such cases, up to 1,000; beyond that, the 1,000 whose caseId has the
        /// smallest SHA-256 hash, or fewer when their turns exceed 10,000 traces.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000)]
        public int? CasesRead { get; set; }

        /// <summary>
        /// Checks to see if the CasesRead property is set.
        /// </summary>
        internal bool IsSetCasesRead() => this.CasesRead.HasValue;

        /// <summary>
        /// Gets and sets the property CasesWithSpans. The number of cases read that had at least
        /// one of the agent's spans. Every value in attributes and metrics is computed over these
        /// cases.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000)]
        public int? CasesWithSpans { get; set; }

        /// <summary>
        /// Checks to see if the CasesWithSpans property is set.
        /// </summary>
        internal bool IsSetCasesWithSpans() => this.CasesWithSpans.HasValue;

        /// <summary>
        /// Gets and sets the property ComputedAt. The time when the stats were computed.
        /// </summary>
        public DateTime? ComputedAt { get; set; }

        /// <summary>
        /// Checks to see if the ComputedAt property is set.
        /// </summary>
        internal bool IsSetComputedAt() => this.ComputedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Metrics. Per-case metrics, with their statistics across
        /// the cases with spans, up to 20 metrics.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<TraceMetricStats> Metrics { get; set; } = AWSConfigs.InitializeCollections ? new List<TraceMetricStats>() : null;

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null && (this.Metrics.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Sampled. Whether the run had more cases with a traced turn
        /// than casesRead.
        /// </summary>
        public bool? Sampled { get; set; }

        /// <summary>
        /// Checks to see if the Sampled property is set.
        /// </summary>
        internal bool IsSetSampled() => this.Sampled.HasValue;

        /// <summary>
        /// Gets and sets the property Status. The status of the stats. PENDING from the end of
        /// the run until they are computed, usually a minute or two and up to about 15 minutes
        /// while the run's spans are still arriving.
        /// </summary>
        [AWSProperty(Required = true)]
        public TraceStatsStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. Why the stats are UNAVAILABLE. Absent otherwise.
        /// </summary>
        public TraceStatsStatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;
    }
}
