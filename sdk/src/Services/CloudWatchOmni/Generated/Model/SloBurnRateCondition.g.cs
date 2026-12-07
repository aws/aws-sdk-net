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
    /// A burn-rate condition. With a single window, the burn rate over windowMinutes is compared
    /// with the thresholds. With a short window as well, the lower of the two burn rates
    /// is compared, so the alert fires only when both windows breach. At least one threshold
    /// is required; each is breached at or above its value. CRITICAL takes precedence over
    /// WARNING.
    /// </summary>
    public partial class SloBurnRateCondition
    {
        /// <summary>
        /// Gets and sets the property CriticalThreshold. The alert is CRITICAL when the burn
        /// rate reaches or exceeds this multiple of the sustainable rate. Greater than 0, and
        /// greater than warningThreshold when both are set.
        /// </summary>
        public double? CriticalThreshold { get; set; }

        /// <summary>
        /// Checks to see if the CriticalThreshold property is set.
        /// </summary>
        internal bool IsSetCriticalThreshold() => this.CriticalThreshold.HasValue;

        /// <summary>
        /// Gets and sets the property ShortWindowMinutes. The short window of a pair, in multiples
        /// of 5 minutes from 5 through 10080 and shorter than windowMinutes. Omit for a single
        /// window. Recommended pairs are 60/5, 360/30, 1440/60 and 4320/360.
        /// </summary>
        [AWSProperty(Min = 5, Max = 10080)]
        public int? ShortWindowMinutes { get; set; }

        /// <summary>
        /// Checks to see if the ShortWindowMinutes property is set.
        /// </summary>
        internal bool IsSetShortWindowMinutes() => this.ShortWindowMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property WarningThreshold. The alert is WARNING when the burn rate
        /// reaches or exceeds this multiple of the sustainable rate. Greater than 0.
        /// </summary>
        public double? WarningThreshold { get; set; }

        /// <summary>
        /// Checks to see if the WarningThreshold property is set.
        /// </summary>
        internal bool IsSetWarningThreshold() => this.WarningThreshold.HasValue;

        /// <summary>
        /// Gets and sets the property WindowMinutes. The burn-rate window in multiples of 5 minutes,
        /// from 5 through 10080 (7 days).
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 10080)]
        public int? WindowMinutes { get; set; }

        /// <summary>
        /// Checks to see if the WindowMinutes property is set.
        /// </summary>
        internal bool IsSetWindowMinutes() => this.WindowMinutes.HasValue;
    }
}
