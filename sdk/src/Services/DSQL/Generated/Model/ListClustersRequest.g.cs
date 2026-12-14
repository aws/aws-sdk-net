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

namespace Amazon.DSQL.Model
{
    /// <summary>
    /// Container for the parameters to the ListClusters operation. Retrieves information
    /// about a list of clusters.
    /// </summary>
    public partial class ListClustersRequest : AmazonDSQLRequest
    {
        /// <summary>
        /// Gets and sets the property IncludeDeleted. 
        /// <para>
        /// Specifies whether to include deleted clusters that you can still recover. If <c>true</c>,
        /// the list includes deleted clusters whose <c>recoverableUntil</c> time hasn't passed.
        /// If you omit this parameter or specify <c>false</c>, deleted clusters aren't listed.
        /// </para>
        /// </summary>
        public bool? IncludeDeleted { get; set; }

        /// <summary>
        /// Checks to see if the IncludeDeleted property is set.
        /// </summary>
        internal bool IsSetIncludeDeleted() => this.IncludeDeleted.HasValue;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// An optional parameter that specifies the maximum number of results to return. You
        /// can use nextToken to display the next page of results.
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
        /// If your initial ListClusters operation returns a nextToken, you can include the returned
        /// nextToken in following ListClusters operations, which returns results in the next
        /// page.
        /// </para>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
