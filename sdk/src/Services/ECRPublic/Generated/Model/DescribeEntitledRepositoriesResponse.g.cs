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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// This is the response object from the DescribeEntitledRepositories operation.
    /// </summary>
    public partial class DescribeEntitledRepositoriesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> value to include in a future <c>DescribeEntitledRepositories</c>
        /// request. When the results of a <c>DescribeEntitledRepositories</c> request exceed
        /// <c>maxResults</c>, you can use this value to retrieve the next page of results. If
        /// there are no more results to return, this value is <c>null</c>.
        /// </para>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Repositories. 
        /// <para>
        /// A list of premium repositories that you're entitled to. Each entry is a repository
        /// and product pair. A repository that you can access through more than one product appears
        /// once for each product, and the same pair can appear on more than one page. Group entries
        /// by <c>repositoryArn</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1000)]
        public List<EntitledRepository> Repositories { get; set; } = AWSConfigs.InitializeCollections ? new List<EntitledRepository>() : null;

        /// <summary>
        /// Checks to see if the Repositories property is set.
        /// </summary>
        internal bool IsSetRepositories() => this.Repositories != null && (this.Repositories.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
