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
    /// This is the response object from the DescribeBudgetSpend operation.
    /// </summary>
    public partial class DescribeBudgetSpendResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property BudgetLimit. 
        /// <para>
        /// The budget limit of the budget.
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
        /// The dimension that the budget limit applies to. With this value and <c>BudgetLimit</c>,
        /// you can tell whether a row is a principal's own limit or a share of a limit for all
        /// principals.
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
        /// Gets and sets the property GroupDefinitions. 
        /// <para>
        /// The grouping that the response uses. The <c>Keys</c> of each row in <c>SpendByGroup</c>
        /// follow this order.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 2)]
        public List<GroupDefinition> GroupDefinitions { get; set; } = AWSConfigs.InitializeCollections ? new List<GroupDefinition>() : null;

        /// <summary>
        /// Checks to see if the GroupDefinitions property is set.
        /// </summary>
        internal bool IsSetGroupDefinitions() => this.GroupDefinitions != null && (this.GroupDefinitions.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The pagination token in the service response that indicates the next set of results
        /// that you can retrieve.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property SpendByGroup. 
        /// <para>
        /// The rows of spend for the current period.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<SpendGroup> SpendByGroup { get; set; } = AWSConfigs.InitializeCollections ? new List<SpendGroup>() : null;

        /// <summary>
        /// Checks to see if the SpendByGroup property is set.
        /// </summary>
        internal bool IsSetSpendByGroup() => this.SpendByGroup != null && (this.SpendByGroup.Count > 0 || !AWSConfigs.InitializeCollections);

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
