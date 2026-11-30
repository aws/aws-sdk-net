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
    /// Container for the parameters to the DescribeEntitledRepositories operation. Returns
    /// the premium repositories that you're entitled to through your active Amazon Web Services
    /// Marketplace purchases. Amazon ECR looks up your purchases by calling the Amazon Web
    /// Services Marketplace <c>SearchAgreements</c> operation on your behalf, so you need
    /// permission for the <c>aws-marketplace:SearchAgreements</c> action in addition to <c>ecr-public:DescribeEntitledRepositories</c>.
    /// </summary>
    public partial class DescribeEntitledRepositoriesRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results that <c>DescribeEntitledRepositories</c> returns in
        /// paginated output. You can specify a value between 1 and 1000. If you don't use this
        /// parameter, <c>DescribeEntitledRepositories</c> returns up to 100 results. A page can
        /// contain fewer than <c>maxResults</c> results, or none, and still return a <c>nextToken</c>.
        /// Keep sending requests until <c>nextToken</c> is <c>null</c>.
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
        /// The <c>nextToken</c> value that's returned from a previous paginated <c>DescribeEntitledRepositories</c>
        /// request. Pagination continues from the end of the previous results. A <c>nextToken</c>
        /// is valid only for the account that received it. If the request fails with <c>InvalidParameterException</c>
        /// because the token no longer matches, start again without a <c>nextToken</c>.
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
    }
}
