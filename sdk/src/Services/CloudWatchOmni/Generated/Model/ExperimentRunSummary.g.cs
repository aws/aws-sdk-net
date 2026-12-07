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
    /// Summary of a run, as returned by ListExperimentRuns. Call GetExperimentRun for the
    /// full run.
    /// </summary>
    public partial class ExperimentRunSummary
    {
        /// <summary>
        /// Gets and sets the property CasesTotal. The total number of cases in the run.
        /// </summary>
        public int? CasesTotal { get; set; }

        /// <summary>
        /// Checks to see if the CasesTotal property is set.
        /// </summary>
        internal bool IsSetCasesTotal() => this.CasesTotal.HasValue;

        /// <summary>
        /// Gets and sets the property CompletedAt. The time when the run ended.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Checks to see if the CompletedAt property is set.
        /// </summary>
        internal bool IsSetCompletedAt() => this.CompletedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ControlPassRate. The control's pass rate under this run's
        /// caseCriteria, set when the run ends.
        /// </summary>
        public double? ControlPassRate { get; set; }

        /// <summary>
        /// Checks to see if the ControlPassRate property is set.
        /// </summary>
        internal bool IsSetControlPassRate() => this.ControlPassRate.HasValue;

        /// <summary>
        /// Gets and sets the property ControlRunId. The ID of the run this run is compared with.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ControlRunId { get; set; }

        /// <summary>
        /// Checks to see if the ControlRunId property is set.
        /// </summary>
        internal bool IsSetControlRunId() => this.ControlRunId != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The time when the run was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DatasetId. The ID of the run's dataset.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string DatasetId { get; set; }

        /// <summary>
        /// Checks to see if the DatasetId property is set.
        /// </summary>
        internal bool IsSetDatasetId() => this.DatasetId != null;

        /// <summary>
        /// Gets and sets the property DatasetName. The name of the run's dataset.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string DatasetName { get; set; }

        /// <summary>
        /// Checks to see if the DatasetName property is set.
        /// </summary>
        internal bool IsSetDatasetName() => this.DatasetName != null;

        /// <summary>
        /// Gets and sets the property DatasetSource. The source of the run's dataset. FILE and
        /// OTHER datasets might have only a name, without an ID.
        /// </summary>
        public DatasetSourceType DatasetSource { get; set; }

        /// <summary>
        /// Checks to see if the DatasetSource property is set.
        /// </summary>
        internal bool IsSetDatasetSource() => this.DatasetSource != null;

        /// <summary>
        /// Gets and sets the property DatasetVersion. The version of the run's dataset.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string DatasetVersion { get; set; }

        /// <summary>
        /// Checks to see if the DatasetVersion property is set.
        /// </summary>
        internal bool IsSetDatasetVersion() => this.DatasetVersion != null;

        /// <summary>
        /// Gets and sets the property Description. The description of the run.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Metadata. Key-value facts about what the run tested.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Metadata { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Metadata property is set.
        /// </summary>
        internal bool IsSetMetadata() => this.Metadata != null && (this.Metadata.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PassRate. The share of the run's cases that passed, from
        /// 0 to 1. Runs with a rule only.
        /// </summary>
        public double? PassRate { get; set; }

        /// <summary>
        /// Checks to see if the PassRate property is set.
        /// </summary>
        internal bool IsSetPassRate() => this.PassRate.HasValue;

        /// <summary>
        /// Gets and sets the property Passed. The number of cases that passed.
        /// </summary>
        public int? Passed { get; set; }

        /// <summary>
        /// Checks to see if the Passed property is set.
        /// </summary>
        internal bool IsSetPassed() => this.Passed.HasValue;

        /// <summary>
        /// Gets and sets the property ProducerKind. The kind of producer that reports the run.
        /// Reported runs only.
        /// </summary>
        public ProducerKind ProducerKind { get; set; }

        /// <summary>
        /// Checks to see if the ProducerKind property is set.
        /// </summary>
        internal bool IsSetProducerKind() => this.ProducerKind != null;

        /// <summary>
        /// Gets and sets the property Role. The role of the run: TARGET, or CONTROL for a live
        /// control run.
        /// </summary>
        [AWSProperty(Required = true)]
        public RunRole Role { get; set; }

        /// <summary>
        /// Checks to see if the Role property is set.
        /// </summary>
        internal bool IsSetRole() => this.Role != null;

        /// <summary>
        /// Gets and sets the property RuleContentHash. The contentHash of the run's rule. Runs
        /// with equal hashes have the same case criteria and gates.
        /// </summary>
        public string RuleContentHash { get; set; }

        /// <summary>
        /// Checks to see if the RuleContentHash property is set.
        /// </summary>
        internal bool IsSetRuleContentHash() => this.RuleContentHash != null;

        /// <summary>
        /// Gets and sets the property RuleName. The name of the run's rule.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string RuleName { get; set; }

        /// <summary>
        /// Checks to see if the RuleName property is set.
        /// </summary>
        internal bool IsSetRuleName() => this.RuleName != null;

        /// <summary>
        /// Gets and sets the property RunId. The ID of the run.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;

        /// <summary>
        /// Gets and sets the property Source. Whether the run is reported by the caller's code
        /// or hosted by the service.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentRunSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;

        /// <summary>
        /// Gets and sets the property Status. The status of the run.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentRunStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. Why the run did not finish. Present when
        /// status is DID_NOT_FINISH.
        /// </summary>
        public ExperimentRunStatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property TargetVersion. The version of the run's target.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string TargetVersion { get; set; }

        /// <summary>
        /// Checks to see if the TargetVersion property is set.
        /// </summary>
        internal bool IsSetTargetVersion() => this.TargetVersion != null;

        /// <summary>
        /// Gets and sets the property TraceStats. The trace stats of the run. Absent on an experiment's
        /// latestRun.
        /// </summary>
        public RunTraceStats TraceStats { get; set; }

        /// <summary>
        /// Checks to see if the TraceStats property is set.
        /// </summary>
        internal bool IsSetTraceStats() => this.TraceStats != null;

        /// <summary>
        /// Gets and sets the property Verdict. The verdict of the run. Present only for runs
        /// with a rule, once the run has ended.
        /// </summary>
        public Verdict Verdict { get; set; }

        /// <summary>
        /// Checks to see if the Verdict property is set.
        /// </summary>
        internal bool IsSetVerdict() => this.Verdict != null;

        /// <summary>
        /// Gets and sets the property VerdictReason. A readable explanation of verdictReasonCode,
        /// such as "pass rate 82% (required 90%)".
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string VerdictReason { get; set; }

        /// <summary>
        /// Checks to see if the VerdictReason property is set.
        /// </summary>
        internal bool IsSetVerdictReason() => this.VerdictReason != null;

        /// <summary>
        /// Gets and sets the property VerdictReasonCode. The reason for the run's verdict.
        /// </summary>
        public VerdictReasonCode VerdictReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the VerdictReasonCode property is set.
        /// </summary>
        internal bool IsSetVerdictReasonCode() => this.VerdictReasonCode != null;
    }
}
