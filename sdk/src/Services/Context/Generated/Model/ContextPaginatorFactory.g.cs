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
#pragma warning disable CS0612,CS0618

namespace Amazon.Context.Model
{
    /// <summary>
    /// Paginators for the Context service
    /// </summary>
    public class ContextPaginatorFactory : IContextPaginatorFactory
    {
        private readonly IAmazonContext client;

        internal ContextPaginatorFactory(IAmazonContext client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for ListAgentContexts operation
        /// </summary>
        public IListAgentContextsPaginator ListAgentContexts(ListAgentContextsRequest request)
        {
            return new ListAgentContextsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListChangeSetOperations operation
        /// </summary>
        public IListChangeSetOperationsPaginator ListChangeSetOperations(ListChangeSetOperationsRequest request)
        {
            return new ListChangeSetOperationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListChangeSets operation
        /// </summary>
        public IListChangeSetsPaginator ListChangeSets(ListChangeSetsRequest request)
        {
            return new ListChangeSetsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListConnections operation
        /// </summary>
        public IListConnectionsPaginator ListConnections(ListConnectionsRequest request)
        {
            return new ListConnectionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCurationPolicies operation
        /// </summary>
        public IListCurationPoliciesPaginator ListCurationPolicies(ListCurationPoliciesRequest request)
        {
            return new ListCurationPoliciesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCurationProposals operation
        /// </summary>
        public IListCurationProposalsPaginator ListCurationProposals(ListCurationProposalsRequest request)
        {
            return new ListCurationProposalsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListOntologies operation
        /// </summary>
        public IListOntologiesPaginator ListOntologies(ListOntologiesRequest request)
        {
            return new ListOntologiesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListOntologyInductions operation
        /// </summary>
        public IListOntologyInductionsPaginator ListOntologyInductions(ListOntologyInductionsRequest request)
        {
            return new ListOntologyInductionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListTasks operation
        /// </summary>
        public IListTasksPaginator ListTasks(ListTasksRequest request)
        {
            return new ListTasksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for SearchAgentContext operation
        /// </summary>
        public ISearchAgentContextPaginator SearchAgentContext(SearchAgentContextRequest request)
        {
            return new SearchAgentContextPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for TraverseAgentContext operation
        /// </summary>
        public ITraverseAgentContextPaginator TraverseAgentContext(TraverseAgentContextRequest request)
        {
            return new TraverseAgentContextPaginator(this.client, request);
        }
    }
}
