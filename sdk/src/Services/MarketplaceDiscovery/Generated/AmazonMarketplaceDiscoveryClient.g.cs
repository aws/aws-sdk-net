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
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net;
using Amazon.MarketplaceDiscovery.Model;
using Amazon.MarketplaceDiscovery.Model.Internal.MarshallTransformations;
using Amazon.MarketplaceDiscovery.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.MarketplaceDiscovery
{
    /// <summary>
    /// <para>Implementation for accessing MarketplaceDiscovery</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// With the AWS Marketplace Discovery API (Discovery API), you have programmatic access
    /// to the AWS Marketplace catalog. You can search and browse listings, retrieve product
    /// details and fulfillment options, and access public and private offer pricing and terms.
    /// For more information, see <a href="https://docs.aws.amazon.com/marketplace/latest/developerguide/discovery-apis.html">Using
    /// the AWS Marketplace Discovery API</a> in the <i>AWS Marketplace Developer Guide</i>.
    /// </summary>
    public partial class AmazonMarketplaceDiscoveryClient : AmazonServiceClient, IAmazonMarketplaceDiscovery
    {
        private static IServiceMetadata serviceMetadata = new AmazonMarketplaceDiscoveryMetadata();
        private IMarketplaceDiscoveryPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IMarketplaceDiscoveryPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new MarketplaceDiscoveryPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        public AmazonMarketplaceDiscoveryClient() : base(new AmazonMarketplaceDiscoveryConfig()) { }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceDiscoveryClient(RegionEndpoint region) : base(new AmazonMarketplaceDiscoveryConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="config">The AmazonMarketplaceDiscoveryClient Configuration Object</param>
        public AmazonMarketplaceDiscoveryClient(AmazonMarketplaceDiscoveryConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonMarketplaceDiscoveryClient(AWSCredentials credentials)
            : this(credentials, new AmazonMarketplaceDiscoveryConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceDiscoveryClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonMarketplaceDiscoveryConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Credentials and an
        /// AmazonMarketplaceDiscoveryClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonMarketplaceDiscoveryClient Configuration Object</param>
        public AmazonMarketplaceDiscoveryClient(AWSCredentials credentials, AmazonMarketplaceDiscoveryConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonMarketplaceDiscoveryClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonMarketplaceDiscoveryConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceDiscoveryClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonMarketplaceDiscoveryConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonMarketplaceDiscoveryClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonMarketplaceDiscoveryClient Configuration Object</param>
        public AmazonMarketplaceDiscoveryClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonMarketplaceDiscoveryConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonMarketplaceDiscoveryClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonMarketplaceDiscoveryConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceDiscoveryClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonMarketplaceDiscoveryConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceDiscoveryClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonMarketplaceDiscoveryClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonMarketplaceDiscoveryClient Configuration Object</param>
        public AmazonMarketplaceDiscoveryClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonMarketplaceDiscoveryConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, clientConfig)
        {
        }

        /// <summary>
        /// Customizes the runtime pipeline.
        /// </summary>
        /// <param name="pipeline">Runtime pipeline for the current client.</param>
        protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
        {
            pipeline.RemoveHandler<Amazon.Runtime.Internal.EndpointResolver>();
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonMarketplaceDiscoveryEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonMarketplaceDiscoveryAuthSchemeHandler());
        }

        /// <summary>
        /// Capture metadata for the service.
        /// </summary>
        protected override IServiceMetadata ServiceMetadata
        {
            get
            {
                return serviceMetadata;
            }
        }

        /// <summary>
        /// Disposes the service client.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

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
        public virtual BatchGetOfferResponse BatchGetOffer(BatchGetOfferRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetOfferResponseUnmarshaller.Instance;

            return Invoke<BatchGetOfferResponse>(request, options);
        }
#else
        internal virtual BatchGetOfferResponse BatchGetOffer(BatchGetOfferRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetOfferResponseUnmarshaller.Instance;

            return Invoke<BatchGetOfferResponse>(request, options);
        }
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
        public virtual Task<BatchGetOfferResponse> BatchGetOfferAsync(BatchGetOfferRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetOfferResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetOfferResponse>(request, options, cancellationToken);
        }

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
        public virtual BatchGetProductResponse BatchGetProduct(BatchGetProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetProductResponseUnmarshaller.Instance;

            return Invoke<BatchGetProductResponse>(request, options);
        }
#else
        internal virtual BatchGetProductResponse BatchGetProduct(BatchGetProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetProductResponseUnmarshaller.Instance;

            return Invoke<BatchGetProductResponse>(request, options);
        }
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
        public virtual Task<BatchGetProductResponse> BatchGetProductAsync(BatchGetProductRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetProductResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetProductResponse>(request, options, cancellationToken);
        }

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
        public virtual GetListingResponse GetListing(GetListingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetListingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetListingResponseUnmarshaller.Instance;

            return Invoke<GetListingResponse>(request, options);
        }
#else
        internal virtual GetListingResponse GetListing(GetListingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetListingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetListingResponseUnmarshaller.Instance;

            return Invoke<GetListingResponse>(request, options);
        }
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
        public virtual Task<GetListingResponse> GetListingAsync(GetListingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetListingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetListingResponseUnmarshaller.Instance;

            return InvokeAsync<GetListingResponse>(request, options, cancellationToken);
        }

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
        public virtual GetOfferResponse GetOffer(GetOfferRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferResponseUnmarshaller.Instance;

            return Invoke<GetOfferResponse>(request, options);
        }
#else
        internal virtual GetOfferResponse GetOffer(GetOfferRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferResponseUnmarshaller.Instance;

            return Invoke<GetOfferResponse>(request, options);
        }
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
        public virtual Task<GetOfferResponse> GetOfferAsync(GetOfferRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferResponseUnmarshaller.Instance;

            return InvokeAsync<GetOfferResponse>(request, options, cancellationToken);
        }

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
        public virtual GetOfferSetResponse GetOfferSet(GetOfferSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferSetResponseUnmarshaller.Instance;

            return Invoke<GetOfferSetResponse>(request, options);
        }
#else
        internal virtual GetOfferSetResponse GetOfferSet(GetOfferSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferSetResponseUnmarshaller.Instance;

            return Invoke<GetOfferSetResponse>(request, options);
        }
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
        public virtual Task<GetOfferSetResponse> GetOfferSetAsync(GetOfferSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferSetResponseUnmarshaller.Instance;

            return InvokeAsync<GetOfferSetResponse>(request, options, cancellationToken);
        }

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
        public virtual GetOfferTermsResponse GetOfferTerms(GetOfferTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferTermsResponseUnmarshaller.Instance;

            return Invoke<GetOfferTermsResponse>(request, options);
        }
#else
        internal virtual GetOfferTermsResponse GetOfferTerms(GetOfferTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferTermsResponseUnmarshaller.Instance;

            return Invoke<GetOfferTermsResponse>(request, options);
        }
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
        public virtual Task<GetOfferTermsResponse> GetOfferTermsAsync(GetOfferTermsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOfferTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOfferTermsResponseUnmarshaller.Instance;

            return InvokeAsync<GetOfferTermsResponse>(request, options, cancellationToken);
        }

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
        public virtual GetPrincipalOfferResponse GetPrincipalOffer(GetPrincipalOfferRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrincipalOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrincipalOfferResponseUnmarshaller.Instance;

            return Invoke<GetPrincipalOfferResponse>(request, options);
        }
#else
        internal virtual GetPrincipalOfferResponse GetPrincipalOffer(GetPrincipalOfferRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrincipalOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrincipalOfferResponseUnmarshaller.Instance;

            return Invoke<GetPrincipalOfferResponse>(request, options);
        }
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
        public virtual Task<GetPrincipalOfferResponse> GetPrincipalOfferAsync(GetPrincipalOfferRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrincipalOfferRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrincipalOfferResponseUnmarshaller.Instance;

            return InvokeAsync<GetPrincipalOfferResponse>(request, options, cancellationToken);
        }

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
        public virtual GetPrincipalOfferTermsResponse GetPrincipalOfferTerms(GetPrincipalOfferTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrincipalOfferTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrincipalOfferTermsResponseUnmarshaller.Instance;

            return Invoke<GetPrincipalOfferTermsResponse>(request, options);
        }
#else
        internal virtual GetPrincipalOfferTermsResponse GetPrincipalOfferTerms(GetPrincipalOfferTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrincipalOfferTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrincipalOfferTermsResponseUnmarshaller.Instance;

            return Invoke<GetPrincipalOfferTermsResponse>(request, options);
        }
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
        public virtual Task<GetPrincipalOfferTermsResponse> GetPrincipalOfferTermsAsync(GetPrincipalOfferTermsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrincipalOfferTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrincipalOfferTermsResponseUnmarshaller.Instance;

            return InvokeAsync<GetPrincipalOfferTermsResponse>(request, options, cancellationToken);
        }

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
        public virtual GetProductResponse GetProduct(GetProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProductResponseUnmarshaller.Instance;

            return Invoke<GetProductResponse>(request, options);
        }
#else
        internal virtual GetProductResponse GetProduct(GetProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProductResponseUnmarshaller.Instance;

            return Invoke<GetProductResponse>(request, options);
        }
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
        public virtual Task<GetProductResponse> GetProductAsync(GetProductRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProductResponseUnmarshaller.Instance;

            return InvokeAsync<GetProductResponse>(request, options, cancellationToken);
        }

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
        public virtual ListFulfillmentOptionsResponse ListFulfillmentOptions(ListFulfillmentOptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFulfillmentOptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFulfillmentOptionsResponseUnmarshaller.Instance;

            return Invoke<ListFulfillmentOptionsResponse>(request, options);
        }
#else
        internal virtual ListFulfillmentOptionsResponse ListFulfillmentOptions(ListFulfillmentOptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFulfillmentOptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFulfillmentOptionsResponseUnmarshaller.Instance;

            return Invoke<ListFulfillmentOptionsResponse>(request, options);
        }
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
        public virtual Task<ListFulfillmentOptionsResponse> ListFulfillmentOptionsAsync(ListFulfillmentOptionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFulfillmentOptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFulfillmentOptionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListFulfillmentOptionsResponse>(request, options, cancellationToken);
        }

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
        public virtual ListListingAttributesResponse ListListingAttributes(ListListingAttributesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListListingAttributesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListListingAttributesResponseUnmarshaller.Instance;

            return Invoke<ListListingAttributesResponse>(request, options);
        }
#else
        internal virtual ListListingAttributesResponse ListListingAttributes(ListListingAttributesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListListingAttributesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListListingAttributesResponseUnmarshaller.Instance;

            return Invoke<ListListingAttributesResponse>(request, options);
        }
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
        public virtual Task<ListListingAttributesResponse> ListListingAttributesAsync(ListListingAttributesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListListingAttributesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListListingAttributesResponseUnmarshaller.Instance;

            return InvokeAsync<ListListingAttributesResponse>(request, options, cancellationToken);
        }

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
        public virtual ListPurchaseOptionsResponse ListPurchaseOptions(ListPurchaseOptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPurchaseOptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPurchaseOptionsResponseUnmarshaller.Instance;

            return Invoke<ListPurchaseOptionsResponse>(request, options);
        }
#else
        internal virtual ListPurchaseOptionsResponse ListPurchaseOptions(ListPurchaseOptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPurchaseOptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPurchaseOptionsResponseUnmarshaller.Instance;

            return Invoke<ListPurchaseOptionsResponse>(request, options);
        }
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
        public virtual Task<ListPurchaseOptionsResponse> ListPurchaseOptionsAsync(ListPurchaseOptionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPurchaseOptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPurchaseOptionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPurchaseOptionsResponse>(request, options, cancellationToken);
        }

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
        public virtual SearchFacetsResponse SearchFacets(SearchFacetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchFacetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchFacetsResponseUnmarshaller.Instance;

            return Invoke<SearchFacetsResponse>(request, options);
        }
#else
        internal virtual SearchFacetsResponse SearchFacets(SearchFacetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchFacetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchFacetsResponseUnmarshaller.Instance;

            return Invoke<SearchFacetsResponse>(request, options);
        }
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
        public virtual Task<SearchFacetsResponse> SearchFacetsAsync(SearchFacetsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchFacetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchFacetsResponseUnmarshaller.Instance;

            return InvokeAsync<SearchFacetsResponse>(request, options, cancellationToken);
        }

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
        public virtual SearchListingsResponse SearchListings(SearchListingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchListingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchListingsResponseUnmarshaller.Instance;

            return Invoke<SearchListingsResponse>(request, options);
        }
#else
        internal virtual SearchListingsResponse SearchListings(SearchListingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchListingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchListingsResponseUnmarshaller.Instance;

            return Invoke<SearchListingsResponse>(request, options);
        }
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
        public virtual Task<SearchListingsResponse> SearchListingsAsync(SearchListingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchListingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchListingsResponseUnmarshaller.Instance;

            return InvokeAsync<SearchListingsResponse>(request, options, cancellationToken);
        }

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        public Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request)
        {
            var parameters = new ServiceOperationEndpointParameters(request);
            return Config.DetermineServiceOperationEndpoint(parameters);
        }
    }
}
