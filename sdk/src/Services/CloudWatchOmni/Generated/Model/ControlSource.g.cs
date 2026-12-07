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
    /// What a run is compared against. Specify exactly one.
    /// </summary>
    public partial class ControlSource
    {
        /// <summary>
        /// Gets and sets the property LatestPassed. Uses the newest earlier run of this experiment
        /// with verdict PASSED that matches this run: the same dataset at the same dataset version
        /// (a run with no version matches only a run with no version), and the same set of evaluator
        /// IDs, in any order. Resolved when the run starts, with the endpointArn filter when
        /// given. Fails with CONTROL_RUN_NOT_FOUND if there is none.
        /// </summary>
        public LatestPassedFilter LatestPassed { get; set; }

        /// <summary>
        /// Checks to see if the LatestPassed property is set.
        /// </summary>
        internal bool IsSetLatestPassed() => this.LatestPassed != null;

        /// <summary>
        /// Gets and sets the property RunId. The ID of an earlier run of this experiment. The
        /// run must be COMPLETED, must not be a CONTROL run, and must match this run: the same
        /// dataset at the same dataset version (a run with no version matches only a run with
        /// no version), and the same set of evaluator IDs, in any order. Fails with CONTROL_RUN_INVALID
        /// otherwise, naming what differs: the dataset version expected and found, or the evaluators
        /// the control is missing or has in extra.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;

        /// <summary>
        /// Gets and sets the property Target. A version of the experiment's target to run alongside
        /// the run as a live control. Hosted runs only. Must be the same kind as the experiment's
        /// target (TARGET_MISMATCH); not supported on reported runs (CONTROL_TARGET_UNSUPPORTED).
        /// </summary>
        public TargetConfig Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
