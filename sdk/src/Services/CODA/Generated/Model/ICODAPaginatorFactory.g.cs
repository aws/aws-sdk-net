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
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Paginators for the CODA service
    /// </summary>
    public interface ICODAPaginatorFactory
    {
        /// <summary>
        /// Paginator for ListAccessGroups operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAccessGroupsPaginator ListAccessGroups(ListAccessGroupsRequest request);

        /// <summary>
        /// Paginator for ListCapabilities operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListCapabilitiesPaginator ListCapabilities(ListCapabilitiesRequest request);

        /// <summary>
        /// Paginator for ListCapabilityGrants operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListCapabilityGrantsPaginator ListCapabilityGrants(ListCapabilityGrantsRequest request);

        /// <summary>
        /// Paginator for ListDelegations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListDelegationsPaginator ListDelegations(ListDelegationsRequest request);

        /// <summary>
        /// Paginator for ListLinkedAccounts operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListLinkedAccountsPaginator ListLinkedAccounts(ListLinkedAccountsRequest request);

        /// <summary>
        /// Paginator for ListPackages operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListPackagesPaginator ListPackages(ListPackagesRequest request);
    }
}
