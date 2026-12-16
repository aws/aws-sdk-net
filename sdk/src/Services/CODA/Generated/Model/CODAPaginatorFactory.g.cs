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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Paginators for the CODA service
    /// </summary>
    public class CODAPaginatorFactory : ICODAPaginatorFactory
    {
        private readonly IAmazonCODA client;

        internal CODAPaginatorFactory(IAmazonCODA client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for ListAccessGroups operation
        /// </summary>
        public IListAccessGroupsPaginator ListAccessGroups(ListAccessGroupsRequest request)
        {
            return new ListAccessGroupsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCapabilities operation
        /// </summary>
        public IListCapabilitiesPaginator ListCapabilities(ListCapabilitiesRequest request)
        {
            return new ListCapabilitiesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCapabilityGrants operation
        /// </summary>
        public IListCapabilityGrantsPaginator ListCapabilityGrants(ListCapabilityGrantsRequest request)
        {
            return new ListCapabilityGrantsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDelegations operation
        /// </summary>
        public IListDelegationsPaginator ListDelegations(ListDelegationsRequest request)
        {
            return new ListDelegationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListLinkedAccounts operation
        /// </summary>
        public IListLinkedAccountsPaginator ListLinkedAccounts(ListLinkedAccountsRequest request)
        {
            return new ListLinkedAccountsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListPackages operation
        /// </summary>
        public IListPackagesPaginator ListPackages(ListPackagesRequest request)
        {
            return new ListPackagesPaginator(this.client, request);
        }
    }
}
