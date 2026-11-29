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
    /// Container for the parameters to the PutExperimentRunResults operation. Reports a batch
    /// of scored cases for a run. Applies to runs reported from the caller's code (REPORTED
    /// runs). Each call reports up to 25 cases. The first call with a new runId creates the
    /// run and must include the run block. Repeat the call to report more cases, then call
    /// CompleteExperimentRun to end the run. Fails with a ConflictException (RUN_TERMINAL)
    /// for a run that has ended, and (RUN_ID_DELETED) for the runId of a deleted run. The
    /// batch is atomic: an invalid item fails the whole request with a ValidationException
    /// that names the item and field (for example, results[3].caseId), and nothing is written.
    /// A request is at most 1 MB, and each results item at most 256 KB as canonical JSON.
    /// A larger item fails with a ValidationException, and a larger request is rejected before
    /// it reaches the API.
    /// </summary>
    public partial class PutExperimentRunResultsRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. Idempotency token for safe retries. Repeated
        /// requests with the same token and identical input return the recorded response. A call
        /// that fails validation frees the token, so the corrected batch can be resent with the
        /// same token.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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
        /// Gets and sets the property Results. The cases to report: up to 25 distinct cases,
        /// written atomically so that all are accepted or none are. Each item is at most 256
        /// KB as canonical JSON.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 25)]
        public List<ExperimentCaseResult> Results { get; set; } = AWSConfigs.InitializeCollections ? new List<ExperimentCaseResult>() : null;

        /// <summary>
        /// Checks to see if the Results property is set.
        /// </summary>
        internal bool IsSetResults() => this.Results != null && (this.Results.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Run. The details of the run. Required on the call that
        /// creates the run; optional afterwards, and must match the run when present.
        /// </summary>
        public ReportedRunInfo Run { get; set; }

        /// <summary>
        /// Checks to see if the Run property is set.
        /// </summary>
        internal bool IsSetRun() => this.Run != null;

        /// <summary>
        /// Gets and sets the property RunId. The ID of the run, chosen by the caller. A runId
        /// that is new to the experiment creates a run. A call that fails validation does not
        /// create the run.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string RunId { get; set; }

        /// <summary>
        /// Checks to see if the RunId property is set.
        /// </summary>
        internal bool IsSetRunId() => this.RunId != null;
    }
}
