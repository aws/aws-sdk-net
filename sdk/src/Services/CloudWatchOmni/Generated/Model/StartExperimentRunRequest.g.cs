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
    /// Container for the parameters to the StartExperimentRun operation. Starts a hosted
    /// run of an experiment. The service runs the dataset's cases against the given version
    /// of the experiment's target with an Amazon Bedrock AgentCore batch evaluation and scores
    /// them with the given evaluators. The run starts as RUNNING and ends as COMPLETED, or
    /// as DID_NOT_FINISH when it is stopped or fails. Use GetExperimentRun to check the run's
    /// progress. When the run has a rule, it gets a verdict when it ends. A target control
    /// starts a second, live control run alongside this one.
    /// </summary>
    public partial class StartExperimentRunRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. Idempotency token for safe retries. Repeated
        /// requests with the same token return the original run instead of starting another.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Control. An optional control to compare the run with. A
        /// target control starts a second run on the same dataset alongside this one, which uses
        /// a second AgentCore batch evaluation and counts toward the experiment's run quota.
        /// Required by rules that use vsControl or paired metrics (RULE_CONTROL_REQUIRED).
        /// </summary>
        public ControlSource Control { get; set; }

        /// <summary>
        /// Checks to see if the Control property is set.
        /// </summary>
        internal bool IsSetControl() => this.Control != null;

        /// <summary>
        /// Gets and sets the property Dataset. The dataset to run, with source AGENTCORE, an
        /// id and a published version. Fails with FIELD_REQUIRED without a version, and the version
        /// cannot be DRAFT. Omit caseCount and contentHash.
        /// </summary>
        [AWSProperty(Required = true)]
        public ExperimentRunDataset Dataset { get; set; }

        /// <summary>
        /// Checks to see if the Dataset property is set.
        /// </summary>
        internal bool IsSetDataset() => this.Dataset != null;

        /// <summary>
        /// Gets and sets the property Description. An optional description of the run, up to
        /// 1024 characters with no control characters. Cannot be changed after the run starts.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Evaluators. The evaluators to score the run with, from
        /// 1 to 10 for a hosted run. The run's rule can reference only these evaluators.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public List<ExperimentEvaluator> Evaluators { get; set; } = AWSConfigs.InitializeCollections ? new List<ExperimentEvaluator>() : null;

        /// <summary>
        /// Checks to see if the Evaluators property is set.
        /// </summary>
        internal bool IsSetEvaluators() => this.Evaluators != null && (this.Evaluators.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment to start the run
        /// in.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;

        /// <summary>
        /// Gets and sets the property Metadata. Additional details about what the run tested,
        /// beyond the target and dataset versions.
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
        /// Gets and sets the property Rule. An optional rule. When present, the run gets a verdict
        /// when it ends.
        /// </summary>
        public ExperimentRule Rule { get; set; }

        /// <summary>
        /// Checks to see if the Rule property is set.
        /// </summary>
        internal bool IsSetRule() => this.Rule != null;

        /// <summary>
        /// Gets and sets the property Target. The version of the experiment's target to run.
        /// Hosted runs support only agentCoreRuntime.
        /// </summary>
        [AWSProperty(Required = true)]
        public TargetConfig Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
