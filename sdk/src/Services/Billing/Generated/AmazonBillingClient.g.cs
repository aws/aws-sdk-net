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
using Amazon.Billing.Model;
using Amazon.Billing.Model.Internal.MarshallTransformations;
using Amazon.Billing.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Billing
{
    /// <summary>
    /// <para>Implementation for accessing Billing</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// You can use the Billing API to programatically list the billing views available to
    /// you for a given time period. A billing view represents a set of billing data. 
    /// 
    ///  
    /// <para>
    /// The Billing API provides the following endpoint:
    /// </para>
    ///  
    /// <para>
    ///  <c>https://billing.us-east-1.api.aws</c> 
    /// </para>
    /// </summary>
    public partial class AmazonBillingClient : AmazonServiceClient, IAmazonBilling
    {
        private static IServiceMetadata serviceMetadata = new AmazonBillingMetadata();
        private IBillingPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IBillingPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new BillingPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonBillingClient with the credentials loaded from the application's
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
        public AmazonBillingClient() : base(new AmazonBillingConfig()) { }

        /// <summary>
        /// Constructs AmazonBillingClient with the credentials loaded from the application's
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
        public AmazonBillingClient(RegionEndpoint region) : base(new AmazonBillingConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonBillingClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonBillingClient Configuration Object</param>
        public AmazonBillingClient(AmazonBillingConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonBillingClient(AWSCredentials credentials)
            : this(credentials, new AmazonBillingConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonBillingClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonBillingConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Credentials and an
        /// AmazonBillingClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonBillingClient Configuration Object</param>
        public AmazonBillingClient(AWSCredentials credentials, AmazonBillingConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonBillingClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonBillingConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonBillingClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonBillingConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonBillingClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonBillingClient Configuration Object</param>
        public AmazonBillingClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonBillingConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonBillingClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonBillingConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonBillingClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonBillingConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonBillingClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonBillingClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonBillingClient Configuration Object</param>
        public AmazonBillingClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonBillingConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonBillingEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonBillingAuthSchemeHandler());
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
        /// Private Pricing contracts let eligible payer accounts manage private pricing agreements
        /// with Amazon Web Services. This operation associates a private pricing contract with
        /// the caller's Amazon Web Services account. The caller must be a payer (management)
        /// account listed on the contract. This operation is idempotent, so retrying a request
        /// that already succeeded is safe.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateContract service method.</param>
        /// <returns>The response from the AssociateContract service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/AssociateContract">REST API Reference for AssociateContract Operation</seealso>
        public virtual AssociateContractResponse AssociateContract(AssociateContractRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateContractRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateContractResponseUnmarshaller.Instance;

            return Invoke<AssociateContractResponse>(request, options);
        }
#else
        internal virtual AssociateContractResponse AssociateContract(AssociateContractRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateContractRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateContractResponseUnmarshaller.Instance;

            return Invoke<AssociateContractResponse>(request, options);
        }
#endif

        /// <summary>
        /// Private Pricing contracts let eligible payer accounts manage private pricing agreements
        /// with Amazon Web Services. This operation associates a private pricing contract with
        /// the caller's Amazon Web Services account. The caller must be a payer (management)
        /// account listed on the contract. This operation is idempotent, so retrying a request
        /// that already succeeded is safe.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateContract service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateContract service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/AssociateContract">REST API Reference for AssociateContract Operation</seealso>
        public virtual Task<AssociateContractResponse> AssociateContractAsync(AssociateContractRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateContractRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateContractResponseUnmarshaller.Instance;

            return InvokeAsync<AssociateContractResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Associates one or more source billing views with an existing billing view. This allows
        /// creating aggregate billing views that combine data from multiple sources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateSourceViews service method.</param>
        /// <returns>The response from the AssociateSourceViews service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/AssociateSourceViews">REST API Reference for AssociateSourceViews Operation</seealso>
        public virtual AssociateSourceViewsResponse AssociateSourceViews(AssociateSourceViewsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateSourceViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateSourceViewsResponseUnmarshaller.Instance;

            return Invoke<AssociateSourceViewsResponse>(request, options);
        }
#else
        internal virtual AssociateSourceViewsResponse AssociateSourceViews(AssociateSourceViewsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateSourceViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateSourceViewsResponseUnmarshaller.Instance;

            return Invoke<AssociateSourceViewsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates one or more source billing views with an existing billing view. This allows
        /// creating aggregate billing views that combine data from multiple sources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateSourceViews service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateSourceViews service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/AssociateSourceViews">REST API Reference for AssociateSourceViews Operation</seealso>
        public virtual Task<AssociateSourceViewsResponse> AssociateSourceViewsAsync(AssociateSourceViewsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateSourceViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateSourceViewsResponseUnmarshaller.Instance;

            return InvokeAsync<AssociateSourceViewsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a contractual investment attestation. This operation is idempotent, so retrying
        /// is safe. You can cancel an attestation only while it is still pending (its <c>isCancellable</c>
        /// value is <c>true</c>).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelContractualInvestmentAttestation service method.</param>
        /// <returns>The response from the CancelContractualInvestmentAttestation service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/CancelContractualInvestmentAttestation">REST API Reference for CancelContractualInvestmentAttestation Operation</seealso>
        public virtual CancelContractualInvestmentAttestationResponse CancelContractualInvestmentAttestation(CancelContractualInvestmentAttestationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelContractualInvestmentAttestationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelContractualInvestmentAttestationResponseUnmarshaller.Instance;

            return Invoke<CancelContractualInvestmentAttestationResponse>(request, options);
        }
#else
        internal virtual CancelContractualInvestmentAttestationResponse CancelContractualInvestmentAttestation(CancelContractualInvestmentAttestationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelContractualInvestmentAttestationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelContractualInvestmentAttestationResponseUnmarshaller.Instance;

            return Invoke<CancelContractualInvestmentAttestationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Cancels a contractual investment attestation. This operation is idempotent, so retrying
        /// is safe. You can cancel an attestation only while it is still pending (its <c>isCancellable</c>
        /// value is <c>true</c>).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelContractualInvestmentAttestation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelContractualInvestmentAttestation service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/CancelContractualInvestmentAttestation">REST API Reference for CancelContractualInvestmentAttestation Operation</seealso>
        public virtual Task<CancelContractualInvestmentAttestationResponse> CancelContractualInvestmentAttestationAsync(CancelContractualInvestmentAttestationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelContractualInvestmentAttestationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelContractualInvestmentAttestationResponseUnmarshaller.Instance;

            return InvokeAsync<CancelContractualInvestmentAttestationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a billing view with the specified billing view attributes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateBillingView service method.</param>
        /// <returns>The response from the CreateBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/CreateBillingView">REST API Reference for CreateBillingView Operation</seealso>
        public virtual CreateBillingViewResponse CreateBillingView(CreateBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateBillingViewResponseUnmarshaller.Instance;

            return Invoke<CreateBillingViewResponse>(request, options);
        }
#else
        internal virtual CreateBillingViewResponse CreateBillingView(CreateBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateBillingViewResponseUnmarshaller.Instance;

            return Invoke<CreateBillingViewResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a billing view with the specified billing view attributes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateBillingView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/CreateBillingView">REST API Reference for CreateBillingView Operation</seealso>
        public virtual Task<CreateBillingViewResponse> CreateBillingViewAsync(CreateBillingViewRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateBillingViewResponseUnmarshaller.Instance;

            return InvokeAsync<CreateBillingViewResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an attestation that claims an investment award for a completed milestone or
        /// outcome within a private pricing contract. Supply a <c>clientToken</c> to make the
        /// request idempotent so a safe retry does not create a duplicate attestation. This operation
        /// starts an asynchronous review and returns an <c>attestationId</c> while the attestation
        /// is pending.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateContractualInvestmentAttestation service method.</param>
        /// <returns>The response from the CreateContractualInvestmentAttestation service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/CreateContractualInvestmentAttestation">REST API Reference for CreateContractualInvestmentAttestation Operation</seealso>
        public virtual CreateContractualInvestmentAttestationResponse CreateContractualInvestmentAttestation(CreateContractualInvestmentAttestationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateContractualInvestmentAttestationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateContractualInvestmentAttestationResponseUnmarshaller.Instance;

            return Invoke<CreateContractualInvestmentAttestationResponse>(request, options);
        }
#else
        internal virtual CreateContractualInvestmentAttestationResponse CreateContractualInvestmentAttestation(CreateContractualInvestmentAttestationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateContractualInvestmentAttestationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateContractualInvestmentAttestationResponseUnmarshaller.Instance;

            return Invoke<CreateContractualInvestmentAttestationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an attestation that claims an investment award for a completed milestone or
        /// outcome within a private pricing contract. Supply a <c>clientToken</c> to make the
        /// request idempotent so a safe retry does not create a duplicate attestation. This operation
        /// starts an asynchronous review and returns an <c>attestationId</c> while the attestation
        /// is pending.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateContractualInvestmentAttestation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateContractualInvestmentAttestation service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/CreateContractualInvestmentAttestation">REST API Reference for CreateContractualInvestmentAttestation Operation</seealso>
        public virtual Task<CreateContractualInvestmentAttestationResponse> CreateContractualInvestmentAttestationAsync(CreateContractualInvestmentAttestationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateContractualInvestmentAttestationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateContractualInvestmentAttestationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateContractualInvestmentAttestationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteBillingView service method.</param>
        /// <returns>The response from the DeleteBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/DeleteBillingView">REST API Reference for DeleteBillingView Operation</seealso>
        public virtual DeleteBillingViewResponse DeleteBillingView(DeleteBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBillingViewResponseUnmarshaller.Instance;

            return Invoke<DeleteBillingViewResponse>(request, options);
        }
#else
        internal virtual DeleteBillingViewResponse DeleteBillingView(DeleteBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBillingViewResponseUnmarshaller.Instance;

            return Invoke<DeleteBillingViewResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteBillingView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/DeleteBillingView">REST API Reference for DeleteBillingView Operation</seealso>
        public virtual Task<DeleteBillingViewResponse> DeleteBillingViewAsync(DeleteBillingViewRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBillingViewResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteBillingViewResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the association between a private pricing contract and your Amazon Web Services
        /// account. The account must have been associated with the contract previously. This
        /// operation is idempotent, so retrying is safe.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateContract service method.</param>
        /// <returns>The response from the DisassociateContract service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/DisassociateContract">REST API Reference for DisassociateContract Operation</seealso>
        public virtual DisassociateContractResponse DisassociateContract(DisassociateContractRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateContractRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateContractResponseUnmarshaller.Instance;

            return Invoke<DisassociateContractResponse>(request, options);
        }
#else
        internal virtual DisassociateContractResponse DisassociateContract(DisassociateContractRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateContractRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateContractResponseUnmarshaller.Instance;

            return Invoke<DisassociateContractResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes the association between a private pricing contract and your Amazon Web Services
        /// account. The account must have been associated with the contract previously. This
        /// operation is idempotent, so retrying is safe.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateContract service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateContract service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/DisassociateContract">REST API Reference for DisassociateContract Operation</seealso>
        public virtual Task<DisassociateContractResponse> DisassociateContractAsync(DisassociateContractRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateContractRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateContractResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateContractResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the association between one or more source billing views and an existing
        /// billing view. This allows modifying the composition of aggregate billing views.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateSourceViews service method.</param>
        /// <returns>The response from the DisassociateSourceViews service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/DisassociateSourceViews">REST API Reference for DisassociateSourceViews Operation</seealso>
        public virtual DisassociateSourceViewsResponse DisassociateSourceViews(DisassociateSourceViewsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateSourceViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateSourceViewsResponseUnmarshaller.Instance;

            return Invoke<DisassociateSourceViewsResponse>(request, options);
        }
#else
        internal virtual DisassociateSourceViewsResponse DisassociateSourceViews(DisassociateSourceViewsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateSourceViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateSourceViewsResponseUnmarshaller.Instance;

            return Invoke<DisassociateSourceViewsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes the association between one or more source billing views and an existing
        /// billing view. This allows modifying the composition of aggregate billing views.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateSourceViews service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateSourceViews service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/DisassociateSourceViews">REST API Reference for DisassociateSourceViews Operation</seealso>
        public virtual Task<DisassociateSourceViewsResponse> DisassociateSourceViewsAsync(DisassociateSourceViewsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateSourceViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateSourceViewsResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateSourceViewsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves billing preferences for the specified feature. Each feature controls a distinct
        /// billing capability: which accounts can share Reserved Instances or credits, whether
        /// billing alerts are enabled, the historical record of sharing changes, per-credit options,
        /// and which accounts an individual Reserved Instance or Savings Plan is shared with.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingPreferences service method.</param>
        /// <returns>The response from the GetBillingPreferences service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetBillingPreferences">REST API Reference for GetBillingPreferences Operation</seealso>
        public virtual GetBillingPreferencesResponse GetBillingPreferences(GetBillingPreferencesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingPreferencesResponseUnmarshaller.Instance;

            return Invoke<GetBillingPreferencesResponse>(request, options);
        }
#else
        internal virtual GetBillingPreferencesResponse GetBillingPreferences(GetBillingPreferencesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingPreferencesResponseUnmarshaller.Instance;

            return Invoke<GetBillingPreferencesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves billing preferences for the specified feature. Each feature controls a distinct
        /// billing capability: which accounts can share Reserved Instances or credits, whether
        /// billing alerts are enabled, the historical record of sharing changes, per-credit options,
        /// and which accounts an individual Reserved Instance or Savings Plan is shared with.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingPreferences service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetBillingPreferences service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetBillingPreferences">REST API Reference for GetBillingPreferences Operation</seealso>
        public virtual Task<GetBillingPreferencesResponse> GetBillingPreferencesAsync(GetBillingPreferencesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingPreferencesResponseUnmarshaller.Instance;

            return InvokeAsync<GetBillingPreferencesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the metadata associated to the specified billing view ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingView service method.</param>
        /// <returns>The response from the GetBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetBillingView">REST API Reference for GetBillingView Operation</seealso>
        public virtual GetBillingViewResponse GetBillingView(GetBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingViewResponseUnmarshaller.Instance;

            return Invoke<GetBillingViewResponse>(request, options);
        }
#else
        internal virtual GetBillingViewResponse GetBillingView(GetBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingViewResponseUnmarshaller.Instance;

            return Invoke<GetBillingViewResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the metadata associated to the specified billing view ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetBillingView">REST API Reference for GetBillingView Operation</seealso>
        public virtual Task<GetBillingViewResponse> GetBillingViewAsync(GetBillingViewRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingViewResponseUnmarshaller.Instance;

            return InvokeAsync<GetBillingViewResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns information about a specific private pricing contract, including its term
        /// (duration), eligible payer accounts, investment accounts, and legal entities. This
        /// operation is read-only.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetContractInformation service method.</param>
        /// <returns>The response from the GetContractInformation service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetContractInformation">REST API Reference for GetContractInformation Operation</seealso>
        public virtual GetContractInformationResponse GetContractInformation(GetContractInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetContractInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetContractInformationResponseUnmarshaller.Instance;

            return Invoke<GetContractInformationResponse>(request, options);
        }
#else
        internal virtual GetContractInformationResponse GetContractInformation(GetContractInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetContractInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetContractInformationResponseUnmarshaller.Instance;

            return Invoke<GetContractInformationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns information about a specific private pricing contract, including its term
        /// (duration), eligible payer accounts, investment accounts, and legal entities. This
        /// operation is read-only.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetContractInformation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetContractInformation service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetContractInformation">REST API Reference for GetContractInformation Operation</seealso>
        public virtual Task<GetContractInformationResponse> GetContractInformationAsync(GetContractInformationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetContractInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetContractInformationResponseUnmarshaller.Instance;

            return InvokeAsync<GetContractInformationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the per-billing-month allocation history for credits applied to an Amazon
        /// Web Services account's bills. Traverses the consolidated billing family to capture
        /// cross-account credit applications. Supports pagination and optional filtering to a
        /// single credit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCreditAllocationHistory service method.</param>
        /// <returns>The response from the GetCreditAllocationHistory service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetCreditAllocationHistory">REST API Reference for GetCreditAllocationHistory Operation</seealso>
        public virtual GetCreditAllocationHistoryResponse GetCreditAllocationHistory(GetCreditAllocationHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCreditAllocationHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCreditAllocationHistoryResponseUnmarshaller.Instance;

            return Invoke<GetCreditAllocationHistoryResponse>(request, options);
        }
#else
        internal virtual GetCreditAllocationHistoryResponse GetCreditAllocationHistory(GetCreditAllocationHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCreditAllocationHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCreditAllocationHistoryResponseUnmarshaller.Instance;

            return Invoke<GetCreditAllocationHistoryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the per-billing-month allocation history for credits applied to an Amazon
        /// Web Services account's bills. Traverses the consolidated billing family to capture
        /// cross-account credit applications. Supports pagination and optional filtering to a
        /// single credit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCreditAllocationHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCreditAllocationHistory service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetCreditAllocationHistory">REST API Reference for GetCreditAllocationHistory Operation</seealso>
        public virtual Task<GetCreditAllocationHistoryResponse> GetCreditAllocationHistoryAsync(GetCreditAllocationHistoryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCreditAllocationHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCreditAllocationHistoryResponseUnmarshaller.Instance;

            return InvokeAsync<GetCreditAllocationHistoryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the list of Amazon Web Services account credits for the specified account.
        /// Each credit includes its identifier, type, monetary amounts, applicable products,
        /// expiration, sharing configuration, and current enabled status.
        /// 
        ///  
        /// <para>
        /// When the caller is the management account of a consolidated billing family and <c>payerAccountFlag</c>
        /// is <c>true</c>, the response aggregates credits across the entire family. Otherwise,
        /// the response includes only credits owned by the account specified in <c>accountId</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredits service method.</param>
        /// <returns>The response from the GetCredits service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetCredits">REST API Reference for GetCredits Operation</seealso>
        public virtual GetCreditsResponse GetCredits(GetCreditsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCreditsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCreditsResponseUnmarshaller.Instance;

            return Invoke<GetCreditsResponse>(request, options);
        }
#else
        internal virtual GetCreditsResponse GetCredits(GetCreditsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCreditsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCreditsResponseUnmarshaller.Instance;

            return Invoke<GetCreditsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the list of Amazon Web Services account credits for the specified account.
        /// Each credit includes its identifier, type, monetary amounts, applicable products,
        /// expiration, sharing configuration, and current enabled status.
        /// 
        ///  
        /// <para>
        /// When the caller is the management account of a consolidated billing family and <c>payerAccountFlag</c>
        /// is <c>true</c>, the response aggregates credits across the entire family. Otherwise,
        /// the response includes only credits owned by the account specified in <c>accountId</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredits service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCredits service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetCredits">REST API Reference for GetCredits Operation</seealso>
        public virtual Task<GetCreditsResponse> GetCreditsAsync(GetCreditsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCreditsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCreditsResponseUnmarshaller.Instance;

            return InvokeAsync<GetCreditsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a summary of Enterprise Support data aggregated across all accounts in the
        /// Enterprise Support profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnterpriseSupportChargeSummary service method.</param>
        /// <returns>The response from the GetEnterpriseSupportChargeSummary service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetEnterpriseSupportChargeSummary">REST API Reference for GetEnterpriseSupportChargeSummary Operation</seealso>
        public virtual GetEnterpriseSupportChargeSummaryResponse GetEnterpriseSupportChargeSummary(GetEnterpriseSupportChargeSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnterpriseSupportChargeSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnterpriseSupportChargeSummaryResponseUnmarshaller.Instance;

            return Invoke<GetEnterpriseSupportChargeSummaryResponse>(request, options);
        }
#else
        internal virtual GetEnterpriseSupportChargeSummaryResponse GetEnterpriseSupportChargeSummary(GetEnterpriseSupportChargeSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnterpriseSupportChargeSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnterpriseSupportChargeSummaryResponseUnmarshaller.Instance;

            return Invoke<GetEnterpriseSupportChargeSummaryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a summary of Enterprise Support data aggregated across all accounts in the
        /// Enterprise Support profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnterpriseSupportChargeSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnterpriseSupportChargeSummary service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetEnterpriseSupportChargeSummary">REST API Reference for GetEnterpriseSupportChargeSummary Operation</seealso>
        public virtual Task<GetEnterpriseSupportChargeSummaryResponse> GetEnterpriseSupportChargeSummaryAsync(GetEnterpriseSupportChargeSummaryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnterpriseSupportChargeSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnterpriseSupportChargeSummaryResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnterpriseSupportChargeSummaryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns Enterprise Support contract details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnterpriseSupportContractDetails service method.</param>
        /// <returns>The response from the GetEnterpriseSupportContractDetails service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetEnterpriseSupportContractDetails">REST API Reference for GetEnterpriseSupportContractDetails Operation</seealso>
        public virtual GetEnterpriseSupportContractDetailsResponse GetEnterpriseSupportContractDetails(GetEnterpriseSupportContractDetailsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnterpriseSupportContractDetailsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnterpriseSupportContractDetailsResponseUnmarshaller.Instance;

            return Invoke<GetEnterpriseSupportContractDetailsResponse>(request, options);
        }
#else
        internal virtual GetEnterpriseSupportContractDetailsResponse GetEnterpriseSupportContractDetails(GetEnterpriseSupportContractDetailsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnterpriseSupportContractDetailsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnterpriseSupportContractDetailsResponseUnmarshaller.Instance;

            return Invoke<GetEnterpriseSupportContractDetailsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns Enterprise Support contract details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnterpriseSupportContractDetails service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnterpriseSupportContractDetails service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetEnterpriseSupportContractDetails">REST API Reference for GetEnterpriseSupportContractDetails Operation</seealso>
        public virtual Task<GetEnterpriseSupportContractDetailsResponse> GetEnterpriseSupportContractDetailsAsync(GetEnterpriseSupportContractDetailsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnterpriseSupportContractDetailsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnterpriseSupportContractDetailsResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnterpriseSupportContractDetailsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the resource-based policy document attached to the resource in <c>JSON</c>
        /// format.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        public virtual GetResourcePolicyResponse GetResourcePolicy(GetResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<GetResourcePolicyResponse>(request, options);
        }
#else
        internal virtual GetResourcePolicyResponse GetResourcePolicy(GetResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<GetResourcePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the resource-based policy document attached to the resource in <c>JSON</c>
        /// format.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        public virtual Task<GetResourcePolicyResponse> GetResourcePolicyAsync(GetResourcePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourcePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the segments of a billing view over a given time period. Each segment identifies
        /// the billing domain (<c>PRO_FORMA</c> or <c>BILLABLE</c>) and the account relationships
        /// that apply during its time range.
        /// 
        ///  
        /// <para>
        /// If you don't provide an <c>arn</c>, the response includes segments for the caller's
        /// <c>PRIMARY</c> billing view.
        /// </para>
        ///  
        /// <para>
        /// If a mid-period change occurs, the response includes multiple segments, each with
        /// its own time range. The response omits hidden segments, so the segments it returns
        /// might not cover the entire requested time period.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingViewSegments service method.</param>
        /// <returns>The response from the ListBillingViewSegments service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBillingViewSegments">REST API Reference for ListBillingViewSegments Operation</seealso>
        public virtual ListBillingViewSegmentsResponse ListBillingViewSegments(ListBillingViewSegmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingViewSegmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingViewSegmentsResponseUnmarshaller.Instance;

            return Invoke<ListBillingViewSegmentsResponse>(request, options);
        }
#else
        internal virtual ListBillingViewSegmentsResponse ListBillingViewSegments(ListBillingViewSegmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingViewSegmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingViewSegmentsResponseUnmarshaller.Instance;

            return Invoke<ListBillingViewSegmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the segments of a billing view over a given time period. Each segment identifies
        /// the billing domain (<c>PRO_FORMA</c> or <c>BILLABLE</c>) and the account relationships
        /// that apply during its time range.
        /// 
        ///  
        /// <para>
        /// If you don't provide an <c>arn</c>, the response includes segments for the caller's
        /// <c>PRIMARY</c> billing view.
        /// </para>
        ///  
        /// <para>
        /// If a mid-period change occurs, the response includes multiple segments, each with
        /// its own time range. The response omits hidden segments, so the segments it returns
        /// might not cover the entire requested time period.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingViewSegments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBillingViewSegments service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBillingViewSegments">REST API Reference for ListBillingViewSegments Operation</seealso>
        public virtual Task<ListBillingViewSegmentsResponse> ListBillingViewSegmentsAsync(ListBillingViewSegmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingViewSegmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingViewSegmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListBillingViewSegmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the billing views available for a given time period. 
        /// 
        ///  
        /// <para>
        /// Every Amazon Web Services account has a unique <c>PRIMARY</c> billing view that represents
        /// the billing data available by default. Accounts that use Billing Conductor also have
        /// <c>BILLING_GROUP</c> billing views representing pro forma costs associated with each
        /// created billing group.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingViews service method.</param>
        /// <returns>The response from the ListBillingViews service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBillingViews">REST API Reference for ListBillingViews Operation</seealso>
        public virtual ListBillingViewsResponse ListBillingViews(ListBillingViewsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingViewsResponseUnmarshaller.Instance;

            return Invoke<ListBillingViewsResponse>(request, options);
        }
#else
        internal virtual ListBillingViewsResponse ListBillingViews(ListBillingViewsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingViewsResponseUnmarshaller.Instance;

            return Invoke<ListBillingViewsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the billing views available for a given time period. 
        /// 
        ///  
        /// <para>
        /// Every Amazon Web Services account has a unique <c>PRIMARY</c> billing view that represents
        /// the billing data available by default. Accounts that use Billing Conductor also have
        /// <c>BILLING_GROUP</c> billing views representing pro forma costs associated with each
        /// created billing group.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingViews service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBillingViews service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBillingViews">REST API Reference for ListBillingViews Operation</seealso>
        public virtual Task<ListBillingViewsResponse> ListBillingViewsAsync(ListBillingViewsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingViewsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingViewsResponseUnmarshaller.Instance;

            return InvokeAsync<ListBillingViewsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns Business Support charges broken down at the linked account level for a given
        /// billing month.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBusinessSupportAccountCharges service method.</param>
        /// <returns>The response from the ListBusinessSupportAccountCharges service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBusinessSupportAccountCharges">REST API Reference for ListBusinessSupportAccountCharges Operation</seealso>
        public virtual ListBusinessSupportAccountChargesResponse ListBusinessSupportAccountCharges(ListBusinessSupportAccountChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBusinessSupportAccountChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBusinessSupportAccountChargesResponseUnmarshaller.Instance;

            return Invoke<ListBusinessSupportAccountChargesResponse>(request, options);
        }
#else
        internal virtual ListBusinessSupportAccountChargesResponse ListBusinessSupportAccountCharges(ListBusinessSupportAccountChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBusinessSupportAccountChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBusinessSupportAccountChargesResponseUnmarshaller.Instance;

            return Invoke<ListBusinessSupportAccountChargesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns Business Support charges broken down at the linked account level for a given
        /// billing month.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBusinessSupportAccountCharges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBusinessSupportAccountCharges service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBusinessSupportAccountCharges">REST API Reference for ListBusinessSupportAccountCharges Operation</seealso>
        public virtual Task<ListBusinessSupportAccountChargesResponse> ListBusinessSupportAccountChargesAsync(ListBusinessSupportAccountChargesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBusinessSupportAccountChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBusinessSupportAccountChargesResponseUnmarshaller.Instance;

            return InvokeAsync<ListBusinessSupportAccountChargesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the history of Business Support subscription contracts across accounts.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBusinessSupportSubscriptionHistory service method.</param>
        /// <returns>The response from the ListBusinessSupportSubscriptionHistory service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBusinessSupportSubscriptionHistory">REST API Reference for ListBusinessSupportSubscriptionHistory Operation</seealso>
        public virtual ListBusinessSupportSubscriptionHistoryResponse ListBusinessSupportSubscriptionHistory(ListBusinessSupportSubscriptionHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBusinessSupportSubscriptionHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBusinessSupportSubscriptionHistoryResponseUnmarshaller.Instance;

            return Invoke<ListBusinessSupportSubscriptionHistoryResponse>(request, options);
        }
#else
        internal virtual ListBusinessSupportSubscriptionHistoryResponse ListBusinessSupportSubscriptionHistory(ListBusinessSupportSubscriptionHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBusinessSupportSubscriptionHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBusinessSupportSubscriptionHistoryResponseUnmarshaller.Instance;

            return Invoke<ListBusinessSupportSubscriptionHistoryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the history of Business Support subscription contracts across accounts.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBusinessSupportSubscriptionHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBusinessSupportSubscriptionHistory service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListBusinessSupportSubscriptionHistory">REST API Reference for ListBusinessSupportSubscriptionHistory Operation</seealso>
        public virtual Task<ListBusinessSupportSubscriptionHistoryResponse> ListBusinessSupportSubscriptionHistoryAsync(ListBusinessSupportSubscriptionHistoryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBusinessSupportSubscriptionHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBusinessSupportSubscriptionHistoryResponseUnmarshaller.Instance;

            return InvokeAsync<ListBusinessSupportSubscriptionHistoryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the private pricing contracts that your Amazon Web Services account is an eligible
        /// payer account of. This operation is read-only and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContracts service method.</param>
        /// <returns>The response from the ListContracts service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContracts">REST API Reference for ListContracts Operation</seealso>
        public virtual ListContractsResponse ListContracts(ListContractsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractsResponseUnmarshaller.Instance;

            return Invoke<ListContractsResponse>(request, options);
        }
#else
        internal virtual ListContractsResponse ListContracts(ListContractsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractsResponseUnmarshaller.Instance;

            return Invoke<ListContractsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the private pricing contracts that your Amazon Web Services account is an eligible
        /// payer account of. This operation is read-only and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContracts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListContracts service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContracts">REST API Reference for ListContracts Operation</seealso>
        public virtual Task<ListContractsResponse> ListContractsAsync(ListContractsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractsResponseUnmarshaller.Instance;

            return InvokeAsync<ListContractsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the investment attestations submitted under a specific private pricing contract.
        /// Use this operation to track attestation status, including the terminal statuses <c>DISBURSED</c>,
        /// <c>REJECTED</c>, and <c>CANCELLED</c>. This operation is read-only and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContractualInvestmentAttestations service method.</param>
        /// <returns>The response from the ListContractualInvestmentAttestations service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContractualInvestmentAttestations">REST API Reference for ListContractualInvestmentAttestations Operation</seealso>
        public virtual ListContractualInvestmentAttestationsResponse ListContractualInvestmentAttestations(ListContractualInvestmentAttestationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentAttestationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentAttestationsResponseUnmarshaller.Instance;

            return Invoke<ListContractualInvestmentAttestationsResponse>(request, options);
        }
#else
        internal virtual ListContractualInvestmentAttestationsResponse ListContractualInvestmentAttestations(ListContractualInvestmentAttestationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentAttestationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentAttestationsResponseUnmarshaller.Instance;

            return Invoke<ListContractualInvestmentAttestationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the investment attestations submitted under a specific private pricing contract.
        /// Use this operation to track attestation status, including the terminal statuses <c>DISBURSED</c>,
        /// <c>REJECTED</c>, and <c>CANCELLED</c>. This operation is read-only and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContractualInvestmentAttestations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListContractualInvestmentAttestations service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContractualInvestmentAttestations">REST API Reference for ListContractualInvestmentAttestations Operation</seealso>
        public virtual Task<ListContractualInvestmentAttestationsResponse> ListContractualInvestmentAttestationsAsync(ListContractualInvestmentAttestationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentAttestationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentAttestationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListContractualInvestmentAttestationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the investment summaries within a specific private pricing contract. This operation
        /// is read-only and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContractualInvestmentSummaries service method.</param>
        /// <returns>The response from the ListContractualInvestmentSummaries service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContractualInvestmentSummaries">REST API Reference for ListContractualInvestmentSummaries Operation</seealso>
        public virtual ListContractualInvestmentSummariesResponse ListContractualInvestmentSummaries(ListContractualInvestmentSummariesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentSummariesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentSummariesResponseUnmarshaller.Instance;

            return Invoke<ListContractualInvestmentSummariesResponse>(request, options);
        }
#else
        internal virtual ListContractualInvestmentSummariesResponse ListContractualInvestmentSummaries(ListContractualInvestmentSummariesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentSummariesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentSummariesResponseUnmarshaller.Instance;

            return Invoke<ListContractualInvestmentSummariesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the investment summaries within a specific private pricing contract. This operation
        /// is read-only and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContractualInvestmentSummaries service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListContractualInvestmentSummaries service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContractualInvestmentSummaries">REST API Reference for ListContractualInvestmentSummaries Operation</seealso>
        public virtual Task<ListContractualInvestmentSummariesResponse> ListContractualInvestmentSummariesAsync(ListContractualInvestmentSummariesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentSummariesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentSummariesResponseUnmarshaller.Instance;

            return InvokeAsync<ListContractualInvestmentSummariesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the investments within a specific investment summary. This operation is read-only
        /// and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContractualInvestments service method.</param>
        /// <returns>The response from the ListContractualInvestments service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContractualInvestments">REST API Reference for ListContractualInvestments Operation</seealso>
        public virtual ListContractualInvestmentsResponse ListContractualInvestments(ListContractualInvestmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentsResponseUnmarshaller.Instance;

            return Invoke<ListContractualInvestmentsResponse>(request, options);
        }
#else
        internal virtual ListContractualInvestmentsResponse ListContractualInvestments(ListContractualInvestmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentsResponseUnmarshaller.Instance;

            return Invoke<ListContractualInvestmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the investments within a specific investment summary. This operation is read-only
        /// and paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListContractualInvestments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListContractualInvestments service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListContractualInvestments">REST API Reference for ListContractualInvestments Operation</seealso>
        public virtual Task<ListContractualInvestmentsResponse> ListContractualInvestmentsAsync(ListContractualInvestmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListContractualInvestmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListContractualInvestmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListContractualInvestmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns Support-eligible spend broken down at linked account level.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnterpriseSupportLinkedAccountCharges service method.</param>
        /// <returns>The response from the ListEnterpriseSupportLinkedAccountCharges service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListEnterpriseSupportLinkedAccountCharges">REST API Reference for ListEnterpriseSupportLinkedAccountCharges Operation</seealso>
        public virtual ListEnterpriseSupportLinkedAccountChargesResponse ListEnterpriseSupportLinkedAccountCharges(ListEnterpriseSupportLinkedAccountChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnterpriseSupportLinkedAccountChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnterpriseSupportLinkedAccountChargesResponseUnmarshaller.Instance;

            return Invoke<ListEnterpriseSupportLinkedAccountChargesResponse>(request, options);
        }
#else
        internal virtual ListEnterpriseSupportLinkedAccountChargesResponse ListEnterpriseSupportLinkedAccountCharges(ListEnterpriseSupportLinkedAccountChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnterpriseSupportLinkedAccountChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnterpriseSupportLinkedAccountChargesResponseUnmarshaller.Instance;

            return Invoke<ListEnterpriseSupportLinkedAccountChargesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns Support-eligible spend broken down at linked account level.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnterpriseSupportLinkedAccountCharges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnterpriseSupportLinkedAccountCharges service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListEnterpriseSupportLinkedAccountCharges">REST API Reference for ListEnterpriseSupportLinkedAccountCharges Operation</seealso>
        public virtual Task<ListEnterpriseSupportLinkedAccountChargesResponse> ListEnterpriseSupportLinkedAccountChargesAsync(ListEnterpriseSupportLinkedAccountChargesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnterpriseSupportLinkedAccountChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnterpriseSupportLinkedAccountChargesResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnterpriseSupportLinkedAccountChargesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the source views (managed Amazon Web Services billing views) associated with
        /// the billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSourceViewsForBillingView service method.</param>
        /// <returns>The response from the ListSourceViewsForBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListSourceViewsForBillingView">REST API Reference for ListSourceViewsForBillingView Operation</seealso>
        public virtual ListSourceViewsForBillingViewResponse ListSourceViewsForBillingView(ListSourceViewsForBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSourceViewsForBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSourceViewsForBillingViewResponseUnmarshaller.Instance;

            return Invoke<ListSourceViewsForBillingViewResponse>(request, options);
        }
#else
        internal virtual ListSourceViewsForBillingViewResponse ListSourceViewsForBillingView(ListSourceViewsForBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSourceViewsForBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSourceViewsForBillingViewResponseUnmarshaller.Instance;

            return Invoke<ListSourceViewsForBillingViewResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the source views (managed Amazon Web Services billing views) associated with
        /// the billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSourceViewsForBillingView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSourceViewsForBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListSourceViewsForBillingView">REST API Reference for ListSourceViewsForBillingView Operation</seealso>
        public virtual Task<ListSourceViewsForBillingViewResponse> ListSourceViewsForBillingViewAsync(ListSourceViewsForBillingViewRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSourceViewsForBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSourceViewsForBillingViewResponseUnmarshaller.Instance;

            return InvokeAsync<ListSourceViewsForBillingViewResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists tags associated with the billing view resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
#else
        internal virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists tags associated with the billing view resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Redeems an Amazon Web Services promotional credit code on behalf of the calling account.
        /// On success, a new credit is added to the account's credit ledger with the amount,
        /// validity period, and applicable products defined by the promotion. The credit is then
        /// automatically applied to subsequent bills according to the standard credit application
        /// order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RedeemCredits service method.</param>
        /// <returns>The response from the RedeemCredits service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/RedeemCredits">REST API Reference for RedeemCredits Operation</seealso>
        public virtual RedeemCreditsResponse RedeemCredits(RedeemCreditsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RedeemCreditsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RedeemCreditsResponseUnmarshaller.Instance;

            return Invoke<RedeemCreditsResponse>(request, options);
        }
#else
        internal virtual RedeemCreditsResponse RedeemCredits(RedeemCreditsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RedeemCreditsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RedeemCreditsResponseUnmarshaller.Instance;

            return Invoke<RedeemCreditsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Redeems an Amazon Web Services promotional credit code on behalf of the calling account.
        /// On success, a new credit is added to the account's credit ledger with the amount,
        /// validity period, and applicable products defined by the promotion. The credit is then
        /// automatically applied to subsequent bills according to the standard credit application
        /// order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RedeemCredits service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RedeemCredits service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/RedeemCredits">REST API Reference for RedeemCredits Operation</seealso>
        public virtual Task<RedeemCreditsResponse> RedeemCreditsAsync(RedeemCreditsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RedeemCreditsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RedeemCreditsResponseUnmarshaller.Instance;

            return InvokeAsync<RedeemCreditsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Splits the available balance of a credit into 2 to 99 new credits in the same account,
        /// and cancels the original credit. The new credits keep the original credit's end date
        /// and applicable products.
        /// 
        ///  
        /// <para>
        /// The available balance is the remaining balance minus any amount reserved for a bill
        /// that isn't finalized. The portions must add up to exactly the available balance. Each
        /// portion must be at least 100.00 in the currency of the credit. For example, if the
        /// credit is in USD, each portion must be at least USD $100.00. A reserved amount stays
        /// on the original credit and still applies to that bill.
        /// </para>
        ///  
        /// <para>
        /// A credit and every credit split from it count toward a limit of 100 credits. After
        /// a split, you can't split or transfer the original credit. You can split or transfer
        /// its new credits, and you can split a credit after you transfer it.
        /// </para>
        ///  
        /// <para>
        /// You must own the credit or be the payer of the account that owns it. You can't undo
        /// a split. This operation is idempotent and supports a dry run.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SplitCredit service method.</param>
        /// <returns>The response from the SplitCredit service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/SplitCredit">REST API Reference for SplitCredit Operation</seealso>
        public virtual SplitCreditResponse SplitCredit(SplitCreditRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SplitCreditRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SplitCreditResponseUnmarshaller.Instance;

            return Invoke<SplitCreditResponse>(request, options);
        }
#else
        internal virtual SplitCreditResponse SplitCredit(SplitCreditRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SplitCreditRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SplitCreditResponseUnmarshaller.Instance;

            return Invoke<SplitCreditResponse>(request, options);
        }
#endif

        /// <summary>
        /// Splits the available balance of a credit into 2 to 99 new credits in the same account,
        /// and cancels the original credit. The new credits keep the original credit's end date
        /// and applicable products.
        /// 
        ///  
        /// <para>
        /// The available balance is the remaining balance minus any amount reserved for a bill
        /// that isn't finalized. The portions must add up to exactly the available balance. Each
        /// portion must be at least 100.00 in the currency of the credit. For example, if the
        /// credit is in USD, each portion must be at least USD $100.00. A reserved amount stays
        /// on the original credit and still applies to that bill.
        /// </para>
        ///  
        /// <para>
        /// A credit and every credit split from it count toward a limit of 100 credits. After
        /// a split, you can't split or transfer the original credit. You can split or transfer
        /// its new credits, and you can split a credit after you transfer it.
        /// </para>
        ///  
        /// <para>
        /// You must own the credit or be the payer of the account that owns it. You can't undo
        /// a split. This operation is idempotent and supports a dry run.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SplitCredit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SplitCredit service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/SplitCredit">REST API Reference for SplitCredit Operation</seealso>
        public virtual Task<SplitCreditResponse> SplitCreditAsync(SplitCreditRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SplitCreditRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SplitCreditResponseUnmarshaller.Instance;

            return InvokeAsync<SplitCreditResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// An API operation for adding one or more tags (key-value pairs) to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
#else
        internal virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// An API operation for adding one or more tags (key-value pairs) to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Moves a credit to another account in the same consolidated billing family. The credit
        /// keeps its ID, balance, end date, and applicable products. Only the account that owns
        /// the credit changes.
        /// 
        ///  
        /// <para>
        /// The transfer removes the credit's sharing settings. The new owner or the payer can
        /// set them again. Any amount reserved for a bill that isn't finalized moves with the
        /// credit and still applies to that bill.
        /// </para>
        ///  
        /// <para>
        /// You must be the payer of both accounts. You can't transfer a credit that has ended,
        /// has no available balance, or is the original credit of a split. A transfer creates
        /// no credit, so it doesn't count toward the split limit, and the payer can transfer
        /// the credit back. This operation is idempotent and supports a dry run.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TransferCredit service method.</param>
        /// <returns>The response from the TransferCredit service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/TransferCredit">REST API Reference for TransferCredit Operation</seealso>
        public virtual TransferCreditResponse TransferCredit(TransferCreditRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TransferCreditRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TransferCreditResponseUnmarshaller.Instance;

            return Invoke<TransferCreditResponse>(request, options);
        }
#else
        internal virtual TransferCreditResponse TransferCredit(TransferCreditRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TransferCreditRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TransferCreditResponseUnmarshaller.Instance;

            return Invoke<TransferCreditResponse>(request, options);
        }
#endif

        /// <summary>
        /// Moves a credit to another account in the same consolidated billing family. The credit
        /// keeps its ID, balance, end date, and applicable products. Only the account that owns
        /// the credit changes.
        /// 
        ///  
        /// <para>
        /// The transfer removes the credit's sharing settings. The new owner or the payer can
        /// set them again. Any amount reserved for a bill that isn't finalized moves with the
        /// credit and still applies to that bill.
        /// </para>
        ///  
        /// <para>
        /// You must be the payer of both accounts. You can't transfer a credit that has ended,
        /// has no available balance, or is the original credit of a split. A transfer creates
        /// no credit, so it doesn't count toward the split limit, and the payer can transfer
        /// the credit back. This operation is idempotent and supports a dry run.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TransferCredit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TransferCredit service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/TransferCredit">REST API Reference for TransferCredit Operation</seealso>
        public virtual Task<TransferCreditResponse> TransferCreditAsync(TransferCreditRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TransferCreditRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TransferCreditResponseUnmarshaller.Instance;

            return InvokeAsync<TransferCreditResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes one or more tags from a resource. Specify only tag keys in your request.
        /// Don't specify the value.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
#else
        internal virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes one or more tags from a resource. Specify only tag keys in your request.
        /// Don't specify the value.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates billing preferences for the specified feature. Each feature targets a distinct
        /// billing capability and has its own set of supported keys. The action sets the value
        /// for each provided key; keys not present in the request are unchanged.
        /// 
        ///  
        /// <para>
        /// To set sharing keys (<c>RI_SHARING</c>, <c>CREDIT_SHARING</c>, <c>CREDIT_LEVEL_SHARING</c>,
        /// <c>BENEFIT_LEVEL_SHARING</c>, and sharing keys under <c>CREDIT_PREFERENCE_OPTIONS</c>),
        /// you must use the management account of a consolidated billing family. To set the <c>credit/{creditId}/status</c>
        /// key, you must own the credit or use the management account of its family.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateBillingPreferences service method.</param>
        /// <returns>The response from the UpdateBillingPreferences service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/UpdateBillingPreferences">REST API Reference for UpdateBillingPreferences Operation</seealso>
        public virtual UpdateBillingPreferencesResponse UpdateBillingPreferences(UpdateBillingPreferencesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateBillingPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateBillingPreferencesResponseUnmarshaller.Instance;

            return Invoke<UpdateBillingPreferencesResponse>(request, options);
        }
#else
        internal virtual UpdateBillingPreferencesResponse UpdateBillingPreferences(UpdateBillingPreferencesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateBillingPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateBillingPreferencesResponseUnmarshaller.Instance;

            return Invoke<UpdateBillingPreferencesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates billing preferences for the specified feature. Each feature targets a distinct
        /// billing capability and has its own set of supported keys. The action sets the value
        /// for each provided key; keys not present in the request are unchanged.
        /// 
        ///  
        /// <para>
        /// To set sharing keys (<c>RI_SHARING</c>, <c>CREDIT_SHARING</c>, <c>CREDIT_LEVEL_SHARING</c>,
        /// <c>BENEFIT_LEVEL_SHARING</c>, and sharing keys under <c>CREDIT_PREFERENCE_OPTIONS</c>),
        /// you must use the management account of a consolidated billing family. To set the <c>credit/{creditId}/status</c>
        /// key, you must own the credit or use the management account of its family.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateBillingPreferences service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateBillingPreferences service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/UpdateBillingPreferences">REST API Reference for UpdateBillingPreferences Operation</seealso>
        public virtual Task<UpdateBillingPreferencesResponse> UpdateBillingPreferencesAsync(UpdateBillingPreferencesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateBillingPreferencesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateBillingPreferencesResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateBillingPreferencesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// An API to update the attributes of the billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateBillingView service method.</param>
        /// <returns>The response from the UpdateBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/UpdateBillingView">REST API Reference for UpdateBillingView Operation</seealso>
        public virtual UpdateBillingViewResponse UpdateBillingView(UpdateBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateBillingViewResponseUnmarshaller.Instance;

            return Invoke<UpdateBillingViewResponse>(request, options);
        }
#else
        internal virtual UpdateBillingViewResponse UpdateBillingView(UpdateBillingViewRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateBillingViewResponseUnmarshaller.Instance;

            return Invoke<UpdateBillingViewResponse>(request, options);
        }
#endif

        /// <summary>
        /// An API to update the attributes of the billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateBillingView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateBillingView service method, as returned by Billing.</returns>
        /// <exception cref="Amazon.Billing.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.BillingViewHealthStatusException">
        /// Exception thrown when a billing view's health status prevents an operation from being
        /// performed. This may occur if the billing view is in a state other than <c>HEALTHY</c>.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ConflictException">
        /// The requested operation would cause a conflict with the current state of a service
        /// resource associated with the request. Resolve the conflict before retrying this request.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.InternalServerException">
        /// The request processing failed because of an unknown error, exception, or failure.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ResourceNotFoundException">
        /// The specified ARN in the request doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ServiceQuotaExceededException">
        /// You've reached the limit of resources you can create, or exceeded the size of an
        /// individual resource.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Billing.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by an Amazon Web Services service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/billing-2023-09-07/UpdateBillingView">REST API Reference for UpdateBillingView Operation</seealso>
        public virtual Task<UpdateBillingViewResponse> UpdateBillingViewAsync(UpdateBillingViewRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateBillingViewRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateBillingViewResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateBillingViewResponse>(request, options, cancellationToken);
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
