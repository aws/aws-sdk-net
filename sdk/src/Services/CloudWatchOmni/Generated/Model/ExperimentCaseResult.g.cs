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
    /// The result of running and scoring one dataset case in a run, as reported with PutExperimentRunResults.
    /// </summary>
    public partial class ExperimentCaseResult
    {
        /// <summary>
        /// Gets and sets the property CaseId. The ID of the dataset case. Each case can appear
        /// at most once in a request.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CaseId { get; set; }

        /// <summary>
        /// Checks to see if the CaseId property is set.
        /// </summary>
        internal bool IsSetCaseId() => this.CaseId != null;

        /// <summary>
        /// Gets and sets the property Evaluators. The evaluator results for the case, up to 20.
        /// Each entry refers to one of the run's evaluators.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<CaseEvaluatorResult> Evaluators { get; set; } = AWSConfigs.InitializeCollections ? new List<CaseEvaluatorResult>() : null;

        /// <summary>
        /// Checks to see if the Evaluators property is set.
        /// </summary>
        internal bool IsSetEvaluators() => this.Evaluators != null && (this.Evaluators.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExecutionStatus. The outcome of running the case against
        /// the target, before scoring.
        /// </summary>
        [AWSProperty(Required = true)]
        public CaseExecutionStatus ExecutionStatus { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionStatus property is set.
        /// </summary>
        internal bool IsSetExecutionStatus() => this.ExecutionStatus != null;

        /// <summary>
        /// Gets and sets the property SessionId. The ID of the session in which the target ran
        /// the case.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string SessionId { get; set; }

        /// <summary>
        /// Checks to see if the SessionId property is set.
        /// </summary>
        internal bool IsSetSessionId() => this.SessionId != null;

        /// <summary>
        /// Gets and sets the property StatusReason. The reason for the execution status. Required
        /// when executionStatus is TARGET_ERROR or TIMED_OUT, optional for NOT_RUN, and absent
        /// for COMPLETED.
        /// </summary>
        public CaseStatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property Turns. The turns of the case, up to 50, in the order they
        /// ran.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public List<CaseTurn> Turns { get; set; } = AWSConfigs.InitializeCollections ? new List<CaseTurn>() : null;

        /// <summary>
        /// Checks to see if the Turns property is set.
        /// </summary>
        internal bool IsSetTurns() => this.Turns != null && (this.Turns.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
