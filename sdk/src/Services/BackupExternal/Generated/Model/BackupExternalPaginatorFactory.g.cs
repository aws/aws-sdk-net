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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// Paginators for the BackupExternal service
    /// </summary>
    public class BackupExternalPaginatorFactory : IBackupExternalPaginatorFactory
    {
        private readonly IAmazonBackupExternal client;

        internal BackupExternalPaginatorFactory(IAmazonBackupExternal client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for ListAppliances operation
        /// </summary>
        public IListAppliancesPaginator ListAppliances(ListAppliancesRequest request)
        {
            return new ListAppliancesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDisks operation
        /// </summary>
        public IListDisksPaginator ListDisks(ListDisksRequest request)
        {
            return new ListDisksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListNodes operation
        /// </summary>
        public IListNodesPaginator ListNodes(ListNodesRequest request)
        {
            return new ListNodesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListResourceProviders operation
        /// </summary>
        public IListResourceProvidersPaginator ListResourceProviders(ListResourceProvidersRequest request)
        {
            return new ListResourceProvidersPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListResourceTargets operation
        /// </summary>
        public IListResourceTargetsPaginator ListResourceTargets(ListResourceTargetsRequest request)
        {
            return new ListResourceTargetsPaginator(this.client, request);
        }
    }
}
