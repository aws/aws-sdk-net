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
    /// The result of checking one of the rule's gates when the run ended.
    /// </summary>
    public partial class VerdictCheck
    {
        /// <summary>
        /// Gets and sets the property Bound. The gate's bound. Absent for regressedScores, which
        /// takes none.
        /// </summary>
        public GateBound Bound { get; set; }

        /// <summary>
        /// Checks to see if the Bound property is set.
        /// </summary>
        internal bool IsSetBound() => this.Bound != null;

        /// <summary>
        /// Gets and sets the property ControlObserved. The control's value of the metric. Present
        /// for vsControl checks.
        /// </summary>
        public double? ControlObserved { get; set; }

        /// <summary>
        /// Checks to see if the ControlObserved property is set.
        /// </summary>
        internal bool IsSetControlObserved() => this.ControlObserved.HasValue;

        /// <summary>
        /// Gets and sets the property Decisive. Whether this check decided a FAILED verdict.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Decisive { get; set; }

        /// <summary>
        /// Checks to see if the Decisive property is set.
        /// </summary>
        internal bool IsSetDecisive() => this.Decisive.HasValue;

        /// <summary>
        /// Gets and sets the property Delta. The change from the control, in the bound's mode,
        /// signed so that positive is better. Absent when the change is not finite, such as in
        /// RATIO mode against a control value of 0.
        /// </summary>
        public double? Delta { get; set; }

        /// <summary>
        /// Checks to see if the Delta property is set.
        /// </summary>
        internal bool IsSetDelta() => this.Delta.HasValue;

        /// <summary>
        /// Gets and sets the property Metric. The gate's metric.
        /// </summary>
        [AWSProperty(Required = true)]
        public RunMetric Metric { get; set; }

        /// <summary>
        /// Checks to see if the Metric property is set.
        /// </summary>
        internal bool IsSetMetric() => this.Metric != null;

        /// <summary>
        /// Gets and sets the property Observed. The metric's value for this run.
        /// </summary>
        public double? Observed { get; set; }

        /// <summary>
        /// Checks to see if the Observed property is set.
        /// </summary>
        internal bool IsSetObserved() => this.Observed.HasValue;

        /// <summary>
        /// Gets and sets the property ObservedByEvaluator. The regressed scores for each evaluator:
        /// one entry for each evaluator both runs have on which the target scored at least one
        /// case worse than the control. Present only on a regressedScores check, where it's empty
        /// when nothing regressed.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<EvaluatorCount> ObservedByEvaluator { get; set; } = AWSConfigs.InitializeCollections ? new List<EvaluatorCount>() : null;

        /// <summary>
        /// Checks to see if the ObservedByEvaluator property is set.
        /// </summary>
        internal bool IsSetObservedByEvaluator() => this.ObservedByEvaluator != null && (this.ObservedByEvaluator.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Passed. Whether the gate held.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Passed { get; set; }

        /// <summary>
        /// Checks to see if the Passed property is set.
        /// </summary>
        internal bool IsSetPassed() => this.Passed.HasValue;
    }
}
