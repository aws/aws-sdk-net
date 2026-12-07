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
    /// An error-budget condition on the share of the error budget consumed over the SLO's
    /// window, from 0 to 1. At least one threshold is required; each is breached at or above
    /// its value. A criticalThreshold of 1 fires when the SLO itself misses its target.
    /// </summary>
    public partial class SloErrorBudgetCondition
    {
        /// <summary>
        /// Gets and sets the property CriticalThreshold. The alert is CRITICAL when the consumed
        /// ratio reaches or exceeds this value. Greater than 0 and at most 1, and greater than
        /// warningThreshold when both are set.
        /// </summary>
        public double? CriticalThreshold { get; set; }

        /// <summary>
        /// Checks to see if the CriticalThreshold property is set.
        /// </summary>
        internal bool IsSetCriticalThreshold() => this.CriticalThreshold.HasValue;

        /// <summary>
        /// Gets and sets the property WarningThreshold. The alert is WARNING when the consumed
        /// ratio reaches or exceeds this value. Greater than 0 and at most 1.
        /// </summary>
        public double? WarningThreshold { get; set; }

        /// <summary>
        /// Checks to see if the WarningThreshold property is set.
        /// </summary>
        internal bool IsSetWarningThreshold() => this.WarningThreshold.HasValue;
    }
}
