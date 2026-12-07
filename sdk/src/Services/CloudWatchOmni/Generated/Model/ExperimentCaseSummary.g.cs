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
    /// Case counts and rates for a run. Rates use casesTotal as the denominator once the
    /// run is COMPLETED, and casesDone while it is RUNNING or STOPPING or when it is DID_NOT_FINISH.
    /// A rate is absent when its denominator is 0.
    /// </summary>
    public partial class ExperimentCaseSummary
    {
        /// <summary>
        /// Gets and sets the property CasesDone. The number of cases that have reached a final
        /// status.
        /// </summary>
        public int? CasesDone { get; set; }

        /// <summary>
        /// Checks to see if the CasesDone property is set.
        /// </summary>
        internal bool IsSetCasesDone() => this.CasesDone.HasValue;

        /// <summary>
        /// Gets and sets the property CasesReported. The number of cases reported so far.
        /// </summary>
        public int? CasesReported { get; set; }

        /// <summary>
        /// Checks to see if the CasesReported property is set.
        /// </summary>
        internal bool IsSetCasesReported() => this.CasesReported.HasValue;

        /// <summary>
        /// Gets and sets the property CasesTotal. The total number of cases in the run.
        /// </summary>
        public int? CasesTotal { get; set; }

        /// <summary>
        /// Checks to see if the CasesTotal property is set.
        /// </summary>
        internal bool IsSetCasesTotal() => this.CasesTotal.HasValue;

        /// <summary>
        /// Gets and sets the property Completed. The number of cases with status COMPLETED.
        /// </summary>
        public int? Completed { get; set; }

        /// <summary>
        /// Checks to see if the Completed property is set.
        /// </summary>
        internal bool IsSetCompleted() => this.Completed.HasValue;

        /// <summary>
        /// Gets and sets the property Failed. The number of cases with status FAILED.
        /// </summary>
        public int? Failed { get; set; }

        /// <summary>
        /// Checks to see if the Failed property is set.
        /// </summary>
        internal bool IsSetFailed() => this.Failed.HasValue;

        /// <summary>
        /// Gets and sets the property NotRun. The number of cases with status NOT_RUN, including
        /// cases that were never reported.
        /// </summary>
        public int? NotRun { get; set; }

        /// <summary>
        /// Checks to see if the NotRun property is set.
        /// </summary>
        internal bool IsSetNotRun() => this.NotRun.HasValue;

        /// <summary>
        /// Gets and sets the property NotScored. The number of cases with status NOT_SCORED.
        /// </summary>
        public int? NotScored { get; set; }

        /// <summary>
        /// Checks to see if the NotScored property is set.
        /// </summary>
        internal bool IsSetNotScored() => this.NotScored.HasValue;

        /// <summary>
        /// Gets and sets the property NotScoredRate. The share of cases with no score, from 0
        /// to 1.
        /// </summary>
        public double? NotScoredRate { get; set; }

        /// <summary>
        /// Checks to see if the NotScoredRate property is set.
        /// </summary>
        internal bool IsSetNotScoredRate() => this.NotScoredRate.HasValue;

        /// <summary>
        /// Gets and sets the property PassRate. The share of cases that passed, from 0 to 1.
        /// Present only for runs with a rule.
        /// </summary>
        public double? PassRate { get; set; }

        /// <summary>
        /// Checks to see if the PassRate property is set.
        /// </summary>
        internal bool IsSetPassRate() => this.PassRate.HasValue;

        /// <summary>
        /// Gets and sets the property Passed. The number of cases with status PASSED.
        /// </summary>
        public int? Passed { get; set; }

        /// <summary>
        /// Checks to see if the Passed property is set.
        /// </summary>
        internal bool IsSetPassed() => this.Passed.HasValue;

        /// <summary>
        /// Gets and sets the property TargetError. The number of cases with status TARGET_ERROR.
        /// </summary>
        public int? TargetError { get; set; }

        /// <summary>
        /// Checks to see if the TargetError property is set.
        /// </summary>
        internal bool IsSetTargetError() => this.TargetError.HasValue;

        /// <summary>
        /// Gets and sets the property TimedOut. The number of cases with status TIMED_OUT.
        /// </summary>
        public int? TimedOut { get; set; }

        /// <summary>
        /// Checks to see if the TimedOut property is set.
        /// </summary>
        internal bool IsSetTimedOut() => this.TimedOut.HasValue;
    }
}
