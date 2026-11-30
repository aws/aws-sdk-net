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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// Container for the parameters to the ListCandidates operation. Lists the candidates
    /// on a leaderboard. You can filter the candidates by dataset or by evaluation criteria,
    /// and sort them by creation time or by a metric. <para> For each evaluation criterion,
    /// <c>ListCandidates</c> returns the metrics from the candidate's most recent evaluation
    /// run. To get all of a candidate's evaluation metrics, use <c>GetCandidate</c>. </para>
    /// <para> Changes that you make with <c>AddCandidate</c> or <c>DeleteCandidate</c> can
    /// take a short time to appear in <c>ListCandidates</c> results. </para>
    /// </summary>
    public partial class ListCandidatesRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// Filters that return only the candidates that match all of the filter values that you
        /// specify.
        /// </para>
        /// </summary>
        public LeaderboardCandidateFilters Filters { get; set; }

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null;

        /// <summary>
        /// Gets and sets the property LeaderboardArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the leaderboard.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string LeaderboardArn { get; set; }

        /// <summary>
        /// Checks to see if the LeaderboardArn property is set.
        /// </summary>
        internal bool IsSetLeaderboardArn() => this.LeaderboardArn != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of candidates to return in the response. The default is 20.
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
        /// If the result of the previous <c>ListCandidates</c> request was truncated, the response
        /// includes a <c>NextToken</c>. To retrieve the next set of candidates, use the token
        /// in the next request. Use the same <c>Filters</c>, <c>SortBy</c>, <c>SortMetric</c>,
        /// and <c>SortOrder</c> as in the previous request. Otherwise, <c>ListCandidates</c>
        /// returns a <c>ValidationException</c> error.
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
        /// The field to sort the candidates by. If you specify <c>METRIC</c>, you must also specify
        /// <c>SortMetric</c>. If you don't specify <c>SortBy</c>, the candidates are sorted by
        /// <c>CandidateId</c>.
        /// </para>
        /// </summary>
        public LeaderboardSortBy SortBy { get; set; }

        /// <summary>
        /// Checks to see if the SortBy property is set.
        /// </summary>
        internal bool IsSetSortBy() => this.SortBy != null;

        /// <summary>
        /// Gets and sets the property SortMetric. 
        /// <para>
        /// The metric to sort the candidates by. Required when <c>SortBy</c> is <c>METRIC</c>.
        /// The response includes only the candidates whose most recent evaluation run reports
        /// this metric.
        /// </para>
        /// </summary>
        public LeaderboardSortMetric SortMetric { get; set; }

        /// <summary>
        /// Checks to see if the SortMetric property is set.
        /// </summary>
        internal bool IsSetSortMetric() => this.SortMetric != null;

        /// <summary>
        /// Gets and sets the property SortOrder. 
        /// <para>
        /// The sort order. The default is <c>DESCENDING</c>.
        /// </para>
        /// </summary>
        public LeaderboardSortOrder SortOrder { get; set; }

        /// <summary>
        /// Checks to see if the SortOrder property is set.
        /// </summary>
        internal bool IsSetSortOrder() => this.SortOrder != null;
    }
}
