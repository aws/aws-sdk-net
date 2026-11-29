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
    /// Container for the parameters to the CreateExperiment operation. Creates an experiment.
    /// An experiment defines the target its runs are tested against and the configuration
    /// for its type; each run specifies the dataset it tests and the evaluators it is scored
    /// with. The name, description, and configuration can be changed later, but the target
    /// and type cannot. Use GetExperiment to retrieve the experiment, ListExperiments to
    /// enumerate experiments, UpdateExperiment to modify it, and DeleteExperiment to remove
    /// it.
    /// </summary>
    public partial class CreateExperimentRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. Idempotency token for safe retries. Repeated
        /// requests with the same token return the original result instead of creating a second
        /// experiment.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. An optional description of the experiment.
        /// Up to 1,024 characters, with no control characters.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ExperimentConfig. The configuration for the experiment's
        /// type. Its member must match experimentType: a DATASET experiment takes experimentConfig.dataset.
        /// The caller must have iam:PassRole on the execution role, the role must be assumable,
        /// and the results log group must exist and use the Standard log class.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentConfig ExperimentConfig { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentConfig property is set.
        /// </summary>
        internal bool IsSetExperimentConfig() => this.ExperimentConfig != null;

        /// <summary>
        /// Gets and sets the property ExperimentType. The type of the experiment. Cannot be changed
        /// after the experiment is created.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentType ExperimentType { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentType property is set.
        /// </summary>
        internal bool IsSetExperimentType() => this.ExperimentType != null;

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
        /// Gets and sets the property Tags. The tags to associate with the experiment. Tag keys
        /// that begin with the reserved `aws:` prefix are rejected with a ValidationException.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Target. The target that the experiment tests, including
        /// its service name, environment, and definition. Cannot be changed after the experiment
        /// is created.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
