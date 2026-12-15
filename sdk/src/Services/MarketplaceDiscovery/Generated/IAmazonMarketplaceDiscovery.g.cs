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
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Amazon.Runtime;
using Amazon.MarketplaceDiscovery.Model;

#pragma warning disable CS1570

namespace Amazon.MarketplaceDiscovery
{
    /// <summary>
    /// <para>Interface for accessing MarketplaceDiscovery</para>
    ///
    /// With the AWS Marketplace Discovery API (Discovery API), you have programmatic access
    /// to the AWS Marketplace catalog. You can search and browse listings, retrieve product
    /// details and fulfillment options, and access public and private offer pricing and terms.
    /// For more information, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-apis.html">Using
    /// the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer Guide</i>.
    /// </summary>
    public partial interface IAmazonMarketplaceDiscovery : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IMarketplaceDiscoveryPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple offers in one call. The operation returns partial results: the
        /// offers that were found are in <c>offers</c>, and failures for individual offer IDs
        /// are in <c>errors</c>. An empty <c>errors</c> list means that every requested offer
        /// was returned.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetOffer service method.</param>
        /// <returns>The response from the BatchGetOffer service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/BatchGetOffer">REST API Reference for BatchGetOffer Operation</seealso>
        BatchGetOfferResponse BatchGetOffer(BatchGetOfferRequest request);
#endif

