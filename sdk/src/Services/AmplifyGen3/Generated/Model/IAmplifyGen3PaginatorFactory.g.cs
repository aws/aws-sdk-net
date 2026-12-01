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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Paginators for the AmplifyGen3 service
    /// </summary>
    public interface IAmplifyGen3PaginatorFactory
    {
        /// <summary>
        /// Paginator for GetEnvironmentsForNetworkConnector operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IGetEnvironmentsForNetworkConnectorPaginator GetEnvironmentsForNetworkConnector(GetEnvironmentsForNetworkConnectorRequest request);

        /// <summary>
        /// Paginator for ListAccessControls operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAccessControlsPaginator ListAccessControls(ListAccessControlsRequest request);

        /// <summary>
        /// Paginator for ListAliases operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAliasesPaginator ListAliases(ListAliasesRequest request);

        /// <summary>
        /// Paginator for ListApiKeys operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListApiKeysPaginator ListApiKeys(ListApiKeysRequest request);

        /// <summary>
        /// Paginator for ListApps operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAppsPaginator ListApps(ListAppsRequest request);

        /// <summary>
        /// Paginator for ListBranches operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBranchesPaginator ListBranches(ListBranchesRequest request);

        /// <summary>
        /// Paginator for ListDeploymentsForApp operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListDeploymentsForAppPaginator ListDeploymentsForApp(ListDeploymentsForAppRequest request);

        /// <summary>
        /// Paginator for ListDeploymentsForEnvironment operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListDeploymentsForEnvironmentPaginator ListDeploymentsForEnvironment(ListDeploymentsForEnvironmentRequest request);

        /// <summary>
        /// Paginator for ListDomainAssociationsForAccount operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListDomainAssociationsForAccountPaginator ListDomainAssociationsForAccount(ListDomainAssociationsForAccountRequest request);

        /// <summary>
        /// Paginator for ListDomainAssociationsForApp operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListDomainAssociationsForAppPaginator ListDomainAssociationsForApp(ListDomainAssociationsForAppRequest request);

        /// <summary>
        /// Paginator for ListEnvironmentVariables operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEnvironmentVariablesPaginator ListEnvironmentVariables(ListEnvironmentVariablesRequest request);

        /// <summary>
        /// Paginator for ListEnvironments operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEnvironmentsPaginator ListEnvironments(ListEnvironmentsRequest request);

        /// <summary>
        /// Paginator for ListGitBranches operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListGitBranchesPaginator ListGitBranches(ListGitBranchesRequest request);

        /// <summary>
        /// Paginator for ListGitConnections operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListGitConnectionsPaginator ListGitConnections(ListGitConnectionsRequest request);

        /// <summary>
        /// Paginator for ListIntegrationConfigurations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListIntegrationConfigurationsPaginator ListIntegrationConfigurations(ListIntegrationConfigurationsRequest request);

        /// <summary>
        /// Paginator for ListIntegrationConnections operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListIntegrationConnectionsPaginator ListIntegrationConnections(ListIntegrationConnectionsRequest request);

        /// <summary>
        /// Paginator for ListIntegrationTypes operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListIntegrationTypesPaginator ListIntegrationTypes(ListIntegrationTypesRequest request);

        /// <summary>
        /// Paginator for ListNetworkConnectors operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListNetworkConnectorsPaginator ListNetworkConnectors(ListNetworkConnectorsRequest request);

        /// <summary>
        /// Paginator for ListPlanViolations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListPlanViolationsPaginator ListPlanViolations(ListPlanViolationsRequest request);

        /// <summary>
        /// Paginator for ListRepositories operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListRepositoriesPaginator ListRepositories(ListRepositoriesRequest request);

        /// <summary>
        /// Paginator for ListSourceUploads operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListSourceUploadsPaginator ListSourceUploads(ListSourceUploadsRequest request);
    }
}
