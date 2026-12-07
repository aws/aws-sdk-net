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
    /// Detailed information about a run of an experiment.
    /// </summary>
    public partial class ExperimentRunDetails
    {
        /// <summary>
        /// Gets and sets the property BatchEvaluation. The progress of the hosted run's batch
        /// evaluation. Hosted runs only.
        /// </summary>
        public BatchEvaluationProgress BatchEvaluation { get; set; }

        /// <summary>
        /// Checks to see if the BatchEvaluation property is set.
        /// </summary>
        internal bool IsSetBatchEvaluation() => this.BatchEvaluation != null;

        /// <summary>
        /// Gets and sets the property CaseRecordsWritten. The number of case records written,
        /// across every attempt and revision.
        /// </summary>
        public int? CaseRecordsWritten { get; set; }

        /// <summary>
        /// Checks to see if the CaseRecordsWritten property is set.
        /// </summary>
        internal bool IsSetCaseRecordsWritten() => this.CaseRecordsWritten.HasValue;

        /// <summary>
        /// Gets and sets the property Checks. The result of checking each of the rule's gates.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 22)]
        public List<VerdictCheck> Checks { get; set; } = AWSConfigs.InitializeCollections ? new List<VerdictCheck>() : null;

        /// <summary>
        /// Checks to see if the Checks property is set.
        /// </summary>
        internal bool IsSetChecks() => this.Checks != null && (this.Checks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CompletedAt. The time when the run ended.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Checks to see if the CompletedAt property is set.
        /// </summary>
        internal bool IsSetCompletedAt() => this.CompletedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Control. What the run is compared against, as given.
        /// </summary>
        public ControlSource Control { get; set; }

        /// <summary>
        /// Checks to see if the Control property is set.
        /// </summary>
        internal bool IsSetControl() => this.Control != null;

        /// <summary>
        /// Gets and sets the property ControlRunId. The ID of the run this run is compared with,
        /// resolved when the run starts: either the live control run or the earlier run.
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
        /// Gets and sets the property Dataset. The dataset the run tested.
        /// </summary>
        public ExperimentRunDataset Dataset { get; set; }

        /// <summary>
        /// Checks to see if the Dataset property is set.
        /// </summary>
        internal bool IsSetDataset() => this.Dataset != null;

        /// <summary>
        /// Gets and sets the property Description. The description of the run, as given to StartExperimentRun
        /// for hosted runs or to the creating PutExperimentRunResults call for reported runs.
        /// Absent when none was given.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Evaluators. The evaluators the run is scored with, as given
        /// to StartExperimentRun for hosted runs or to the creating PutExperimentRunResults call
        /// for reported runs.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 20)]
        public List<ExperimentEvaluator> Evaluators { get; set; } = AWSConfigs.InitializeCollections ? new List<ExperimentEvaluator>() : null;

        /// <summary>
        /// Checks to see if the Evaluators property is set.
        /// </summary>
        internal bool IsSetEvaluators() => this.Evaluators != null && (this.Evaluators.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment the run belongs
        /// to.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;

        /// <summary>
        /// Gets and sets the property Metadata. Key-value facts about what the run tested, as
        /// given when the run was created.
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
        /// Gets and sets the property Metrics. Statistics for each of the run's evaluators.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<EvaluatorMetric> Metrics { get; set; } = AWSConfigs.InitializeCollections ? new List<EvaluatorMetric>() : null;

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null && (this.Metrics.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Producer. The producer that reports the run. Reported runs
        /// only.
        /// </summary>
        public ExperimentProducer Producer { get; set; }

        /// <summary>
        /// Checks to see if the Producer property is set.
        /// </summary>
        internal bool IsSetProducer() => this.Producer != null;

        /// <summary>
        /// Gets and sets the property ProducerPrincipal. The IAM principal that started the run,
        /// without the session name.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ProducerPrincipal { get; set; }

        /// <summary>
        /// Checks to see if the ProducerPrincipal property is set.
        /// </summary>
        internal bool IsSetProducerPrincipal() => this.ProducerPrincipal != null;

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
        /// Gets and sets the property Rule. The rule the run is checked against, as given to
        /// StartExperimentRun for hosted runs or to the creating PutExperimentRunResults call
        /// for reported runs. Absent when the run has no rule, in which case the run has no verdict.
        /// </summary>
        public ExperimentRule Rule { get; set; }

        /// <summary>
        /// Checks to see if the Rule property is set.
        /// </summary>
        internal bool IsSetRule() => this.Rule != null;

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
        /// Gets and sets the property StartedAt. The time when the run started. For reported
        /// runs, the declared run.startedAt, or createdAt if none was declared. For hosted runs,
        /// the time when the batch evaluation was created.
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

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
        /// Gets and sets the property StatusDetail. Additional detail about the status: the StopExperimentRun
        /// detail, or for RUNNER_FAILED, the AgentCore error details as one string of up to 1,000
        /// characters.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 1024)]
        public string StatusDetail { get; set; }

        /// <summary>
        /// Checks to see if the StatusDetail property is set.
        /// </summary>
        internal bool IsSetStatusDetail() => this.StatusDetail != null;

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
        /// Gets and sets the property Summary. Case counts and rates for the run. Updated live
        /// for reported runs; for hosted runs, filled in when the AgentCore batch evaluation
        /// finishes.
        /// </summary>
        public ExperimentCaseSummary Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

        /// <summary>
        /// Gets and sets the property Target. The version of the experiment's target that the
        /// run tested, as given when the run was started or created.
        /// </summary>
        [AWSProperty(Required = true)]
        public TargetConfig Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;

        /// <summary>
        /// Gets and sets the property TargetRunId. For a CONTROL run, the ID of the run it is
        /// the control for.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string TargetRunId { get; set; }

        /// <summary>
        /// Checks to see if the TargetRunId property is set.
        /// </summary>
        internal bool IsSetTargetRunId() => this.TargetRunId != null;

        /// <summary>
        /// Gets and sets the property TraceStats. Statistics from the agent's spans for the run,
        /// read after the run ended. Present once collection has started, which happens for a
        /// run that ends while its experiment has collectTraceStats enabled. Absent otherwise,
        /// including while the run is open.
        /// </summary>
        public RunTraceStats TraceStats { get; set; }

        /// <summary>
        /// Checks to see if the TraceStats property is set.
        /// </summary>
        internal bool IsSetTraceStats() => this.TraceStats != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The time when the run was last updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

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
