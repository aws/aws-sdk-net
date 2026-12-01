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

namespace Amazon.CostExplorer.Model
{
    /// <summary>
    /// Container for the parameters to the GetSavingsPlansUtilizationDetails operation. Retrieves
    /// attribute data along with aggregate utilization and savings data for a given time
    /// period. This doesn't support granular or grouped data (daily/monthly) in response.
    /// You can't retrieve data by dates in a single response similar to <c>GetSavingsPlanUtilization</c>,
    /// but you have the option to make multiple calls to <c>GetSavingsPlanUtilizationDetails</c>
    /// by providing individual dates. You can use <c>GetDimensionValues</c> in <c>SAVINGS_PLANS</c>
    /// to determine the possible dimension values. <note> <para> <c>GetSavingsPlanUtilizationDetails</c>
    /// internally groups data by <c>SavingsPlansArn</c>. </para> </note>
    /// </summary>
    public partial class GetSavingsPlansUtilizationDetailsRequest : AmazonCostExplorerRequest
    {
        /// <summary>
        /// Gets and sets the property DataType. 
        /// <para>
        /// The data type.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> DataType { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the DataType property is set.
        /// </summary>
        internal bool IsSetDataType() => this.DataType != null && (this.DataType.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Filter. 
        /// <para>
        /// Filters Savings Plans utilization coverage data for active Savings Plans dimensions.
        /// You can filter data with the following dimensions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LINKED_ACCOUNT</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SAVINGS_PLAN_ARN</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SAVINGS_PLANS_TYPE</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REGION</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PAYMENT_OPTION</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>INSTANCE_TYPE_FAMILY</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <c>GetSavingsPlansUtilizationDetails</c> uses the same <a href="https://docs.aws.amazon.com/aws-cost-management/latest/APIReference/API_Expression.html">Expression</a>
        /// object as the other operations. The filter must have one of the following shapes:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A <c>Dimensions</c> expression.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A <c>Not</c> expression that contains one <c>Dimensions</c> expression.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An <c>And</c> expression with two or more operands, where each operand has one of
        /// the two shapes above.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <c>Or</c>, <c>Tags</c>, and <c>CostCategories</c> expressions aren't supported. An
        /// <c>And</c> expression can't contain another <c>And</c>, and a <c>Not</c> expression
        /// can't contain an <c>And</c> or another <c>Not</c>.
        /// </para>
        ///  
        /// <para>
        /// Each dimension can appear only once in the filter, including inside <c>Not</c>. To
        /// filter on several values of a dimension, put all of the values in one expression.
        /// Cost Explorer combines the values in one expression with OR.
        /// </para>
        /// </summary>
        public Expression Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The number of items to be returned in a response. The default is <c>20</c>, with a
        /// minimum value of <c>1</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The token to retrieve the next set of results. Amazon Web Services provides the token
        /// when the response from a previous call has more results than the maximum page size.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 8192)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property SortBy. 
        /// <para>
        /// The value that you want to sort the data by.
        /// </para>
        ///  
        /// <para>
        /// The following values are supported for <c>Key</c>:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>UtilizationPercentage</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TotalCommitment</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UsedCommitment</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UnusedCommitment</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NetSavings</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AmortizedRecurringCommitment</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AmortizedUpfrontCommitment</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The supported values for <c>SortOrder</c> are <c>ASCENDING</c> and <c>DESCENDING</c>.
        /// </para>
        /// </summary>
        public SortDefinition SortBy { get; set; }

        /// <summary>
        /// Checks to see if the SortBy property is set.
        /// </summary>
        internal bool IsSetSortBy() => this.SortBy != null;

        /// <summary>
        /// Gets and sets the property TimePeriod. 
        /// <para>
        /// The time period that you want the usage and costs for. The <c>Start</c> date must
        /// be within 13 months. The <c>End</c> date must be after the <c>Start</c> date.
        /// </para>
        ///  
        /// <para>
        /// The <c>End</c> date is exclusive. If utilization data isn't complete for the whole
        /// period, Cost Explorer moves <c>End</c> earlier to the first day without complete data,
        /// unless <c>DataType</c> is only <c>ATTRIBUTES</c>. The response <c>TimePeriod</c> shows
        /// the period used.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateInterval TimePeriod { get; set; }

        /// <summary>
        /// Checks to see if the TimePeriod property is set.
        /// </summary>
        internal bool IsSetTimePeriod() => this.TimePeriod != null;
    }
}
