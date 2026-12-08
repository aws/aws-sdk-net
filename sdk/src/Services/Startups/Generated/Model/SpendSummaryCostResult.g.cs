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

namespace Amazon.Startups.Model
{
    /// <summary>
    /// The successfully generated summary of costs incurred for your account
    /// </summary>
    public partial class SpendSummaryCostResult
    {
        /// <summary>
        /// Gets and sets the property LastMonth. The total amount spent last month
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string LastMonth { get; set; }

        /// <summary>
        /// Checks to see if the LastMonth property is set.
        /// </summary>
        internal bool IsSetLastMonth() => this.LastMonth != null;

        /// <summary>
        /// Gets and sets the property LastThirtyDayAverage. Average daily amount for the last
        /// 30 days
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string LastThirtyDayAverage { get; set; }

        /// <summary>
        /// Checks to see if the LastThirtyDayAverage property is set.
        /// </summary>
        internal bool IsSetLastThirtyDayAverage() => this.LastThirtyDayAverage != null;

        /// <summary>
        /// Gets and sets the property LastThirtyDayServiceBreakdown. Breakdown of the last 30
        /// days of cost by service
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 51)]
        public Dictionary<string, string> LastThirtyDayServiceBreakdown { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the LastThirtyDayServiceBreakdown property is set.
        /// </summary>
        internal bool IsSetLastThirtyDayServiceBreakdown() => this.LastThirtyDayServiceBreakdown != null && (this.LastThirtyDayServiceBreakdown.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MonthToDate. The total amount spent so far this month
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string MonthToDate { get; set; }

        /// <summary>
        /// Checks to see if the MonthToDate property is set.
        /// </summary>
        internal bool IsSetMonthToDate() => this.MonthToDate != null;

        /// <summary>
        /// Gets and sets the property WeeklyBreakdown. Breakdown of the last 4 weeks of cost
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 4, Max = 4)]
        public List<SpendSummaryCostBreakdownEntry> WeeklyBreakdown { get; set; } = AWSConfigs.InitializeCollections ? new List<SpendSummaryCostBreakdownEntry>() : null;

        /// <summary>
        /// Checks to see if the WeeklyBreakdown property is set.
        /// </summary>
        internal bool IsSetWeeklyBreakdown() => this.WeeklyBreakdown != null && (this.WeeklyBreakdown.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
