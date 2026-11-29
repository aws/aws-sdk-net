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
    /// The bound a gate's metric must meet. Specify exactly one.
    /// </summary>
    public partial class GateBound
    {
        /// <summary>
        /// Gets and sets the property Max. The maximum value of the metric. A finite number from
        /// 0 to 1.
        /// </summary>
        public double? Max { get; set; }

        /// <summary>
        /// Checks to see if the Max property is set.
        /// </summary>
        internal bool IsSetMax() => this.Max.HasValue;

        /// <summary>
        /// Gets and sets the property Min. The minimum value of the metric. A finite number from
        /// 0 to 1 for a rate, or from -1e9 to 1e9 for an evaluator average.
        /// </summary>
        public double? Min { get; set; }

        /// <summary>
        /// Checks to see if the Min property is set.
        /// </summary>
        internal bool IsSetMin() => this.Min.HasValue;

        /// <summary>
        /// Gets and sets the property VsControl. A bound relative to the control's value of the
        /// same metric, both over the cases both runs have: passRate and notScoredRate judged
        /// by the rule's criteria on the evaluators both runs have, evaluatorAverage over the
        /// cases both runs scored on it. A check with nothing to compare (an evaluator the control
        /// doesn't have, or no such cases) is skipped and left out of the checks. Not valid on
        /// regressedCases, fixedCases, regressedScores or unpairedCaseRate, which already compare
        /// with the control (RULE_BOUND_INVALID). Requires a control (RULE_CONTROL_REQUIRED).
        /// </summary>
        public ControlBound VsControl { get; set; }

        /// <summary>
        /// Checks to see if the VsControl property is set.
        /// </summary>
        internal bool IsSetVsControl() => this.VsControl != null;
    }
}
