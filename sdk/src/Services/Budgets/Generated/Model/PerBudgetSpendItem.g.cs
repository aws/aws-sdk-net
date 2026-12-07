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

namespace Amazon.Budgets.Model
{
    /// <summary>
    /// A principal's spend in one budget for that budget's current period.
    /// </summary>
    public partial class PerBudgetSpendItem
    {
        /// <summary>
        /// Gets and sets the property BudgetLimit. 
        /// <para>
        /// The budget limit that applies to the principal.
        /// </para>
        /// </summary>
        public Spend BudgetLimit { get; set; }

        /// <summary>
        /// Checks to see if the BudgetLimit property is set.
        /// </summary>
        internal bool IsSetBudgetLimit() => this.BudgetLimit != null;

        /// <summary>
        /// Gets and sets the property BudgetLimitDimensions. 
        /// <para>
        /// The dimension that the budget limit applies to.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public List<BudgetLimitDimension> BudgetLimitDimensions { get; set; } = AWSConfigs.InitializeCollections ? new List<BudgetLimitDimension>() : null;

        /// <summary>
        /// Checks to see if the BudgetLimitDimensions property is set.
        /// </summary>
        internal bool IsSetBudgetLimitDimensions() => this.BudgetLimitDimensions != null && (this.BudgetLimitDimensions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property BudgetName. 
        /// <para>
        /// The name of the budget.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string BudgetName { get; set; }

        /// <summary>
        /// Checks to see if the BudgetName property is set.
        /// </summary>
        internal bool IsSetBudgetName() => this.BudgetName != null;

        /// <summary>
        /// Gets and sets the property Keys. 
        /// <para>
        /// The values of the budget's <c>BudgetLimitDimensions</c>, in the same order. For a
        /// budget with a limit for each principal, this is the ID of the principal. For a budget
        /// with one limit for all principals, the list is empty.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 2)]
        public List<string> Keys { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Keys property is set.
        /// </summary>
        internal bool IsSetKeys() => this.Keys != null && (this.Keys.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property LastUpdatedTime. 
        /// <para>
        /// The time when Amazon Web Services Budgets last updated the spend for the current period.
        /// </para>
        /// </summary>
        public DateTime? LastUpdatedTime { get; set; }

        /// <summary>
        /// Checks to see if the LastUpdatedTime property is set.
        /// </summary>
        internal bool IsSetLastUpdatedTime() => this.LastUpdatedTime.HasValue;

        /// <summary>
        /// Gets and sets the property LastUsageTime. 
        /// <para>
        /// The time of the principal's most recent usage that counts toward the budget.
        /// </para>
        /// </summary>
        public DateTime? LastUsageTime { get; set; }

        /// <summary>
        /// Checks to see if the LastUsageTime property is set.
        /// </summary>
        internal bool IsSetLastUsageTime() => this.LastUsageTime.HasValue;

        /// <summary>
        /// Gets and sets the property LimitStatus. 
        /// <para>
        /// Specifies whether the principal's spend has reached the budget limit.
        /// </para>
        /// </summary>
        public LimitStatus LimitStatus { get; set; }

        /// <summary>
        /// Checks to see if the LimitStatus property is set.
        /// </summary>
        internal bool IsSetLimitStatus() => this.LimitStatus != null;

        /// <summary>
        /// Gets and sets the property Spend. 
        /// <para>
        /// The principal's spend in the budget for the current period.
        /// </para>
        /// </summary>
        public Spend Spend { get; set; }

        /// <summary>
        /// Checks to see if the Spend property is set.
        /// </summary>
        internal bool IsSetSpend() => this.Spend != null;

        /// <summary>
        /// Gets and sets the property TimePeriod. 
        /// <para>
        /// The current period of the budget.
        /// </para>
        /// </summary>
        public TimePeriod TimePeriod { get; set; }

        /// <summary>
        /// Checks to see if the TimePeriod property is set.
        /// </summary>
        internal bool IsSetTimePeriod() => this.TimePeriod != null;
    }
}
