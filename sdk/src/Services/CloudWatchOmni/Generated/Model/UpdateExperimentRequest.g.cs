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
    /// Container for the parameters to the UpdateExperiment operation. Updates an experiment.
    /// Only the provided fields are changed; omitted fields are left unchanged. A request
    /// must set at least one of name, description, experimentConfig, or baselineRunId, and
    /// the target and type cannot be changed. Fails with a ConflictException if experimentConfig
    /// is changed while a run is RUNNING or STOPPING. Changes to the name, description, or
    /// baseline run are always allowed.
    /// </summary>
    public partial class UpdateExperimentRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property BaselineRunId. The ID of the run to make the experiment's
        /// baseline. Omit to leave unchanged; an empty string clears it. The run must be a COMPLETED
        /// target run of this experiment. A live control's run is rejected whether or not it
        /// has ended, but a run used as another run's historical control is a target run and
        /// is accepted. Otherwise fails with a ValidationException. Deleting the baseline run
        /// clears the baseline.
        /// </summary>
        [AWSProperty(Min = 0, Max = 128)]
        public string BaselineRunId { get; set; }

        /// <summary>
        /// Checks to see if the BaselineRunId property is set.
        /// </summary>
        internal bool IsSetBaselineRunId() => this.BaselineRunId != null;

        /// <summary>
        /// Gets and sets the property Description. A new description of the experiment. Omit
        /// to leave unchanged; an empty string clears it.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ExperimentConfig. A new configuration for the experiment.
        /// Omit to leave unchanged. Replaces the configuration in full, and its member must match
        /// the experiment's type: a DATASET experiment takes only experimentConfig.dataset. The
        /// configuration is validated as in CreateExperiment: a new execution role requires iam:PassRole,
        /// the role must be assumable, and the results log group must exist and use the Standard
        /// log class. Applies to runs started after the update.
        /// </summary>
        public ExperimentConfig ExperimentConfig { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentConfig property is set.
        /// </summary>
        internal bool IsSetExperimentConfig() => this.ExperimentConfig != null;

        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment to update.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;

        /// <summary>
        /// Gets and sets the property Name. A new name for the experiment. Omit to leave unchanged.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;
    }
}
