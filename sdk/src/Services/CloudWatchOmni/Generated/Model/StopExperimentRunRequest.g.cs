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
    /// Container for the parameters to the StopExperimentRun operation. Stops a run. Applies
    /// to runs reported from the caller's code and to hosted runs. The run ends as DID_NOT_FINISH
    /// with statusReason STOPPED; a hosted run is STOPPING until its batch evaluation has
    /// stopped. Stopping a run that is STOPPING or has ended returns its current state. Fails
    /// with a ConflictException (RUN_TERMINAL) while a CompleteExperimentRun call is finishing
    /// the run; retry CompleteExperimentRun instead.
    /// </summary>
    public partial class StopExperimentRunRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property Detail. An optional reason for stopping the run, stored
        /// as the run's statusDetail. For example, "agent unreachable after 5 consecutive errors".
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 1024)]
        public string Detail { get; set; }

        /// <summary>
        /// Checks to see if the Detail property is set.
        /// </summary>
        internal bool IsSetDetail() => this.Detail != null;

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
        /// Gets and sets the property RunId. The ID of the run to stop.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;
    }
}
