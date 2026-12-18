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
    /// A performance constraint for an AI recommendation job. It sets the metric that the
    /// service ranks recommendations by or, for a numeric performance target, the <c>Target</c>
    /// that recommendations must meet (at its <c>Stat</c>, for a latency metric). Without
    /// a <c>Target</c>, the service ranks recommendations by <c>Metric</c>. With a numeric
    /// performance target, the service lists the recommendations that meet it first, cheapest
    /// first: by the deployment's price per hour when the AIWorkloadConfig states a <c>concurrency</c>,
    /// or a <c>concurrency_min</c> above 1 without a <c>search_recipe</c>, and otherwise
    /// by the cost per million output tokens. At an equal price, deployments with fewer accelerator
    /// devices per model copy, and then fewer instances, are listed first. When the AIWorkloadConfig
    /// states a <c>concurrency</c>, or a <c>concurrency_min</c> above 1 without a <c>search_recipe</c>,
    /// each recommended deployment is sized to carry the larger of those stated.
    /// </summary>
    public partial class AIRecommendationConstraint
    {
        /// <summary>
        /// Gets and sets the property Metric. 
        /// <para>
        /// The performance metric. Valid values are <c>ttft-ms</c> (time to first token in milliseconds),
        /// <c>throughput</c>, <c>cost</c>, <c>request-latency-ms</c> (end-to-end request latency
        /// in milliseconds), <c>requests-per-second</c>, and <c>cost-per-million-tokens</c>.
        /// You can use the last three where numeric performance targets are enabled, and you
        /// must set a <c>Target</c> on them. There, you can't set a <c>Target</c> on <c>throughput</c>
        /// or <c>cost</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationMetric Metric { get; set; }

        /// <summary>
        /// Checks to see if the Metric property is set.
        /// </summary>
        internal bool IsSetMetric() => this.Metric != null;

        /// <summary>
        /// Gets and sets the property Stat. 
        /// <para>
        /// The statistic <c>Target</c> applies to. In a numeric performance target, it may be
        /// omitted for <c>ttft-ms</c> and <c>request-latency-ms</c>, where it defaults to <c>p50</c>,
        /// and is omitted for every other metric; the valid values are listed on <c>AIRecommendationStat</c>.
        /// Elsewhere, including on a job with <c>ComputeSpec.ClusterConfig</c> (a HyperPod cluster)
        /// and on a job with <c>AdapterSource</c>, it is required whenever <c>Target</c> is set.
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
        /// A threshold for <c>Metric</c> at <c>Stat</c>, in the metric's unit. Where numeric
        /// performance targets are enabled, on compute that supports them, and there is no <c>AdapterSource</c>,
        /// <c>Target</c> must be positive and makes the constraint a numeric performance target:
        /// a ceiling or a floor, as each metric's documentation states. A <c>Target</c> on <c>throughput</c>
        /// or <c>cost</c> is rejected there; use <c>requests-per-second</c> or <c>cost-per-million-tokens</c>.
        /// One numeric target is supported for now. A job with <c>ComputeSpec.ClusterConfig</c>
        /// (a HyperPod cluster) doesn't support numeric performance targets yet: there a single
        /// constraint on <c>ttft-ms</c>, <c>throughput</c>, or <c>cost</c> keeps its <c>Target</c>
        /// unapplied, as before, and any other numeric performance target is rejected. With a
        /// <c>concurrency</c> value in the workload config, each configuration is judged at that
        /// load, on a deployment sized to carry it: latency per copy at each measured level,
        /// rates and cost at the stated load, or at the deployment's full capacity when it carries
        /// less. The measured levels are the stated value and the highest levels a copy holds,
        /// which are normally above it, so on a deployment with several copies latency can be
        /// judged at a higher per-copy load than each copy carries. To have a lower per-copy
        /// load measured, also set <c>concurrency_min</c> to it: it is always one of the measured
        /// levels. An instance type the service can tell up front can't carry the load within
        /// its <c>AcceleratorLimits</c> cap or 1000 instances is left out. A configuration whose
        /// measured deployment can't carry the load is never listed as meeting the targets; the
        /// closest such configurations are returned as near misses. See <c>AIRecommendation.TargetEvaluations</c>.
        /// Without a <c>concurrency</c> value, the service sweeps the concurrency levels and
        /// judges each configuration at each level; a <c>concurrency_min</c> above 1 without
        /// a <c>search_recipe</c> is then the load each deployment is sized to carry, rates and
        /// cost are judged at the deployment's full capacity, and a configuration that can't
        /// carry it is a near miss in the same way. Numeric targets can't be combined with <c>AdapterSource</c>
        /// (LoRA adapters) yet: such a request with a constraint on another metric is rejected,
        /// and a single constraint on <c>ttft-ms</c>, <c>throughput</c>, or <c>cost</c> keeps
        /// its <c>Target</c> unapplied, as before. A job with a numeric target can use up to
        /// 3 instance types; one whose capacity reservations resolve to more instance types is
        /// rejected. Where numeric performance targets aren't enabled, <c>Target</c> is not applied,
        /// and only <c>Metric</c> is used, as the direction recommendations are ranked in. A
        /// rejection is a 400 at create, except where the service can only decide it when the
        /// job starts: when it couldn't confirm at create that numeric performance targets are
        /// enabled for the account, when it couldn't read the <c>AIWorkloadConfig</c> at create,
        /// when the capacity reservations resolve to more than 3 instance types, and when no
        /// instance type is left that can carry the workload's concurrency within its <c>AcceleratorLimits</c>
        /// cap or 1000 instances. Then the job fails when it starts, before it uses any capacity;
        /// in the last case its <c>FailureReason</c> says why: when 1000 instances fall short,
        /// the highest concurrency the candidates can carry, with the advice to lower <c>concurrency</c>
        /// and <c>concurrency_min</c> to it; and, for each instance type an <c>AcceleratorLimits</c>
        /// cap holds back, the accelerator devices it needs and its <c>MaxAcceleratorDevices</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000000000)]
        public float? Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target.HasValue;
    }
}
