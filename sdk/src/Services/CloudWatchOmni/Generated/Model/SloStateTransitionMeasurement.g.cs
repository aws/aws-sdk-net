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
    /// The attainment and error budget of an SLO at the time its state last changed.
    /// </summary>
    public partial class SloStateTransitionMeasurement
    {
        /// <summary>
        /// Gets and sets the property Attainment. The percentage of good events or good periods
        /// over the window, from 0 to 100.
        /// </summary>
        public double? Attainment { get; set; }

        /// <summary>
        /// Checks to see if the Attainment property is set.
        /// </summary>
        internal bool IsSetAttainment() => this.Attainment.HasValue;

        /// <summary>
        /// Gets and sets the property ErrorBudget. The error budget allowed and consumed over
        /// the window so far.
        /// </summary>
        public SloErrorBudget ErrorBudget { get; set; }

        /// <summary>
        /// Checks to see if the ErrorBudget property is set.
        /// </summary>
        internal bool IsSetErrorBudget() => this.ErrorBudget != null;

        /// <summary>
        /// Gets and sets the property ErrorBudgetConsumedRatio. The share of the error budget
        /// consumed. Greater than 1 when the state is CRITICAL.
        /// </summary>
        public double? ErrorBudgetConsumedRatio { get; set; }

        /// <summary>
        /// Checks to see if the ErrorBudgetConsumedRatio property is set.
        /// </summary>
        internal bool IsSetErrorBudgetConsumedRatio() => this.ErrorBudgetConsumedRatio.HasValue;
    }
}
