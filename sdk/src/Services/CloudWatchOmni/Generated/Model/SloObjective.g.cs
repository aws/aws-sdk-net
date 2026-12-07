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
    /// The reliability target of an SLO.
    /// </summary>
    public partial class SloObjective
    {
        /// <summary>
        /// Gets and sets the property Target. The target attainment as a percentage, greater
        /// than 0 and less than 100, with at most three decimal places. For example, 99.9.
        /// </summary>
        [AWSProperty(Required = true)]
        public double? Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target.HasValue;

        /// <summary>
        /// Gets and sets the property TimeWindow. The window the target is measured over. Together
        /// with the target it defines the error budget.
        /// </summary>
        [AWSProperty(Required = true)]
        public SloTimeWindow TimeWindow { get; set; }

        /// <summary>
        /// Checks to see if the TimeWindow property is set.
        /// </summary>
        internal bool IsSetTimeWindow() => this.TimeWindow != null;

        /// <summary>
        /// Gets and sets the property WarningBudgetConsumedRatio. The share of the error budget
        /// consumed at which the SLO enters the WARNING state, greater than 0 and less than 1.
        /// There is no default: when absent, the SLO is never WARNING.
        /// </summary>
        public double? WarningBudgetConsumedRatio { get; set; }

        /// <summary>
        /// Checks to see if the WarningBudgetConsumedRatio property is set.
        /// </summary>
        internal bool IsSetWarningBudgetConsumedRatio() => this.WarningBudgetConsumedRatio.HasValue;
    }
}
