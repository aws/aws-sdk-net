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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// One target's result at a recommendation. Latency targets are judged on one model copy;
    /// <c>requests-per-second</c>, <c>cost-per-million-tokens</c> and the <c>concurrency</c>
    /// entry on the whole deployment. A deployment of several copies meets a latency target
    /// judged on one copy when it routes requests as <c>DeploymentConfiguration.RoutingConfig</c>
    /// says.
    /// </summary>
    public partial class AIRecommendationTargetEvaluation
    {
        /// <summary>
        /// Gets and sets the property Metric. 
        /// <para>
        /// The metric this result is for: a numeric target's, or <c>concurrency</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationTargetEvaluationMetric Metric { get; set; }

        /// <summary>
        /// Checks to see if the Metric property is set.
        /// </summary>
        internal bool IsSetMetric() => this.Metric != null;

        /// <summary>
        /// Gets and sets the property Result. 
        /// <para>
        ///  <c>MET</c> when the measured value is within <c>Target</c>: at or below it for a
        /// ceiling, and at or above it for a floor. Otherwise, <c>NOT_MET</c>. The result is
        /// judged on the unrounded value, so a <c>Value</c> that equals <c>Target</c> after rounding
        /// can be <c>NOT_MET</c>. For the <c>concurrency</c> entry, <c>Target</c> is the larger
        /// of the AIWorkloadConfig's <c>concurrency</c> and its <c>concurrency_min</c> floor,
        /// of those that apply, <c>Value</c> is the concurrency the deployment carries (<c>InstanceCount</c>
        /// times <c>CopyCountPerInstance</c> times the <c>ClientSideConcurrency</c> of each copy),
        /// and the result is <c>MET</c> when <c>Value</c> is at least <c>Target</c>. A recommendation
        /// meets the targets only when every result is <c>MET</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationTargetResult Result { get; set; }

        /// <summary>
        /// Checks to see if the Result property is set.
        /// </summary>
        internal bool IsSetResult() => this.Result != null;

        /// <summary>
        /// Gets and sets the property Stat. 
        /// <para>
        /// Absent for metrics that take no statistic.
        /// </para>
        /// </summary>
        public AIRecommendationStat Stat { get; set; }

        /// <summary>
        /// Checks to see if the Stat property is set.
        /// </summary>
        internal bool IsSetStat() => this.Stat != null;

        /// <summary>
        /// Gets and sets the property Target. 
        /// <para>
        /// The threshold, as requested; for the <c>concurrency</c> entry, the concurrency the
        /// workload requires.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1000000000)]
        public float? Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target.HasValue;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The measured value, rounded; for the <c>concurrency</c> entry, the concurrency the
        /// deployment carries. With a stated concurrency, rates and cost are those at that load,
        /// or at the deployment's full capacity when it carries less. <c>Result</c> is judged
        /// on the unrounded value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public double? Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value.HasValue;
    }
}