        /// <summary>
        /// Retrieves multiple offers in one call. The operation returns partial results: the
        /// offers that were found are in <c>offers</c>, and failures for individual offer IDs
        /// are in <c>errors</c>. An empty <c>errors</c> list means that every requested offer
        /// was returned.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetOffer service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetOffer service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/BatchGetOffer">REST API Reference for BatchGetOffer Operation</seealso>
        Task<BatchGetOfferResponse> BatchGetOfferAsync(BatchGetOfferRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple products in one call. The operation returns partial results: the
        /// products that were found are in <c>products</c>, and failures for individual product
        /// IDs are in <c>errors</c>. An empty <c>errors</c> list means that every requested product
        /// was returned.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetProduct service method.</param>
        /// <returns>The response from the BatchGetProduct service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/BatchGetProduct">REST API Reference for BatchGetProduct Operation</seealso>
        BatchGetProductResponse BatchGetProduct(BatchGetProductRequest request);
#endif

        /// <summary>
        /// Retrieves multiple products in one call. The operation returns partial results: the
        /// products that were found are in <c>products</c>, and failures for individual product
        /// IDs are in <c>errors</c>. An empty <c>errors</c> list means that every requested product
        /// was returned.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetProduct service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetProduct service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/BatchGetProduct">REST API Reference for BatchGetProduct Operation</seealso>
        Task<BatchGetProductResponse> BatchGetProductAsync(BatchGetProductRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about a listing, such as descriptions, badges, categories, pricing
        /// model summaries, reviews, and associated products and offers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetListing service method.</param>
        /// <returns>The response from the GetListing service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetListing">REST API Reference for GetListing Operation</seealso>
        GetListingResponse GetListing(GetListingRequest request);
#endif

        /// <summary>
        /// Provides details about a listing, such as descriptions, badges, categories, pricing
        /// model summaries, reviews, and associated products and offers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetListing service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetListing service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetListing">REST API Reference for GetListing Operation</seealso>
        Task<GetListingResponse> GetListingAsync(GetListingRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about an offer, such as the pricing model, seller of record, availability
        /// dates, badges, and associated products.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOffer service method.</param>
        /// <returns>The response from the GetOffer service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetOffer">REST API Reference for GetOffer Operation</seealso>
        GetOfferResponse GetOffer(GetOfferRequest request);
#endif

        /// <summary>
        /// Provides details about an offer, such as the pricing model, seller of record, availability
        /// dates, badges, and associated products.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOffer service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOffer service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetOffer">REST API Reference for GetOffer Operation</seealso>
        Task<GetOfferResponse> GetOfferAsync(GetOfferRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about an offer set, which is a bundle of offers across multiple products.
        /// Includes the seller, availability dates, buyer notes, and associated product-offer
        /// pairs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOfferSet service method.</param>
        /// <returns>The response from the GetOfferSet service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetOfferSet">REST API Reference for GetOfferSet Operation</seealso>
        GetOfferSetResponse GetOfferSet(GetOfferSetRequest request);
#endif

        /// <summary>
        /// Provides details about an offer set, which is a bundle of offers across multiple products.
        /// Includes the seller, availability dates, buyer notes, and associated product-offer
        /// pairs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOfferSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOfferSet service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetOfferSet">REST API Reference for GetOfferSet Operation</seealso>
        Task<GetOfferSetResponse> GetOfferSetAsync(GetOfferSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the terms attached to an offer, such as pricing terms (usage-based, contract,
        /// Bring Your Own License (BYOL), free trial), legal terms, payment schedules, validity
        /// terms, support terms, and renewal terms. The operation returns results in pages. Use
        /// <c>nextToken</c> to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOfferTerms service method.</param>
        /// <returns>The response from the GetOfferTerms service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetOfferTerms">REST API Reference for GetOfferTerms Operation</seealso>
        GetOfferTermsResponse GetOfferTerms(GetOfferTermsRequest request);
#endif

        /// <summary>
        /// Retrieves the terms attached to an offer, such as pricing terms (usage-based, contract,
        /// Bring Your Own License (BYOL), free trial), legal terms, payment schedules, validity
        /// terms, support terms, and renewal terms. The operation returns results in pages. Use
        /// <c>nextToken</c> to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOfferTerms service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOfferTerms service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetOfferTerms">REST API Reference for GetOfferTerms Operation</seealso>
        Task<GetOfferTermsResponse> GetOfferTermsAsync(GetOfferTermsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about a principal offer, such as the seller of record, availability
        /// dates, and badges.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrincipalOffer service method.</param>
        /// <returns>The response from the GetPrincipalOffer service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetPrincipalOffer">REST API Reference for GetPrincipalOffer Operation</seealso>
        GetPrincipalOfferResponse GetPrincipalOffer(GetPrincipalOfferRequest request);
#endif

        /// <summary>
        /// Provides details about a principal offer, such as the seller of record, availability
        /// dates, and badges.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrincipalOffer service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPrincipalOffer service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetPrincipalOffer">REST API Reference for GetPrincipalOffer Operation</seealso>
        Task<GetPrincipalOfferResponse> GetPrincipalOfferAsync(GetPrincipalOfferRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the terms attached to a principal offer, such as discount pricing terms,
        /// validity terms, and legal terms. The operation returns results in pages. Use <c>nextToken</c>
        /// to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrincipalOfferTerms service method.</param>
        /// <returns>The response from the GetPrincipalOfferTerms service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetPrincipalOfferTerms">REST API Reference for GetPrincipalOfferTerms Operation</seealso>
        GetPrincipalOfferTermsResponse GetPrincipalOfferTerms(GetPrincipalOfferTermsRequest request);
#endif

        /// <summary>
        /// Retrieves the terms attached to a principal offer, such as discount pricing terms,
        /// validity terms, and legal terms. The operation returns results in pages. Use <c>nextToken</c>
        /// to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrincipalOfferTerms service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPrincipalOfferTerms service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetPrincipalOfferTerms">REST API Reference for GetPrincipalOfferTerms Operation</seealso>
        Task<GetPrincipalOfferTermsResponse> GetPrincipalOfferTermsAsync(GetPrincipalOfferTermsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about a product, such as descriptions, highlights, categories, fulfillment
        /// option summaries, promotional media, and seller engagement options.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProduct service method.</param>
        /// <returns>The response from the GetProduct service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetProduct">REST API Reference for GetProduct Operation</seealso>
        GetProductResponse GetProduct(GetProductRequest request);
#endif

        /// <summary>
        /// Provides details about a product, such as descriptions, highlights, categories, fulfillment
        /// option summaries, promotional media, and seller engagement options.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProduct service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProduct service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/GetProduct">REST API Reference for GetProduct Operation</seealso>
        Task<GetProductResponse> GetProductAsync(GetProductRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the fulfillment options available for a product, including deployment details
        /// such as version information, operating systems, usage instructions, and release notes.
        /// The operation returns results in pages. Use <c>nextToken</c> to retrieve the next
        /// page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFulfillmentOptions service method.</param>
        /// <returns>The response from the ListFulfillmentOptions service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/ListFulfillmentOptions">REST API Reference for ListFulfillmentOptions Operation</seealso>
        ListFulfillmentOptionsResponse ListFulfillmentOptions(ListFulfillmentOptionsRequest request);
#endif

        /// <summary>
        /// Retrieves the fulfillment options available for a product, including deployment details
        /// such as version information, operating systems, usage instructions, and release notes.
        /// The operation returns results in pages. Use <c>nextToken</c> to retrieve the next
        /// page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFulfillmentOptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFulfillmentOptions service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/ListFulfillmentOptions">REST API Reference for ListFulfillmentOptions Operation</seealso>
        Task<ListFulfillmentOptionsResponse> ListFulfillmentOptionsAsync(ListFulfillmentOptionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the requested attributes for a listing, including case studies and trust
        /// center information. The operation returns results in pages. Use <c>nextToken</c> to
        /// retrieve the next page.
        /// 
        ///  <important> 
        /// <para>
        ///  <b>Do not depend on the order of attribute types in the response.</b> The order does
        /// not follow the order of the values in <c>attributeTypes</c>. The service does not
        /// guarantee any order between attribute types, and the order can change without notice.
        /// You should identify each entry by the attribute type it contains instead of relying
        /// on its position in the list.
        /// </para>
        ///  </important>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListListingAttributes service method.</param>
        /// <returns>The response from the ListListingAttributes service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/ListListingAttributes">REST API Reference for ListListingAttributes Operation</seealso>
        ListListingAttributesResponse ListListingAttributes(ListListingAttributesRequest request);
#endif

        /// <summary>
        /// Retrieves the requested attributes for a listing, including case studies and trust
        /// center information. The operation returns results in pages. Use <c>nextToken</c> to
        /// retrieve the next page.
        /// 
        ///  <important> 
        /// <para>
        ///  <b>Do not depend on the order of attribute types in the response.</b> The order does
        /// not follow the order of the values in <c>attributeTypes</c>. The service does not
        /// guarantee any order between attribute types, and the order can change without notice.
        /// You should identify each entry by the attribute type it contains instead of relying
        /// on its position in the list.
        /// </para>
        ///  </important>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListListingAttributes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListListingAttributes service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist. Verify that the identifier is correct.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/ListListingAttributes">REST API Reference for ListListingAttributes Operation</seealso>
        Task<ListListingAttributesResponse> ListListingAttributesAsync(ListListingAttributesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the purchase options (offers, offer sets, and principal offers) available
        /// to you. You can filter results by product, seller, purchase option type, visibility
        /// scope, and availability status. The operation returns results in pages. Use <c>nextToken</c>
        /// to retrieve the next page.
        /// 
        ///  <note> 
        /// <para>
        /// You must include at least one of the following filters in the request: a <c>PRODUCT_ID</c>
        /// filter to specify the product for which to retrieve purchase options, or a <c>VISIBILITY_SCOPE</c>
        /// filter to retrieve purchase options by visibility.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPurchaseOptions service method.</param>
        /// <returns>The response from the ListPurchaseOptions service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/ListPurchaseOptions">REST API Reference for ListPurchaseOptions Operation</seealso>
        ListPurchaseOptionsResponse ListPurchaseOptions(ListPurchaseOptionsRequest request);
#endif

        /// <summary>
        /// Retrieves the purchase options (offers, offer sets, and principal offers) available
        /// to you. You can filter results by product, seller, purchase option type, visibility
        /// scope, and availability status. The operation returns results in pages. Use <c>nextToken</c>
        /// to retrieve the next page.
        /// 
        ///  <note> 
        /// <para>
        /// You must include at least one of the following filters in the request: a <c>PRODUCT_ID</c>
        /// filter to specify the product for which to retrieve purchase options, or a <c>VISIBILITY_SCOPE</c>
        /// filter to retrieve purchase options by visibility.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPurchaseOptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPurchaseOptions service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/ListPurchaseOptions">REST API Reference for ListPurchaseOptions Operation</seealso>
        Task<ListPurchaseOptionsResponse> ListPurchaseOptionsAsync(ListPurchaseOptionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the available facet values for filtering listings, such as categories, pricing
        /// models, fulfillment option types, publishers, and customer ratings. Each facet value
        /// includes a count of matching listings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchFacets service method.</param>
        /// <returns>The response from the SearchFacets service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/SearchFacets">REST API Reference for SearchFacets Operation</seealso>
        SearchFacetsResponse SearchFacets(SearchFacetsRequest request);
#endif

        /// <summary>
        /// Retrieves the available facet values for filtering listings, such as categories, pricing
        /// models, fulfillment option types, publishers, and customer ratings. Each facet value
        /// includes a count of matching listings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchFacets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchFacets service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/SearchFacets">REST API Reference for SearchFacets Operation</seealso>
        Task<SearchFacetsResponse> SearchFacetsAsync(SearchFacetsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Searches for listings that match your search criteria and filters. You can search
        /// by keyword, filter by category, pricing model, fulfillment type, and other attributes,
        /// and sort results by relevance or customer rating. The operation returns results in
        /// pages. Use <c>nextToken</c> to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchListings service method.</param>
        /// <returns>The response from the SearchListings service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/SearchListings">REST API Reference for SearchListings Operation</seealso>
        SearchListingsResponse SearchListings(SearchListingsRequest request);
#endif

        /// <summary>
        /// Searches for listings that match your search criteria and filters. You can search
        /// by keyword, filter by category, pricing model, fulfillment type, and other attributes,
        /// and sort results by relevance or customer rating. The operation returns results in
        /// pages. Use <c>nextToken</c> to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchListings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchListings service method, as returned by MarketplaceDiscovery.</returns>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. For the permissions that
        /// each operation requires, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-api-access-control.html">Access
        /// control for the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer
        /// Guide</i>.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.InternalServerException">
        /// Unexpected error during processing of the request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ThrottlingException">
        /// The request was denied due to request throttling. Reduce the frequency of your requests
        /// and retry.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceDiscovery.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service. Check the <c>reason</c>
        /// field for the constraint that failed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-discovery-2026-02-05/SearchListings">REST API Reference for SearchListings Operation</seealso>
        Task<SearchListingsResponse> SearchListingsAsync(SearchListingsRequest request, CancellationToken cancellationToken = default(CancellationToken));

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request);

#if NET8_0_OR_GREATER
        // Warning CA1033 is issued when the child types can not call the method defined in parent types.
        // In this use case the intended caller is only meant to be the interface as a factory
        // method to create the child types. Given the SDK use case the warning can be ignored.
#pragma warning disable CA1033
        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonMarketplaceDiscoveryConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonMarketplaceDiscoveryConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonMarketplaceDiscoveryConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonMarketplaceDiscoveryConfig to create AmazonMarketplaceDiscoveryClient");
            }

            return awsCredentials == null ?
                    new AmazonMarketplaceDiscoveryClient(serviceClientConfig) :
                    new AmazonMarketplaceDiscoveryClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
