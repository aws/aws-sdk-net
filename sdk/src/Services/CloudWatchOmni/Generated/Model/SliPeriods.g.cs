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
    /// A time-slice SLI. The query produces one value per period, and each period is judged
    /// good or bad against a threshold. Provide exactly one of good or bad. A period whose
    /// query returns no data is held for up to an hour in case its data arrives late. If
    /// it is still empty after that, it counts as good and is added to the total. Periods
    /// that are never evaluated, because evaluation stopped for longer than the catch-up
    /// limit, count as neither good nor bad.
    /// </summary>
    public partial class SliPeriods
    {
        /// <summary>
        /// Gets and sets the property Bad. A period is bad when its value meets this condition.
        /// </summary>
        public SliPeriodCondition Bad { get; set; }

        /// <summary>
        /// Checks to see if the Bad property is set.
        /// </summary>
        internal bool IsSetBad() => this.Bad != null;

        /// <summary>
        /// Gets and sets the property Good. A period is good when its value meets this condition.
        /// </summary>
        public SliPeriodCondition Good { get; set; }

        /// <summary>
        /// Checks to see if the Good property is set.
        /// </summary>
        internal bool IsSetGood() => this.Good != null;

        /// <summary>
        /// Gets and sets the property PeriodMinutes. The length of each period in minutes, aligned
        /// to the clock: 1 or 5. Defaults to 1. The error budget is counted in periods.
        /// </summary>
        public int? PeriodMinutes { get; set; }

        /// <summary>
        /// Checks to see if the PeriodMinutes property is set.
        /// </summary>
        internal bool IsSetPeriodMinutes() => this.PeriodMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property Query. Query for the per-period value, such as a p99 latency
        /// or a success ratio, evaluated once per period over that period's data only.
        /// </summary>
        [AWSProperty(Required = true)]
        public AlertRuleQuery Query { get; set; }

        /// <summary>
        /// Checks to see if the Query property is set.
        /// </summary>
        internal bool IsSetQuery() => this.Query != null;
    }
}
