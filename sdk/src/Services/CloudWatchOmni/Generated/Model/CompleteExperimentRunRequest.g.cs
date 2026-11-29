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
    /// Container for the parameters to the CompleteExperimentRun operation. Completes a run
    /// that is reported from the caller's code. Call this after reporting the run's cases
    /// with PutExperimentRunResults. The run's status becomes COMPLETED, and the service
    /// computes its summary and, when it has a rule, its verdict. Cases that were never reported
    /// count as not run. The run record is written to the run's log stream in the experiment's
    /// results log group. After the run ends, PutExperimentRunResults calls for it fail with
    /// a ConflictException (RUN_TERMINAL).
    /// </summary>
    public partial class CompleteExperimentRunRequest : AmazonCloudWatchOmniRequest
    {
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
        /// Gets and sets the property RunId. The ID of the run to complete.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;
    }
}
