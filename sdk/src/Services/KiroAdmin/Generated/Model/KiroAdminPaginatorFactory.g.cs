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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// Paginators for the KiroAdmin service
    /// </summary>
    public class KiroAdminPaginatorFactory : IKiroAdminPaginatorFactory
    {
        private readonly IAmazonKiroAdmin client;

        internal KiroAdminPaginatorFactory(IAmazonKiroAdmin client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for ListAssignments operation
        /// </summary>
        public IListAssignmentsPaginator ListAssignments(ListAssignmentsRequest request)
        {
            return new ListAssignmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCreditPurchases operation
        /// </summary>
        public IListCreditPurchasesPaginator ListCreditPurchases(ListCreditPurchasesRequest request)
        {
            return new ListCreditPurchasesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListGroups operation
        /// </summary>
        public IListGroupsPaginator ListGroups(ListGroupsRequest request)
        {
            return new ListGroupsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListProfiles operation
        /// </summary>
        public IListProfilesPaginator ListProfiles(ListProfilesRequest request)
        {
            return new ListProfilesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListUsageLimits operation
        /// </summary>
        public IListUsageLimitsPaginator ListUsageLimits(ListUsageLimitsRequest request)
        {
            return new ListUsageLimitsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListUsers operation
        /// </summary>
        public IListUsersPaginator ListUsers(ListUsersRequest request)
        {
            return new ListUsersPaginator(this.client, request);
        }
    }
}
