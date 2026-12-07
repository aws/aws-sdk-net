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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Paginators for the Context service
    /// </summary>
    public interface IContextPaginatorFactory
    {
        /// <summary>
        /// Paginator for ListAgentContexts operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAgentContextsPaginator ListAgentContexts(ListAgentContextsRequest request);

        /// <summary>
        /// Paginator for ListChangeSetOperations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListChangeSetOperationsPaginator ListChangeSetOperations(ListChangeSetOperationsRequest request);

        /// <summary>
        /// Paginator for ListChangeSets operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListChangeSetsPaginator ListChangeSets(ListChangeSetsRequest request);

        /// <summary>
        /// Paginator for ListConnections operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListConnectionsPaginator ListConnections(ListConnectionsRequest request);

        /// <summary>
        /// Paginator for ListCurationPolicies operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListCurationPoliciesPaginator ListCurationPolicies(ListCurationPoliciesRequest request);

        /// <summary>
        /// Paginator for ListCurationProposals operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListCurationProposalsPaginator ListCurationProposals(ListCurationProposalsRequest request);

        /// <summary>
        /// Paginator for ListOntologies operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListOntologiesPaginator ListOntologies(ListOntologiesRequest request);

        /// <summary>
        /// Paginator for ListOntologyInductions operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListOntologyInductionsPaginator ListOntologyInductions(ListOntologyInductionsRequest request);

        /// <summary>
        /// Paginator for ListTasks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListTasksPaginator ListTasks(ListTasksRequest request);

        /// <summary>
        /// Paginator for SearchAgentContext operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        ISearchAgentContextPaginator SearchAgentContext(SearchAgentContextRequest request);

        /// <summary>
        /// Paginator for TraverseAgentContext operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        ITraverseAgentContextPaginator TraverseAgentContext(TraverseAgentContextRequest request);
    }
}
