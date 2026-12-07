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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// Paginators for the CertificateManager service
    /// </summary>
    public class CertificateManagerPaginatorFactory : ICertificateManagerPaginatorFactory
    {
        private readonly IAmazonCertificateManager client;

        internal CertificateManagerPaginatorFactory(IAmazonCertificateManager client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for ListAcmeAccounts operation
        /// </summary>
        public IListAcmeAccountsPaginator ListAcmeAccounts(ListAcmeAccountsRequest request)
        {
            return new ListAcmeAccountsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAcmeDomainValidations operation
        /// </summary>
        public IListAcmeDomainValidationsPaginator ListAcmeDomainValidations(ListAcmeDomainValidationsRequest request)
        {
            return new ListAcmeDomainValidationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAcmeEndpoints operation
        /// </summary>
        public IListAcmeEndpointsPaginator ListAcmeEndpoints(ListAcmeEndpointsRequest request)
        {
            return new ListAcmeEndpointsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAcmeExternalAccountBindings operation
        /// </summary>
        public IListAcmeExternalAccountBindingsPaginator ListAcmeExternalAccountBindings(ListAcmeExternalAccountBindingsRequest request)
        {
            return new ListAcmeExternalAccountBindingsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCertificateDomainValidations operation
        /// </summary>
        public IListCertificateDomainValidationsPaginator ListCertificateDomainValidations(ListCertificateDomainValidationsRequest request)
        {
            return new ListCertificateDomainValidationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListCertificates operation
        /// </summary>
        public IListCertificatesPaginator ListCertificates(ListCertificatesRequest request)
        {
            return new ListCertificatesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListInventoryFindings operation
        /// </summary>
        public IListInventoryFindingsPaginator ListInventoryFindings(ListInventoryFindingsRequest request)
        {
            return new ListInventoryFindingsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListInventoryRelatedResources operation
        /// </summary>
        public IListInventoryRelatedResourcesPaginator ListInventoryRelatedResources(ListInventoryRelatedResourcesRequest request)
        {
            return new ListInventoryRelatedResourcesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListInventoryUsages operation
        /// </summary>
        public IListInventoryUsagesPaginator ListInventoryUsages(ListInventoryUsagesRequest request)
        {
            return new ListInventoryUsagesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for SearchCertificates operation
        /// </summary>
        public ISearchCertificatesPaginator SearchCertificates(SearchCertificatesRequest request)
        {
            return new SearchCertificatesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for SearchInventory operation
        /// </summary>
        public ISearchInventoryPaginator SearchInventory(SearchInventoryRequest request)
        {
            return new SearchInventoryPaginator(this.client, request);
        }
    }
}
