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
    /// A metric that a gate measures over the run's cases.
    /// </summary>
    public partial class RunMetric
    {
        /// <summary>
        /// Gets and sets the property EvaluatorAverage. The average score of a numeric evaluator.
        /// Higher is better, so the gate takes min, unless the evaluator's scoreDirection is
        /// LOWER_IS_BETTER, when it takes max.
        /// </summary>
        public EvaluatorRef EvaluatorAverage { get; set; }

        /// <summary>
        /// Checks to see if the EvaluatorAverage property is set.
        /// </summary>
        internal bool IsSetEvaluatorAverage() => this.EvaluatorAverage != null;

        /// <summary>
        /// Gets and sets the property FixedCases. The cases that fail on the control and pass
        /// on the target, of the cases both runs have, each judged on both sides by the rule's
        /// criteria on the evaluators both runs have. Higher is better. Requires a control (RULE_CONTROL_REQUIRED).
        /// </summary>
        public Unit FixedCases { get; set; }

        /// <summary>
        /// Checks to see if the FixedCases property is set.
        /// </summary>
        internal bool IsSetFixedCases() => this.FixedCases != null;

        /// <summary>
        /// Gets and sets the property NotScoredRate. The share of cases with no score. Lower
        /// is better. When no min or max gate names this metric, a max of 0.05 applies; a vsControl
        /// gate on it does not replace that default.
        /// </summary>
        public Unit NotScoredRate { get; set; }

        /// <summary>
        /// Checks to see if the NotScoredRate property is set.
        /// </summary>
        internal bool IsSetNotScoredRate() => this.NotScoredRate != null;

        /// <summary>
        /// Gets and sets the property PassRate. The share of cases that pass. Higher is better.
        /// </summary>
        public Unit PassRate { get; set; }

        /// <summary>
        /// Checks to see if the PassRate property is set.
        /// </summary>
        internal bool IsSetPassRate() => this.PassRate != null;

        /// <summary>
        /// Gets and sets the property RegressedCases. The cases that pass on the control and
        /// fail on the target, of the cases both runs have, each judged on both sides by the
        /// rule's criteria on the evaluators both runs have. Lower is better. Requires a control
        /// (RULE_CONTROL_REQUIRED).
        /// </summary>
        public Unit RegressedCases { get; set; }

        /// <summary>
        /// Checks to see if the RegressedCases property is set.
        /// </summary>
        internal bool IsSetRegressedCases() => this.RegressedCases != null;

        /// <summary>
        /// Gets and sets the property RegressedScores. Fails the run when, for any case that
        /// both runs scored, on any evaluator that both runs have, the target scored worse than
        /// the control: lower, or higher for an evaluator whose scoreDirection is LOWER_IS_BETTER
        /// on the target run. Requires a control (RULE_CONTROL_REQUIRED). Takes no bound.
        /// </summary>
        public Unit RegressedScores { get; set; }

        /// <summary>
        /// Checks to see if the RegressedScores property is set.
        /// </summary>
        internal bool IsSetRegressedScores() => this.RegressedScores != null;

        /// <summary>
        /// Gets and sets the property UnpairedCaseRate. The share of cases that are not judged
        /// on both the target and the control. Lower is better. Requires a control (RULE_CONTROL_REQUIRED).
        /// Checked only when the rule has a gate on it: comparing with a control adds no gate.
        /// </summary>
        public Unit UnpairedCaseRate { get; set; }

        /// <summary>
        /// Checks to see if the UnpairedCaseRate property is set.
        /// </summary>
        internal bool IsSetUnpairedCaseRate() => this.UnpairedCaseRate != null;
    }
}
