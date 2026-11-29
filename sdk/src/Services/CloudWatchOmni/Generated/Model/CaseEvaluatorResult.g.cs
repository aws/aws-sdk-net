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
    /// One evaluator's result for a case: a score or label, or an error.
    /// </summary>
    public partial class CaseEvaluatorResult
    {
        /// <summary>
        /// Gets and sets the property Error. The error, when the evaluator produced no result
        /// for the case. Cannot be set together with score or label.
        /// </summary>
        public ScoringError Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property EvaluatorId. The ID of the evaluator that produced this
        /// result. Must be one of the run's evaluators.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string EvaluatorId { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatorId property is set.
        /// </summary>
        internal bool IsSetEvaluatorId() => this.EvaluatorId != null;

        /// <summary>
        /// Gets and sets the property Explanation. The evaluator's explanation of the result.
        /// Truncated above 4 KB, in which case explanationTruncated is true.
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 262144)]
        public string Explanation { get; set; }

        /// <summary>
        /// Checks to see if the Explanation property is set.
        /// </summary>
        internal bool IsSetExplanation() => this.Explanation != null;

        /// <summary>
        /// Gets and sets the property ExplanationTruncated. Whether explanation was truncated.
        /// </summary>
        public bool? ExplanationTruncated { get; set; }

        /// <summary>
        /// Checks to see if the ExplanationTruncated property is set.
        /// </summary>
        internal bool IsSetExplanationTruncated() => this.ExplanationTruncated.HasValue;

        /// <summary>
        /// Gets and sets the property Label. The categorical label the evaluator assigned to
        /// the case.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 256)]
        public string Label { get; set; }

        /// <summary>
        /// Checks to see if the Label property is set.
        /// </summary>
        internal bool IsSetLabel() => this.Label != null;

        /// <summary>
        /// Gets and sets the property Score. The numeric score, a finite number from -1e9 to
        /// 1e9. The service keeps up to 12 decimal places.
        /// </summary>
        public double? Score { get; set; }

        /// <summary>
        /// Checks to see if the Score property is set.
        /// </summary>
        internal bool IsSetScore() => this.Score.HasValue;
    }
}
