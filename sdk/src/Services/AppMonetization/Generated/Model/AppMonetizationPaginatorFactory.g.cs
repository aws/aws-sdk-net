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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// Paginators for the AppMonetization service
    /// </summary>
    public class AppMonetizationPaginatorFactory : IAppMonetizationPaginatorFactory
    {
        private readonly IAmazonAppMonetization client;

        internal AppMonetizationPaginatorFactory(IAmazonAppMonetization client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for GetMetricUsage operation
        /// </summary>
        public IGetMetricUsagePaginator GetMetricUsage(GetMetricUsageRequest request)
        {
            return new GetMetricUsagePaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetSubscriptionHistory operation
        /// </summary>
        public IGetSubscriptionHistoryPaginator GetSubscriptionHistory(GetSubscriptionHistoryRequest request)
        {
            return new GetSubscriptionHistoryPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListApps operation
        /// </summary>
        public IListAppsPaginator ListApps(ListAppsRequest request)
        {
            return new ListAppsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListMetrics operation
        /// </summary>
        public IListMetricsPaginator ListMetrics(ListMetricsRequest request)
        {
            return new ListMetricsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListOneTimePrices operation
        /// </summary>
        public IListOneTimePricesPaginator ListOneTimePrices(ListOneTimePricesRequest request)
        {
            return new ListOneTimePricesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListPlans operation
        /// </summary>
        public IListPlansPaginator ListPlans(ListPlansRequest request)
        {
            return new ListPlansPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListSubscriptions operation
        /// </summary>
        public IListSubscriptionsPaginator ListSubscriptions(ListSubscriptionsRequest request)
        {
            return new ListSubscriptionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListThirdPartyCosts operation
        /// </summary>
        public IListThirdPartyCostsPaginator ListThirdPartyCosts(ListThirdPartyCostsRequest request)
        {
            return new ListThirdPartyCostsPaginator(this.client, request);
        }
    }
}
