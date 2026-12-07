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
    /// Detailed information about an experiment.
    /// </summary>
    public partial class ExperimentDetails
    {
        /// <summary>
        /// Gets and sets the property BaselineRunId. The ID of the run chosen as the experiment's
        /// baseline with UpdateExperiment. Always a COMPLETED target run, never a live control
        /// run. Absent when no baseline is set; deleting that run clears it.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string BaselineRunId { get; set; }

        /// <summary>
        /// Checks to see if the BaselineRunId property is set.
        /// </summary>
        internal bool IsSetBaselineRunId() => this.BaselineRunId != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The time when the experiment was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. The description of the experiment.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ExperimentArn. The ARN of the experiment.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ExperimentArn { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentArn property is set.
        /// </summary>
        internal bool IsSetExperimentArn() => this.ExperimentArn != null;

        /// <summary>
        /// Gets and sets the property ExperimentConfig. The configuration for the experiment's
        /// type.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentConfig ExperimentConfig { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentConfig property is set.
        /// </summary>
        internal bool IsSetExperimentConfig() => this.ExperimentConfig != null;

        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;

        /// <summary>
        /// Gets and sets the property ExperimentType. The type of the experiment.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentType ExperimentType { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentType property is set.
        /// </summary>
        internal bool IsSetExperimentType() => this.ExperimentType != null;

        /// <summary>
        /// Gets and sets the property LatestRun. The most recently started run, including its
        /// verdict when it has a rule.
        /// </summary>
        public ExperimentRunSummary LatestRun { get; set; }

        /// <summary>
        /// Checks to see if the LatestRun property is set.
        /// </summary>
        internal bool IsSetLatestRun() => this.LatestRun != null;

        /// <summary>
        /// Gets and sets the property Name. The name of the experiment.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property RunCount. The number of runs of the experiment, including
        /// live control runs.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? RunCount { get; set; }

        /// <summary>
        /// Checks to see if the RunCount property is set.
        /// </summary>
        internal bool IsSetRunCount() => this.RunCount.HasValue;

        /// <summary>
        /// Gets and sets the property Target. What the experiment tests.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;

        /// <summary>
        /// Gets and sets the property TargetRunCount. The number of runs of the experiment, excluding
        /// live control runs, which share the number of their target run.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? TargetRunCount { get; set; }

        /// <summary>
        /// Checks to see if the TargetRunCount property is set.
        /// </summary>
        internal bool IsSetTargetRunCount() => this.TargetRunCount.HasValue;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The time when the experiment was last updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
