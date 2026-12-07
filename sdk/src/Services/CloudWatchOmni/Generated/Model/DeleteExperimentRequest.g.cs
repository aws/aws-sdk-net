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
    /// Container for the parameters to the DeleteExperiment operation. Deletes an experiment
    /// and its runs. The runs' stored results and cases are also deleted; records in the
    /// caller's log group are kept. Fails with a ConflictException while a run is RUNNING
    /// or STOPPING; stop the runs first. Deleting an experiment that does not exist or was
    /// already deleted succeeds. A large experiment can take more than one call: while the
    /// delete is still in progress, the call fails with a ConflictException (DELETE_IN_PROGRESS),
    /// and repeating the call continues it.
    /// </summary>
    public partial class DeleteExperimentRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property ExperimentId. The ID of the experiment to delete.
        /// </summary>
        [AWSProperty(Required = true, Min = 30, Max = 30)]
        public string ExperimentId { get; set; }

        /// <summary>
        /// Checks to see if the ExperimentId property is set.
        /// </summary>
        internal bool IsSetExperimentId() => this.ExperimentId != null;
    }
}
