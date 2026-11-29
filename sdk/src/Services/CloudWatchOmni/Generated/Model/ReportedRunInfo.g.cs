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
    /// The definition of a reported run. Required on the PutExperimentRunResults call that
    /// creates the run; optional on later calls, where it must match (RUN_DEFINITION_MISMATCH).
    /// </summary>
    public partial class ReportedRunInfo
    {
        /// <summary>
        /// Gets and sets the property Control. An earlier run to compare this run with. Only
        /// runId or latestPassed is supported (CONTROL_TARGET_UNSUPPORTED for target). Required
        /// by rules that use vsControl bounds or paired metrics.
        /// </summary>
        public ControlSource Control { get; set; }

        /// <summary>
        /// Checks to see if the Control property is set.
        /// </summary>
        internal bool IsSetControl() => this.Control != null;

        /// <summary>
        /// Gets and sets the property Dataset. The dataset the run tested. Required on the creating
        /// call, with its identity and caseCount. Later calls must repeat it exactly or omit
        /// the run block (RUN_DEFINITION_MISMATCH).
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentRunDataset Dataset { get; set; }

        /// <summary>
        /// Checks to see if the Dataset property is set.
        /// </summary>
        internal bool IsSetDataset() => this.Dataset != null;

        /// <summary>
        /// Gets and sets the property Description. A description of what the run is for, up to
        /// 1024 characters with no control characters. Later calls must repeat it exactly or
        /// omit the run block (RUN_DEFINITION_MISMATCH).
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Evaluators. The evaluators the run is scored with, from
        /// 1 to 20. Required on the creating call. The rule and every reported case can name
        /// only these evaluators. Later calls must repeat it exactly or omit the run block (RUN_DEFINITION_MISMATCH).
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
        /// Gets and sets the property Metadata. Key-value facts about what the run tested, beyond
        /// the target and dataset versions.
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
        /// Gets and sets the property Producer. The tool or system that runs the cases and reports
        /// their results.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentProducer Producer { get; set; }

        /// <summary>
        /// Checks to see if the Producer property is set.
        /// </summary>
        internal bool IsSetProducer() => this.Producer != null;

        /// <summary>
        /// Gets and sets the property Rule. The rule to check the run against. Optional; with
        /// a rule, the run gets a verdict when it completes.
        /// </summary>
        public ExperimentRule Rule { get; set; }

        /// <summary>
        /// Checks to see if the Rule property is set.
        /// </summary>
        internal bool IsSetRule() => this.Rule != null;

        /// <summary>
        /// Gets and sets the property StartedAt. The time when the producer started the run,
        /// if it began before the first PutExperimentRunResults call.
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Target. The version of the experiment's target that the
        /// run tested. Must be the same kind as the experiment's target.
        /// </summary>
        public TargetConfig Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
