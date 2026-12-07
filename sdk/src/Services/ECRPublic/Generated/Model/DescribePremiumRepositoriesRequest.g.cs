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
    /// Container for the parameters to the DescribePremiumRepositories operation. Describes
    /// the premium repositories in a public registry, including their Amazon Web Services
    /// Marketplace products, associated repositories, and state. Repositories in the <c>DRAFT</c>,
    /// <c>AVAILABLE</c>, and <c>HIDDEN</c> states are returned.
    /// </summary>
    public partial class DescribePremiumRepositoriesRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results that <c>DescribePremiumRepositories</c> returns in paginated
        /// output. When you use this parameter, <c>DescribePremiumRepositories</c> returns only
        /// <c>maxResults</c> results in a single page along with a <c>nextToken</c> response
        /// element. To see the remaining results, send another <c>DescribePremiumRepositories</c>
        /// request with the returned <c>nextToken</c> value. You can specify a value between
        /// 1 and 1000. If you don't use this parameter, <c>DescribePremiumRepositories</c> returns
        /// up to 100 results and a <c>nextToken</c> value, if applicable.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> value that's returned from a previous paginated <c>DescribePremiumRepositories</c>
        /// request where you used <c>maxResults</c> and the results exceeded the value of that
        /// parameter. Pagination continues from the end of the previous results that returned
        /// the <c>nextToken</c> value. If there are no more results to return, this value is
        /// <c>null</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This token should be treated as an opaque identifier that is only used to retrieve
        /// the next items in a list and not for other programmatic purposes.
        /// </para>
        ///  </note>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID that's associated with the public registry that
        /// contains the premium repositories to describe. If you do not specify a registry, the
        /// default public registry is assumed. You can specify only your own account ID. Cross-account
        /// access through a repository policy isn't supported for this operation.
        /// </para>
        /// </summary>
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property RepositoryNames. 
        /// <para>
        /// The names of the premium repositories to describe. If this parameter isn't specified,
        /// all premium repositories in the registry are described. If you specify repository
        /// names, you can't use <c>maxResults</c> or <c>nextToken</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<string> RepositoryNames { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the RepositoryNames property is set.
        /// </summary>
        internal bool IsSetRepositoryNames() => this.RepositoryNames != null && (this.RepositoryNames.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
