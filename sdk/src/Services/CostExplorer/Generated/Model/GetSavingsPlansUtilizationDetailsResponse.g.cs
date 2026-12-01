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
    /// This is the response object from the GetSavingsPlansUtilizationDetails operation.
    /// </summary>
    public partial class GetSavingsPlansUtilizationDetailsResponse : AmazonWebServiceResponse
    {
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
        /// Gets and sets the property SavingsPlansUtilizationDetails. 
        /// <para>
        /// Retrieves a single daily or monthly Savings Plans utilization rate and details for
        /// your account.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<SavingsPlansUtilizationDetail> SavingsPlansUtilizationDetails { get; set; } = AWSConfigs.InitializeCollections ? new List<SavingsPlansUtilizationDetail>() : null;

        /// <summary>
        /// Checks to see if the SavingsPlansUtilizationDetails property is set.
        /// </summary>
        internal bool IsSetSavingsPlansUtilizationDetails() => this.SavingsPlansUtilizationDetails != null && (this.SavingsPlansUtilizationDetails.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TimePeriod. 
        /// <para>
        /// The time period that the response covers. <c>End</c> can be earlier than the <c>End</c>
        /// date in the request if utilization data isn't complete for the whole period.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateInterval TimePeriod { get; set; }

        /// <summary>
        /// Checks to see if the TimePeriod property is set.
        /// </summary>
        internal bool IsSetTimePeriod() => this.TimePeriod != null;

        /// <summary>
        /// Gets and sets the property Total. 
        /// <para>
        /// The total Savings Plans utilization for the Savings Plans in this page of results.
        /// <c>Total</c> covers only the current page, not the whole query. If the response includes
        /// a <c>NextToken</c>, add <c>TotalCommitment</c> and <c>UsedCommitment</c> across all
        /// pages, and then compute the utilization percentage from those sums.
        /// </para>
        /// </summary>
        public SavingsPlansUtilizationAggregates Total { get; set; }

        /// <summary>
        /// Checks to see if the Total property is set.
        /// </summary>
        internal bool IsSetTotal() => this.Total != null;
    }
}
