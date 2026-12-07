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
    /// A read-only summary of a budget's spend for the current budget period.
    /// </summary>
    public partial class SpendSummary
    {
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
        /// Gets and sets the property LimitsReached. 
        /// <para>
        /// The number of budget limits that have been reached in the current period. Amazon Web
        /// Services Budgets doesn't return this field for a budget that has no <c>BudgetLimitDimensions</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? LimitsReached { get; set; }

        /// <summary>
        /// Checks to see if the LimitsReached property is set.
        /// </summary>
        internal bool IsSetLimitsReached() => this.LimitsReached.HasValue;

        /// <summary>
        /// Gets and sets the property PrincipalsWithSpend. 
        /// <para>
        /// The number of principals that have spend in the current period. Amazon Web Services
        /// Budgets doesn't return this field for a budget without <c>BudgetLimitDimensions</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? PrincipalsWithSpend { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalsWithSpend property is set.
        /// </summary>
        internal bool IsSetPrincipalsWithSpend() => this.PrincipalsWithSpend.HasValue;

        /// <summary>
        /// Gets and sets the property TotalSpend. 
        /// <para>
        /// The total spend of the budget in the current period.
        /// </para>
        /// </summary>
        public Spend TotalSpend { get; set; }

        /// <summary>
        /// Checks to see if the TotalSpend property is set.
        /// </summary>
        internal bool IsSetTotalSpend() => this.TotalSpend != null;
    }
}
