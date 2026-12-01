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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Paginators for the AmplifyGen3 service
    /// </summary>
    public class AmplifyGen3PaginatorFactory : IAmplifyGen3PaginatorFactory
    {
        private readonly IAmazonAmplifyGen3 client;

        internal AmplifyGen3PaginatorFactory(IAmazonAmplifyGen3 client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for GetEnvironmentsForNetworkConnector operation
        /// </summary>
        public IGetEnvironmentsForNetworkConnectorPaginator GetEnvironmentsForNetworkConnector(GetEnvironmentsForNetworkConnectorRequest request)
        {
            return new GetEnvironmentsForNetworkConnectorPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAccessControls operation
        /// </summary>
        public IListAccessControlsPaginator ListAccessControls(ListAccessControlsRequest request)
        {
            return new ListAccessControlsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAliases operation
        /// </summary>
        public IListAliasesPaginator ListAliases(ListAliasesRequest request)
        {
            return new ListAliasesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListApiKeys operation
        /// </summary>
        public IListApiKeysPaginator ListApiKeys(ListApiKeysRequest request)
        {
            return new ListApiKeysPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListApps operation
        /// </summary>
        public IListAppsPaginator ListApps(ListAppsRequest request)
        {
            return new ListAppsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListBranches operation
        /// </summary>
        public IListBranchesPaginator ListBranches(ListBranchesRequest request)
        {
            return new ListBranchesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDeploymentsForApp operation
        /// </summary>
        public IListDeploymentsForAppPaginator ListDeploymentsForApp(ListDeploymentsForAppRequest request)
        {
            return new ListDeploymentsForAppPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDeploymentsForEnvironment operation
        /// </summary>
        public IListDeploymentsForEnvironmentPaginator ListDeploymentsForEnvironment(ListDeploymentsForEnvironmentRequest request)
        {
            return new ListDeploymentsForEnvironmentPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDomainAssociationsForAccount operation
        /// </summary>
        public IListDomainAssociationsForAccountPaginator ListDomainAssociationsForAccount(ListDomainAssociationsForAccountRequest request)
        {
            return new ListDomainAssociationsForAccountPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDomainAssociationsForApp operation
        /// </summary>
        public IListDomainAssociationsForAppPaginator ListDomainAssociationsForApp(ListDomainAssociationsForAppRequest request)
        {
            return new ListDomainAssociationsForAppPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEnvironmentVariables operation
        /// </summary>
        public IListEnvironmentVariablesPaginator ListEnvironmentVariables(ListEnvironmentVariablesRequest request)
        {
            return new ListEnvironmentVariablesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEnvironments operation
        /// </summary>
        public IListEnvironmentsPaginator ListEnvironments(ListEnvironmentsRequest request)
        {
            return new ListEnvironmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListGitBranches operation
        /// </summary>
        public IListGitBranchesPaginator ListGitBranches(ListGitBranchesRequest request)
        {
            return new ListGitBranchesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListGitConnections operation
        /// </summary>
        public IListGitConnectionsPaginator ListGitConnections(ListGitConnectionsRequest request)
        {
            return new ListGitConnectionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListIntegrationConfigurations operation
        /// </summary>
        public IListIntegrationConfigurationsPaginator ListIntegrationConfigurations(ListIntegrationConfigurationsRequest request)
        {
            return new ListIntegrationConfigurationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListIntegrationConnections operation
        /// </summary>
        public IListIntegrationConnectionsPaginator ListIntegrationConnections(ListIntegrationConnectionsRequest request)
        {
            return new ListIntegrationConnectionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListIntegrationTypes operation
        /// </summary>
        public IListIntegrationTypesPaginator ListIntegrationTypes(ListIntegrationTypesRequest request)
        {
            return new ListIntegrationTypesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListNetworkConnectors operation
        /// </summary>
        public IListNetworkConnectorsPaginator ListNetworkConnectors(ListNetworkConnectorsRequest request)
        {
            return new ListNetworkConnectorsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListPlanViolations operation
        /// </summary>
        public IListPlanViolationsPaginator ListPlanViolations(ListPlanViolationsRequest request)
        {
            return new ListPlanViolationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListRepositories operation
        /// </summary>
        public IListRepositoriesPaginator ListRepositories(ListRepositoriesRequest request)
        {
            return new ListRepositoriesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListSourceUploads operation
        /// </summary>
        public IListSourceUploadsPaginator ListSourceUploads(ListSourceUploadsRequest request)
        {
            return new ListSourceUploadsPaginator(this.client, request);
        }
    }
}
