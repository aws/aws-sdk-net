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
    /// A run-level check, made of a metric and the bound it must meet.
    /// </summary>
    public partial class RunGate
    {
        /// <summary>
        /// Gets and sets the property Bound. The bound the metric must meet for the gate to hold.
        /// Required for every metric except regressedScores, which takes no bound (RULE_BOUND_INVALID
        /// if it has one, FIELD_REQUIRED if another metric has none).
        /// </summary>
        public GateBound Bound { get; set; }

        /// <summary>
        /// Checks to see if the Bound property is set.
        /// </summary>
        internal bool IsSetBound() => this.Bound != null;

        /// <summary>
        /// Gets and sets the property Metric. The metric the gate measures over the run's cases.
        /// </summary>
        [AWSProperty(Required = true)]
        public RunMetric Metric { get; set; }

        /// <summary>
        /// Checks to see if the Metric property is set.
        /// </summary>
        internal bool IsSetMetric() => this.Metric != null;
    }
}
