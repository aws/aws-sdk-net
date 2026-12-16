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
    /// Container for the parameters to the ListCostCategoryResourceAssociations operation.
    /// Returns resource associations of all cost categories defined in the account. You have
    /// the option to use <c>CostCategoryArn</c> to get the association for a specific cost
    /// category. For benefit level sharing, the resource ARN is <c>arn:aws:billing::&lt;accountId&gt;:benefitlevelsharing/<ri|sp>/&lt;benefitId&gt;/<prioritized|restricted></c>
    /// or <c>arn:aws:billing::&lt;payerAccountId&gt;:benefitlevelsharing/credit/&lt;creditId&gt;</c>.
    /// For a Reserved Instance, <c>&lt;accountId&gt;</c> is the management account. For a
    /// Savings Plan, it's the account that owns the Savings Plan. For benefit group sharing,
    /// the resource ARN is <c>arn:aws:billing::&lt;payerAccountId&gt;:benefitgroupsharing/<risp|credit>/&lt;payerAccountId&gt;</c>.
    /// <c>ListCostCategoryResourceAssociations</c> supports pagination. The request can have
    /// a <c>MaxResults</c> range up to 100.
    /// </summary>
    public partial class ListCostCategoryResourceAssociationsRequest : AmazonCostExplorerRequest
    {
        /// <summary>
        /// Gets and sets the property CostCategoryArn. 
        /// <para>
        /// The unique identifier for your cost category.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string CostCategoryArn { get; set; }

        /// <summary>
        /// Checks to see if the CostCategoryArn property is set.
        /// </summary>
        internal bool IsSetCostCategoryArn() => this.CostCategoryArn != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        ///  The number of entries a paginated response contains. The default is 100. To get the
        /// next page of results, use <c>NextToken</c>. 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        ///  The token to retrieve the next set of results. Amazon Web Services provides the token
        /// when the response from a previous call has more results than the maximum page size.
        /// 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 8192)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
