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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Paginators for the WorkSpaces service
    /// </summary>
    public interface IWorkSpacesPaginatorFactory
    {
        /// <summary>
        /// Paginator for DescribeApplicationAssociations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IDescribeApplicationAssociationsPaginator DescribeApplicationAssociations(DescribeApplicationAssociationsRequest request);

        /// <summary>
        /// Paginator for DescribeApplications operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IDescribeApplicationsPaginator DescribeApplications(DescribeApplicationsRequest request);

        /// <summary>
        /// Paginator for DescribeWorkspaceBundles operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], OutputToken = ["NextToken"])]
        IDescribeWorkspaceBundlesPaginator DescribeWorkspaceBundles(DescribeWorkspaceBundlesRequest request);

        /// <summary>
        /// Paginator for DescribeWorkspaceDirectories operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], OutputToken = ["NextToken"])]
        IDescribeWorkspaceDirectoriesPaginator DescribeWorkspaceDirectories(DescribeWorkspaceDirectoriesRequest request);

        /// <summary>
        /// Paginator for DescribeWorkspaces operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "Limit", OutputToken = ["NextToken"])]
        IDescribeWorkspacesPaginator DescribeWorkspaces(DescribeWorkspacesRequest request);

        /// <summary>
        /// Paginator for ListAccountLinks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAccountLinksPaginator ListAccountLinks(ListAccountLinksRequest request);

        /// <summary>
        /// Paginator for ListAccountModels operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAccountModelsPaginator ListAccountModels(ListAccountModelsRequest request);

        /// <summary>
        /// Paginator for ListAgentEnforcedPolicies operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAgentEnforcedPoliciesPaginator ListAgentEnforcedPolicies(ListAgentEnforcedPoliciesRequest request);

        /// <summary>
        /// Paginator for ListAgenticConnectors operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAgenticConnectorsPaginator ListAgenticConnectors(ListAgenticConnectorsRequest request);

        /// <summary>
        /// Paginator for ListAgenticContexts operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAgenticContextsPaginator ListAgenticContexts(ListAgenticContextsRequest request);

        /// <summary>
        /// Paginator for ListAgenticPersonaConfigurations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAgenticPersonaConfigurationsPaginator ListAgenticPersonaConfigurations(ListAgenticPersonaConfigurationsRequest request);

        /// <summary>
        /// Paginator for ListSupportedModels operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListSupportedModelsPaginator ListSupportedModels(ListSupportedModelsRequest request);

        /// <summary>
        /// Paginator for ListWorkspaceEnforcedPolicies operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListWorkspaceEnforcedPoliciesPaginator ListWorkspaceEnforcedPolicies(ListWorkspaceEnforcedPoliciesRequest request);
    }
}
