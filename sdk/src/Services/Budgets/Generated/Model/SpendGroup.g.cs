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
    /// One row of a budget's spend for the current period. The row is the spend of one limit,
    /// or of one principal's share when you group by the budget's <c>SpendAttributions</c>
    /// key.
    /// </summary>
    public partial class SpendGroup
    {
        /// <summary>
        /// Gets and sets the property Keys. 
        /// <para>
        /// The values that identify the row, one for each entry in <c>GroupDefinitions</c>, in
        /// the same order. When you group by the budget's <c>SpendAttributions</c> key, the value
        /// is the ID of the principal. The list is empty for the total spend of a budget without
        /// <c>BudgetLimitDimensions</c>.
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
        /// Gets and sets the property LastUsageTime. 
        /// <para>
        /// The time of the most recent usage that counts toward the row. Amazon Web Services
        /// Budgets doesn't return this field when the budget has no <c>BudgetLimitDimensions</c>
        /// or when the budget has no usage in the current period yet.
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
        /// Specifies whether the spend has reached the budget limit that the row counts toward.
        /// That limit is the principal's own limit, or the limit of the whole budget.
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
        /// The spend of the row in the current period.
        /// </para>
        /// </summary>
        public Spend Spend { get; set; }

        /// <summary>
        /// Checks to see if the Spend property is set.
        /// </summary>
        internal bool IsSetSpend() => this.Spend != null;
    }
}
