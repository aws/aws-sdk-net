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
    /// Container for the parameters to the DeleteExperimentRun operation. Deletes a run that
    /// has ended. Also deletes the run's stored results and cases, and the live control run
    /// of a target run. Records in the experiment's results log group, in the log stream
    /// {experimentId}/{runId}, are kept, so a deleted run's ID cannot be reused: PutExperimentRunResults
    /// fails with a ConflictException (RUN_ID_DELETED). Deleting a run that does not exist
    /// or was already deleted succeeds, but the experiment must exist. Fails with a ConflictException
    /// (RUN_ACTIVE) while the run is RUNNING or STOPPING; stop or complete it first. Also
    /// fails with RUN_REFERENCED for a live control run while its target run exists, and
    /// for the control of a RUNNING or STOPPING run. A run with many cases can need more
    /// than one call: DELETE_IN_PROGRESS means the delete is still in progress, and repeating
    /// the call continues it.
    /// </summary>
    public partial class DeleteExperimentRunRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment the run belongs
        /// to. The experiment must exist.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;

        /// <summary>
        /// Gets and sets the property RunId. The ID of the run to delete.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;
    }
}
