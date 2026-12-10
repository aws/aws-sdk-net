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
using Amazon.MarketplaceAgreement.Model;
using Amazon.MarketplaceAgreement.Model.Internal.MarshallTransformations;
using Amazon.MarketplaceAgreement.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.MarketplaceAgreement
{
    /// <summary>
    /// <para>Implementation for accessing MarketplaceAgreement</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS Marketplace is a curated digital catalog that customers can use to find, buy,
    /// deploy, and manage third-party software, data, and services to build solutions and
    /// run their businesses. The AWS Marketplace Agreement Service provides an API interface
    /// that helps AWS Marketplace sellers and buyers manage their product-related agreements,
    /// including listing, searching, creating, and filtering agreements.
    /// </summary>
    public partial class AmazonMarketplaceAgreementClient : AmazonServiceClient, IAmazonMarketplaceAgreement
    {
        private static IServiceMetadata serviceMetadata = new AmazonMarketplaceAgreementMetadata();
        private IMarketplaceAgreementPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IMarketplaceAgreementPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new MarketplaceAgreementPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with the credentials loaded from the application's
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
        public AmazonMarketplaceAgreementClient() : base(new AmazonMarketplaceAgreementConfig()) { }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with the credentials loaded from the application's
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
        public AmazonMarketplaceAgreementClient(RegionEndpoint region) : base(new AmazonMarketplaceAgreementConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonMarketplaceAgreementClient Configuration Object</param>
        public AmazonMarketplaceAgreementClient(AmazonMarketplaceAgreementConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonMarketplaceAgreementClient(AWSCredentials credentials)
            : this(credentials, new AmazonMarketplaceAgreementConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceAgreementClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonMarketplaceAgreementConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Credentials and an
        /// AmazonMarketplaceAgreementClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonMarketplaceAgreementClient Configuration Object</param>
        public AmazonMarketplaceAgreementClient(AWSCredentials credentials, AmazonMarketplaceAgreementConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonMarketplaceAgreementClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonMarketplaceAgreementConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceAgreementClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonMarketplaceAgreementConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonMarketplaceAgreementClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonMarketplaceAgreementClient Configuration Object</param>
        public AmazonMarketplaceAgreementClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonMarketplaceAgreementConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonMarketplaceAgreementClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonMarketplaceAgreementConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonMarketplaceAgreementClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonMarketplaceAgreementConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonMarketplaceAgreementClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonMarketplaceAgreementClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonMarketplaceAgreementClient Configuration Object</param>
        public AmazonMarketplaceAgreementClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonMarketplaceAgreementConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonMarketplaceAgreementEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonMarketplaceAgreementAuthSchemeHandler());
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
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to approve an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once every level
        /// is approved, the agreement approval transitions to <c>APPROVED</c> status. You can
        /// optionally provide purchase order references and a note.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementApproval service method.</param>
        /// <returns>The response from the AcceptAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementApproval">REST API Reference for AcceptAgreementApproval Operation</seealso>
        public virtual AcceptAgreementApprovalResponse AcceptAgreementApproval(AcceptAgreementApprovalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementApprovalResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementApprovalResponse>(request, options);
        }
#else
        internal virtual AcceptAgreementApprovalResponse AcceptAgreementApproval(AcceptAgreementApprovalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementApprovalResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementApprovalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to approve an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once every level
        /// is approved, the agreement approval transitions to <c>APPROVED</c> status. You can
        /// optionally provide purchase order references and a note.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementApproval">REST API Reference for AcceptAgreementApproval Operation</seealso>
        public virtual Task<AcceptAgreementApprovalResponse> AcceptAgreementApprovalAsync(AcceptAgreementApprovalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementApprovalResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptAgreementApprovalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to accept a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the cancellation request transitions to <c>APPROVED</c> status
        /// and the agreement cancellation will be processed.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementCancellationRequest service method.</param>
        /// <returns>The response from the AcceptAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementCancellationRequest">REST API Reference for AcceptAgreementCancellationRequest Operation</seealso>
        public virtual AcceptAgreementCancellationRequestResponse AcceptAgreementCancellationRequest(AcceptAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementCancellationRequestResponse>(request, options);
        }
#else
        internal virtual AcceptAgreementCancellationRequestResponse AcceptAgreementCancellationRequest(AcceptAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementCancellationRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows buyers (acceptors) to accept a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the cancellation request transitions to <c>APPROVED</c> status
        /// and the agreement cancellation will be processed.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementCancellationRequest">REST API Reference for AcceptAgreementCancellationRequest Operation</seealso>
        public virtual Task<AcceptAgreementCancellationRequestResponse> AcceptAgreementCancellationRequestAsync(AcceptAgreementCancellationRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementCancellationRequestResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptAgreementCancellationRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to accept a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the payment request transitions to <c>APPROVED</c> status and
        /// the charge will be processed. Buyers can optionally provide a purchase order reference
        /// for their internal tracking.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementPaymentRequest service method.</param>
        /// <returns>The response from the AcceptAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementPaymentRequest">REST API Reference for AcceptAgreementPaymentRequest Operation</seealso>
        public virtual AcceptAgreementPaymentRequestResponse AcceptAgreementPaymentRequest(AcceptAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementPaymentRequestResponse>(request, options);
        }
#else
        internal virtual AcceptAgreementPaymentRequestResponse AcceptAgreementPaymentRequest(AcceptAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementPaymentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows buyers (acceptors) to accept a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the payment request transitions to <c>APPROVED</c> status and
        /// the charge will be processed. Buyers can optionally provide a purchase order reference
        /// for their internal tracking.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementPaymentRequest">REST API Reference for AcceptAgreementPaymentRequest Operation</seealso>
        public virtual Task<AcceptAgreementPaymentRequestResponse> AcceptAgreementPaymentRequestAsync(AcceptAgreementPaymentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementPaymentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptAgreementPaymentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts an agreement request to finalize the agreement. The acceptor can optionally
        /// provide purchase orders to associate with the agreement charges.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementRequest service method.</param>
        /// <returns>The response from the AcceptAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementRequest">REST API Reference for AcceptAgreementRequest Operation</seealso>
        public virtual AcceptAgreementRequestResponse AcceptAgreementRequest(AcceptAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementRequestResponse>(request, options);
        }
#else
        internal virtual AcceptAgreementRequestResponse AcceptAgreementRequest(AcceptAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<AcceptAgreementRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts an agreement request to finalize the agreement. The acceptor can optionally
        /// provide purchase orders to associate with the agreement charges.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementRequest">REST API Reference for AcceptAgreementRequest Operation</seealso>
        public virtual Task<AcceptAgreementRequestResponse> AcceptAgreementRequestAsync(AcceptAgreementRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAgreementRequestResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptAgreementRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to submit billing adjustment requests for one or more invoices
        /// within an agreement. Each entry in the batch specifies an invoice and the adjustment
        /// amount. The operation returns successfully created adjustment request IDs and any
        /// errors for entries that failed to process.
        /// 
        ///  <note> 
        /// <para>
        /// Each entry requires a unique <c>clientToken</c> for idempotency.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchCreateBillingAdjustmentRequest service method.</param>
        /// <returns>The response from the BatchCreateBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/BatchCreateBillingAdjustmentRequest">REST API Reference for BatchCreateBillingAdjustmentRequest Operation</seealso>
        public virtual BatchCreateBillingAdjustmentRequestResponse BatchCreateBillingAdjustmentRequest(BatchCreateBillingAdjustmentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchCreateBillingAdjustmentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchCreateBillingAdjustmentRequestResponseUnmarshaller.Instance;

            return Invoke<BatchCreateBillingAdjustmentRequestResponse>(request, options);
        }
#else
        internal virtual BatchCreateBillingAdjustmentRequestResponse BatchCreateBillingAdjustmentRequest(BatchCreateBillingAdjustmentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchCreateBillingAdjustmentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchCreateBillingAdjustmentRequestResponseUnmarshaller.Instance;

            return Invoke<BatchCreateBillingAdjustmentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows sellers (proposers) to submit billing adjustment requests for one or more invoices
        /// within an agreement. Each entry in the batch specifies an invoice and the adjustment
        /// amount. The operation returns successfully created adjustment request IDs and any
        /// errors for entries that failed to process.
        /// 
        ///  <note> 
        /// <para>
        /// Each entry requires a unique <c>clientToken</c> for idempotency.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchCreateBillingAdjustmentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchCreateBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/BatchCreateBillingAdjustmentRequest">REST API Reference for BatchCreateBillingAdjustmentRequest Operation</seealso>
        public virtual Task<BatchCreateBillingAdjustmentRequestResponse> BatchCreateBillingAdjustmentRequestAsync(BatchCreateBillingAdjustmentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchCreateBillingAdjustmentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchCreateBillingAdjustmentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<BatchCreateBillingAdjustmentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows an acceptor to cancel an active agreement. Not all agreements are eligible
        /// for cancellation. Use the error response to determine why a cancellation request was
        /// rejected.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreement service method.</param>
        /// <returns>The response from the CancelAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreement">REST API Reference for CancelAgreement Operation</seealso>
        public virtual CancelAgreementResponse CancelAgreement(CancelAgreementRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementResponse>(request, options);
        }
#else
        internal virtual CancelAgreementResponse CancelAgreement(CancelAgreementRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows an acceptor to cancel an active agreement. Not all agreements are eligible
        /// for cancellation. Use the error response to determine why a cancellation request was
        /// rejected.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreement service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreement">REST API Reference for CancelAgreement Operation</seealso>
        public virtual Task<CancelAgreementResponse> CancelAgreementAsync(CancelAgreementRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementResponseUnmarshaller.Instance;

            return InvokeAsync<CancelAgreementResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to withdraw an existing agreement cancellation request
        /// that is in a pending state. Once cancelled, the cancellation request transitions to
        /// <c>CANCELLED</c> status and can no longer be approved or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementCancellationRequest service method.</param>
        /// <returns>The response from the CancelAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementCancellationRequest">REST API Reference for CancelAgreementCancellationRequest Operation</seealso>
        public virtual CancelAgreementCancellationRequestResponse CancelAgreementCancellationRequest(CancelAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementCancellationRequestResponse>(request, options);
        }
#else
        internal virtual CancelAgreementCancellationRequestResponse CancelAgreementCancellationRequest(CancelAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementCancellationRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows sellers (proposers) to withdraw an existing agreement cancellation request
        /// that is in a pending state. Once cancelled, the cancellation request transitions to
        /// <c>CANCELLED</c> status and can no longer be approved or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementCancellationRequest">REST API Reference for CancelAgreementCancellationRequest Operation</seealso>
        public virtual Task<CancelAgreementCancellationRequestResponse> CancelAgreementCancellationRequestAsync(CancelAgreementCancellationRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementCancellationRequestResponseUnmarshaller.Instance;

            return InvokeAsync<CancelAgreementCancellationRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to cancel a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once cancelled, the payment request transitions to <c>CANCELLED</c> status
        /// and can no longer be accepted or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementPaymentRequest service method.</param>
        /// <returns>The response from the CancelAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementPaymentRequest">REST API Reference for CancelAgreementPaymentRequest Operation</seealso>
        public virtual CancelAgreementPaymentRequestResponse CancelAgreementPaymentRequest(CancelAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementPaymentRequestResponse>(request, options);
        }
#else
        internal virtual CancelAgreementPaymentRequestResponse CancelAgreementPaymentRequest(CancelAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementPaymentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows sellers (proposers) to cancel a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once cancelled, the payment request transitions to <c>CANCELLED</c> status
        /// and can no longer be accepted or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementPaymentRequest">REST API Reference for CancelAgreementPaymentRequest Operation</seealso>
        public virtual Task<CancelAgreementPaymentRequestResponse> CancelAgreementPaymentRequestAsync(CancelAgreementPaymentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementPaymentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<CancelAgreementPaymentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to cancel an agreement request that is in <c>PENDING_APPROVAL</c>
        /// status, or in <c>APPROVED</c> status when no agreement has been created from it. Once
        /// cancelled, the agreement request transitions to <c>CANCELLED</c> status and its open
        /// agreement approvals are cancelled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementRequest service method.</param>
        /// <returns>The response from the CancelAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementRequest">REST API Reference for CancelAgreementRequest Operation</seealso>
        public virtual CancelAgreementRequestResponse CancelAgreementRequest(CancelAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementRequestResponse>(request, options);
        }
#else
        internal virtual CancelAgreementRequestResponse CancelAgreementRequest(CancelAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<CancelAgreementRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows buyers (acceptors) to cancel an agreement request that is in <c>PENDING_APPROVAL</c>
        /// status, or in <c>APPROVED</c> status when no agreement has been created from it. Once
        /// cancelled, the agreement request transitions to <c>CANCELLED</c> status and its open
        /// agreement approvals are cancelled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementRequest">REST API Reference for CancelAgreementRequest Operation</seealso>
        public virtual Task<CancelAgreementRequestResponse> CancelAgreementRequestAsync(CancelAgreementRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelAgreementRequestResponseUnmarshaller.Instance;

            return InvokeAsync<CancelAgreementRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an agreement request that acts as a quote for the terms you want to accept.
        /// The agreement request captures the requested terms, calculates charges, and returns
        /// a summary. Use <c>AcceptAgreementRequest</c> with the returned <c>agreementRequestId</c>
        /// to finalize the agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgreementRequest service method.</param>
        /// <returns>The response from the CreateAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CreateAgreementRequest">REST API Reference for CreateAgreementRequest Operation</seealso>
        public virtual CreateAgreementRequestResponse CreateAgreementRequest(CreateAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<CreateAgreementRequestResponse>(request, options);
        }
#else
        internal virtual CreateAgreementRequestResponse CreateAgreementRequest(CreateAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<CreateAgreementRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an agreement request that acts as a quote for the terms you want to accept.
        /// The agreement request captures the requested terms, calculates charges, and returns
        /// a summary. Use <c>AcceptAgreementRequest</c> with the returned <c>agreementRequestId</c>
        /// to finalize the agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CreateAgreementRequest">REST API Reference for CreateAgreementRequest Operation</seealso>
        public virtual Task<CreateAgreementRequestResponse> CreateAgreementRequestAsync(CreateAgreementRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAgreementRequestResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAgreementRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about an agreement, such as the proposer, acceptor, start date, and
        /// end date.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeAgreement service method.</param>
        /// <returns>The response from the DescribeAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/DescribeAgreement">REST API Reference for DescribeAgreement Operation</seealso>
        public virtual DescribeAgreementResponse DescribeAgreement(DescribeAgreementRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeAgreementRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeAgreementResponseUnmarshaller.Instance;

            return Invoke<DescribeAgreementResponse>(request, options);
        }
#else
        internal virtual DescribeAgreementResponse DescribeAgreement(DescribeAgreementRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeAgreementRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeAgreementResponseUnmarshaller.Instance;

            return Invoke<DescribeAgreementResponse>(request, options);
        }
#endif

        /// <summary>
        /// Provides details about an agreement, such as the proposer, acceptor, start date, and
        /// end date.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeAgreement service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/DescribeAgreement">REST API Reference for DescribeAgreement Operation</seealso>
        public virtual Task<DescribeAgreementResponse> DescribeAgreementAsync(DescribeAgreementRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeAgreementRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeAgreementResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeAgreementResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific agreement approval, including its
        /// approval levels, the approvers at each level, and the decision of each approver. The
        /// acceptor, or the management account or a delegated administrator of the acceptor's
        /// AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementApproval service method.</param>
        /// <returns>The response from the GetAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementApproval">REST API Reference for GetAgreementApproval Operation</seealso>
        public virtual GetAgreementApprovalResponse GetAgreementApproval(GetAgreementApprovalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementApprovalResponseUnmarshaller.Instance;

            return Invoke<GetAgreementApprovalResponse>(request, options);
        }
#else
        internal virtual GetAgreementApprovalResponse GetAgreementApproval(GetAgreementApprovalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementApprovalResponseUnmarshaller.Instance;

            return Invoke<GetAgreementApprovalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves detailed information about a specific agreement approval, including its
        /// approval levels, the approvers at each level, and the decision of each approver. The
        /// acceptor, or the management account or a delegated administrator of the acceptor's
        /// AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementApproval">REST API Reference for GetAgreementApproval Operation</seealso>
        public virtual Task<GetAgreementApprovalResponse> GetAgreementApprovalAsync(GetAgreementApprovalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementApprovalResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementApprovalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific agreement cancellation request. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to view cancellation
        /// requests associated with their agreements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementCancellationRequest service method.</param>
        /// <returns>The response from the GetAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementCancellationRequest">REST API Reference for GetAgreementCancellationRequest Operation</seealso>
        public virtual GetAgreementCancellationRequestResponse GetAgreementCancellationRequest(GetAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<GetAgreementCancellationRequestResponse>(request, options);
        }
#else
        internal virtual GetAgreementCancellationRequestResponse GetAgreementCancellationRequest(GetAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<GetAgreementCancellationRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves detailed information about a specific agreement cancellation request. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to view cancellation
        /// requests associated with their agreements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementCancellationRequest">REST API Reference for GetAgreementCancellationRequest Operation</seealso>
        public virtual Task<GetAgreementCancellationRequestResponse> GetAgreementCancellationRequestAsync(GetAgreementCancellationRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementCancellationRequestResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementCancellationRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Obtains details about the acceptor's contact information for an active agreement that
        /// you participate in as the proposer, acceptor, or manufacturer.
        /// 
        ///  <note> 
        /// <para>
        /// If the acceptor's contact information isn't available, the operation succeeds but
        /// doesn't return <c>acceptorContact</c>. This happens when the acceptor didn't provide
        /// it, the information was removed, or the agreement isn't active.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementContacts service method.</param>
        /// <returns>The response from the GetAgreementContacts service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementContacts">REST API Reference for GetAgreementContacts Operation</seealso>
        public virtual GetAgreementContactsResponse GetAgreementContacts(GetAgreementContactsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementContactsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementContactsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementContactsResponse>(request, options);
        }
#else
        internal virtual GetAgreementContactsResponse GetAgreementContacts(GetAgreementContactsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementContactsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementContactsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementContactsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Obtains details about the acceptor's contact information for an active agreement that
        /// you participate in as the proposer, acceptor, or manufacturer.
        /// 
        ///  <note> 
        /// <para>
        /// If the acceptor's contact information isn't available, the operation succeeds but
        /// doesn't return <c>acceptorContact</c>. This happens when the acceptor didn't provide
        /// it, the information was removed, or the agreement isn't active.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementContacts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementContacts service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementContacts">REST API Reference for GetAgreementContacts Operation</seealso>
        public virtual Task<GetAgreementContactsResponse> GetAgreementContactsAsync(GetAgreementContactsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementContactsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementContactsResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementContactsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Obtains details about the entitlements of an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementEntitlements service method.</param>
        /// <returns>The response from the GetAgreementEntitlements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementEntitlements">REST API Reference for GetAgreementEntitlements Operation</seealso>
        public virtual GetAgreementEntitlementsResponse GetAgreementEntitlements(GetAgreementEntitlementsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementEntitlementsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementEntitlementsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementEntitlementsResponse>(request, options);
        }
#else
        internal virtual GetAgreementEntitlementsResponse GetAgreementEntitlements(GetAgreementEntitlementsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementEntitlementsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementEntitlementsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementEntitlementsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Obtains details about the entitlements of an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementEntitlements service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementEntitlements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementEntitlements">REST API Reference for GetAgreementEntitlements Operation</seealso>
        public virtual Task<GetAgreementEntitlementsResponse> GetAgreementEntitlementsAsync(GetAgreementEntitlementsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementEntitlementsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementEntitlementsResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementEntitlementsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific payment request. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to view payment requests associated
        /// with their agreements. The response includes the current status, charge details, timestamps,
        /// and the charge ID if the request has been approved.
        /// 
        ///  <note> 
        /// <para>
        /// The calling identity must be either the acceptor or proposer of the payment request.
        /// A <c>ResourceNotFoundException</c> is returned if the payment request does not exist.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementPaymentRequest service method.</param>
        /// <returns>The response from the GetAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementPaymentRequest">REST API Reference for GetAgreementPaymentRequest Operation</seealso>
        public virtual GetAgreementPaymentRequestResponse GetAgreementPaymentRequest(GetAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<GetAgreementPaymentRequestResponse>(request, options);
        }
#else
        internal virtual GetAgreementPaymentRequestResponse GetAgreementPaymentRequest(GetAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<GetAgreementPaymentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves detailed information about a specific payment request. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to view payment requests associated
        /// with their agreements. The response includes the current status, charge details, timestamps,
        /// and the charge ID if the request has been approved.
        /// 
        ///  <note> 
        /// <para>
        /// The calling identity must be either the acceptor or proposer of the payment request.
        /// A <c>ResourceNotFoundException</c> is returned if the payment request does not exist.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementPaymentRequest">REST API Reference for GetAgreementPaymentRequest Operation</seealso>
        public virtual Task<GetAgreementPaymentRequestResponse> GetAgreementPaymentRequestAsync(GetAgreementPaymentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementPaymentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementPaymentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific agreement request, including its status,
        /// intent, approval requirement, and charges. The acceptor, or the management account
        /// or a delegated administrator of the acceptor's AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequest service method.</param>
        /// <returns>The response from the GetAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequest">REST API Reference for GetAgreementRequest Operation</seealso>
        public virtual GetAgreementRequestResponse GetAgreementRequest(GetAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<GetAgreementRequestResponse>(request, options);
        }
#else
        internal virtual GetAgreementRequestResponse GetAgreementRequest(GetAgreementRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestResponseUnmarshaller.Instance;

            return Invoke<GetAgreementRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves detailed information about a specific agreement request, including its status,
        /// intent, approval requirement, and charges. The acceptor, or the management account
        /// or a delegated administrator of the acceptor's AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequest">REST API Reference for GetAgreementRequest Operation</seealso>
        public virtual Task<GetAgreementRequestResponse> GetAgreementRequestAsync(GetAgreementRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the approval plans that apply to an agreement request. The acceptor, or
        /// the management account or a delegated administrator of the acceptor's AWS organization,
        /// can call this operation. Each approval plan lists its approval levels and the approvers
        /// at each level. Pass the <c>planReference</c> of an approval plan to <c>StartAgreementApprovals</c>
        /// to start an agreement approval for it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestApprovalPlans service method.</param>
        /// <returns>The response from the GetAgreementRequestApprovalPlans service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestApprovalPlans">REST API Reference for GetAgreementRequestApprovalPlans Operation</seealso>
        public virtual GetAgreementRequestApprovalPlansResponse GetAgreementRequestApprovalPlans(GetAgreementRequestApprovalPlansRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestApprovalPlansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestApprovalPlansResponseUnmarshaller.Instance;

            return Invoke<GetAgreementRequestApprovalPlansResponse>(request, options);
        }
#else
        internal virtual GetAgreementRequestApprovalPlansResponse GetAgreementRequestApprovalPlans(GetAgreementRequestApprovalPlansRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestApprovalPlansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestApprovalPlansResponseUnmarshaller.Instance;

            return Invoke<GetAgreementRequestApprovalPlansResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the approval plans that apply to an agreement request. The acceptor, or
        /// the management account or a delegated administrator of the acceptor's AWS organization,
        /// can call this operation. Each approval plan lists its approval levels and the approvers
        /// at each level. Pass the <c>planReference</c> of an approval plan to <c>StartAgreementApprovals</c>
        /// to start an agreement approval for it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestApprovalPlans service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementRequestApprovalPlans service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestApprovalPlans">REST API Reference for GetAgreementRequestApprovalPlans Operation</seealso>
        public virtual Task<GetAgreementRequestApprovalPlansResponse> GetAgreementRequestApprovalPlansAsync(GetAgreementRequestApprovalPlansRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestApprovalPlansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestApprovalPlansResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementRequestApprovalPlansResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the terms proposed for an agreement request, such as pricing, legal, and
        /// renewal terms. The acceptor, or the management account or a delegated administrator
        /// of the acceptor's AWS organization, can call this operation. This operation is similar
        /// to <c>GetAgreementTerms</c>, but it takes an <c>agreementRequestId</c> instead of
        /// an <c>agreementId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestTerms service method.</param>
        /// <returns>The response from the GetAgreementRequestTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestTerms">REST API Reference for GetAgreementRequestTerms Operation</seealso>
        public virtual GetAgreementRequestTermsResponse GetAgreementRequestTerms(GetAgreementRequestTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestTermsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementRequestTermsResponse>(request, options);
        }
#else
        internal virtual GetAgreementRequestTermsResponse GetAgreementRequestTerms(GetAgreementRequestTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestTermsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementRequestTermsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the terms proposed for an agreement request, such as pricing, legal, and
        /// renewal terms. The acceptor, or the management account or a delegated administrator
        /// of the acceptor's AWS organization, can call this operation. This operation is similar
        /// to <c>GetAgreementTerms</c>, but it takes an <c>agreementRequestId</c> instead of
        /// an <c>agreementId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestTerms service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementRequestTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestTerms">REST API Reference for GetAgreementRequestTerms Operation</seealso>
        public virtual Task<GetAgreementRequestTermsResponse> GetAgreementRequestTermsAsync(GetAgreementRequestTermsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementRequestTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementRequestTermsResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementRequestTermsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Obtains details about the terms in an agreement that you participated in as proposer
        /// or acceptor.
        /// 
        ///  
        /// <para>
        /// The details include:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>TermType</c> – The type of term, such as <c>LegalTerm</c>, <c>RenewalTerm</c>,
        /// or <c>ConfigurableUpfrontPricingTerm</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermID</c> – The ID of the particular term, which is common between offer and
        /// agreement.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermPayload</c> – The key information contained in the term, such as the EULA
        /// for <c>LegalTerm</c> or pricing and dimensions for various pricing terms, such as
        /// <c>ConfigurableUpfrontPricingTerm</c> or <c>UsageBasedPricingTerm</c>.
        /// </para>
        ///  </li> </ul> <ul> <li> 
        /// <para>
        ///  <c>Configuration</c> – The buyer/acceptor's selection at the time of agreement creation,
        /// such as the number of units purchased for a dimension or setting the <c>EnableAutoRenew</c>
        /// flag.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementTerms service method.</param>
        /// <returns>The response from the GetAgreementTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementTerms">REST API Reference for GetAgreementTerms Operation</seealso>
        public virtual GetAgreementTermsResponse GetAgreementTerms(GetAgreementTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementTermsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementTermsResponse>(request, options);
        }
#else
        internal virtual GetAgreementTermsResponse GetAgreementTerms(GetAgreementTermsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementTermsResponseUnmarshaller.Instance;

            return Invoke<GetAgreementTermsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Obtains details about the terms in an agreement that you participated in as proposer
        /// or acceptor.
        /// 
        ///  
        /// <para>
        /// The details include:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>TermType</c> – The type of term, such as <c>LegalTerm</c>, <c>RenewalTerm</c>,
        /// or <c>ConfigurableUpfrontPricingTerm</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermID</c> – The ID of the particular term, which is common between offer and
        /// agreement.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermPayload</c> – The key information contained in the term, such as the EULA
        /// for <c>LegalTerm</c> or pricing and dimensions for various pricing terms, such as
        /// <c>ConfigurableUpfrontPricingTerm</c> or <c>UsageBasedPricingTerm</c>.
        /// </para>
        ///  </li> </ul> <ul> <li> 
        /// <para>
        ///  <c>Configuration</c> – The buyer/acceptor's selection at the time of agreement creation,
        /// such as the number of units purchased for a dimension or setting the <c>EnableAutoRenew</c>
        /// flag.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementTerms service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementTerms">REST API Reference for GetAgreementTerms Operation</seealso>
        public virtual Task<GetAgreementTermsResponse> GetAgreementTermsAsync(GetAgreementTermsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgreementTermsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgreementTermsResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgreementTermsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific billing adjustment request. Sellers
        /// (proposers) can use this operation to view the status and details of a billing adjustment
        /// request they submitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingAdjustmentRequest service method.</param>
        /// <returns>The response from the GetBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetBillingAdjustmentRequest">REST API Reference for GetBillingAdjustmentRequest Operation</seealso>
        public virtual GetBillingAdjustmentRequestResponse GetBillingAdjustmentRequest(GetBillingAdjustmentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingAdjustmentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingAdjustmentRequestResponseUnmarshaller.Instance;

            return Invoke<GetBillingAdjustmentRequestResponse>(request, options);
        }
#else
        internal virtual GetBillingAdjustmentRequestResponse GetBillingAdjustmentRequest(GetBillingAdjustmentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingAdjustmentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingAdjustmentRequestResponseUnmarshaller.Instance;

            return Invoke<GetBillingAdjustmentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves detailed information about a specific billing adjustment request. Sellers
        /// (proposers) can use this operation to view the status and details of a billing adjustment
        /// request they submitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingAdjustmentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetBillingAdjustmentRequest">REST API Reference for GetBillingAdjustmentRequest Operation</seealso>
        public virtual Task<GetBillingAdjustmentRequestResponse> GetBillingAdjustmentRequestAsync(GetBillingAdjustmentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBillingAdjustmentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBillingAdjustmentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<GetBillingAdjustmentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists agreement approvals available to you as a buyer. Use <c>REQUESTER</c> as the
        /// <c>partyType</c> to list the agreement approvals that your account started. Use <c>AWS_ORGANIZATION_ADMIN</c>
        /// to list the agreement approvals in your AWS organization, if your account is the management
        /// account or a delegated administrator of the organization. You can filter the results
        /// by agreement request, approval type, and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementApprovals service method.</param>
        /// <returns>The response from the ListAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementApprovals">REST API Reference for ListAgreementApprovals Operation</seealso>
        public virtual ListAgreementApprovalsResponse ListAgreementApprovals(ListAgreementApprovalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementApprovalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementApprovalsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementApprovalsResponse>(request, options);
        }
#else
        internal virtual ListAgreementApprovalsResponse ListAgreementApprovals(ListAgreementApprovalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementApprovalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementApprovalsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementApprovalsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists agreement approvals available to you as a buyer. Use <c>REQUESTER</c> as the
        /// <c>partyType</c> to list the agreement approvals that your account started. Use <c>AWS_ORGANIZATION_ADMIN</c>
        /// to list the agreement approvals in your AWS organization, if your account is the management
        /// account or a delegated administrator of the organization. You can filter the results
        /// by agreement request, approval type, and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementApprovals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementApprovals">REST API Reference for ListAgreementApprovals Operation</seealso>
        public virtual Task<ListAgreementApprovalsResponse> ListAgreementApprovalsAsync(ListAgreementApprovalsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementApprovalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementApprovalsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgreementApprovalsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists agreement cancellation requests available to you as a seller or buyer. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to find cancellation
        /// requests by specifying their party type and applying optional filters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCancellationRequests service method.</param>
        /// <returns>The response from the ListAgreementCancellationRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCancellationRequests">REST API Reference for ListAgreementCancellationRequests Operation</seealso>
        public virtual ListAgreementCancellationRequestsResponse ListAgreementCancellationRequests(ListAgreementCancellationRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementCancellationRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementCancellationRequestsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementCancellationRequestsResponse>(request, options);
        }
#else
        internal virtual ListAgreementCancellationRequestsResponse ListAgreementCancellationRequests(ListAgreementCancellationRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementCancellationRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementCancellationRequestsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementCancellationRequestsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists agreement cancellation requests available to you as a seller or buyer. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to find cancellation
        /// requests by specifying their party type and applying optional filters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCancellationRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementCancellationRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCancellationRequests">REST API Reference for ListAgreementCancellationRequests Operation</seealso>
        public virtual Task<ListAgreementCancellationRequestsResponse> ListAgreementCancellationRequestsAsync(ListAgreementCancellationRequestsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementCancellationRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementCancellationRequestsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgreementCancellationRequestsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows acceptors to view charges and purchase orders that are associated with an agreement.
        /// The response includes details about all charges regardless of whether a purchase order
        /// is linked to each charge.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCharges service method.</param>
        /// <returns>The response from the ListAgreementCharges service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCharges">REST API Reference for ListAgreementCharges Operation</seealso>
        public virtual ListAgreementChargesResponse ListAgreementCharges(ListAgreementChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementChargesResponseUnmarshaller.Instance;

            return Invoke<ListAgreementChargesResponse>(request, options);
        }
#else
        internal virtual ListAgreementChargesResponse ListAgreementCharges(ListAgreementChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementChargesResponseUnmarshaller.Instance;

            return Invoke<ListAgreementChargesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows acceptors to view charges and purchase orders that are associated with an agreement.
        /// The response includes details about all charges regardless of whether a purchase order
        /// is linked to each charge.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCharges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementCharges service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCharges">REST API Reference for ListAgreementCharges Operation</seealso>
        public virtual Task<ListAgreementChargesResponse> ListAgreementChargesAsync(ListAgreementChargesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementChargesResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgreementChargesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to retrieve aggregated billing data from AWS Marketplace
        /// agreements using flexible grouping. Supports invoice-level aggregation with filtering
        /// by billing period, invoice type, and issued date.
        /// 
        ///  <note> 
        /// <para>
        /// The <c>groupBy</c> parameter is required and supports only <c>INVOICE_ID</c> as a
        /// value. The <c>agreementId</c> parameter is required.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementInvoiceLineItems service method.</param>
        /// <returns>The response from the ListAgreementInvoiceLineItems service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementInvoiceLineItems">REST API Reference for ListAgreementInvoiceLineItems Operation</seealso>
        public virtual ListAgreementInvoiceLineItemsResponse ListAgreementInvoiceLineItems(ListAgreementInvoiceLineItemsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementInvoiceLineItemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementInvoiceLineItemsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementInvoiceLineItemsResponse>(request, options);
        }
#else
        internal virtual ListAgreementInvoiceLineItemsResponse ListAgreementInvoiceLineItems(ListAgreementInvoiceLineItemsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementInvoiceLineItemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementInvoiceLineItemsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementInvoiceLineItemsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows sellers (proposers) to retrieve aggregated billing data from AWS Marketplace
        /// agreements using flexible grouping. Supports invoice-level aggregation with filtering
        /// by billing period, invoice type, and issued date.
        /// 
        ///  <note> 
        /// <para>
        /// The <c>groupBy</c> parameter is required and supports only <c>INVOICE_ID</c> as a
        /// value. The <c>agreementId</c> parameter is required.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementInvoiceLineItems service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementInvoiceLineItems service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementInvoiceLineItems">REST API Reference for ListAgreementInvoiceLineItems Operation</seealso>
        public virtual Task<ListAgreementInvoiceLineItemsResponse> ListAgreementInvoiceLineItemsAsync(ListAgreementInvoiceLineItemsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementInvoiceLineItemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementInvoiceLineItemsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgreementInvoiceLineItemsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists payment requests available to you as a seller or buyer. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to find payment requests by specifying
        /// their party type and applying optional parameters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided. Pagination is supported through <c>maxResults</c>
        /// (1-50, default 50) and <c>nextToken</c> parameters.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementPaymentRequests service method.</param>
        /// <returns>The response from the ListAgreementPaymentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementPaymentRequests">REST API Reference for ListAgreementPaymentRequests Operation</seealso>
        public virtual ListAgreementPaymentRequestsResponse ListAgreementPaymentRequests(ListAgreementPaymentRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementPaymentRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementPaymentRequestsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementPaymentRequestsResponse>(request, options);
        }
#else
        internal virtual ListAgreementPaymentRequestsResponse ListAgreementPaymentRequests(ListAgreementPaymentRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementPaymentRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementPaymentRequestsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementPaymentRequestsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists payment requests available to you as a seller or buyer. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to find payment requests by specifying
        /// their party type and applying optional parameters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided. Pagination is supported through <c>maxResults</c>
        /// (1-50, default 50) and <c>nextToken</c> parameters.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementPaymentRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementPaymentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementPaymentRequests">REST API Reference for ListAgreementPaymentRequests Operation</seealso>
        public virtual Task<ListAgreementPaymentRequestsResponse> ListAgreementPaymentRequestsAsync(ListAgreementPaymentRequestsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementPaymentRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementPaymentRequestsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgreementPaymentRequestsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists agreement requests available to you as a buyer (acceptor). You can filter the
        /// results by <c>catalog</c>, <c>status</c>, and <c>resourceId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementRequests service method.</param>
        /// <returns>The response from the ListAgreementRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementRequests">REST API Reference for ListAgreementRequests Operation</seealso>
        public virtual ListAgreementRequestsResponse ListAgreementRequests(ListAgreementRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementRequestsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementRequestsResponse>(request, options);
        }
#else
        internal virtual ListAgreementRequestsResponse ListAgreementRequests(ListAgreementRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementRequestsResponseUnmarshaller.Instance;

            return Invoke<ListAgreementRequestsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists agreement requests available to you as a buyer (acceptor). You can filter the
        /// results by <c>catalog</c>, <c>status</c>, and <c>resourceId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementRequests">REST API Reference for ListAgreementRequests Operation</seealso>
        public virtual Task<ListAgreementRequestsResponse> ListAgreementRequestsAsync(ListAgreementRequestsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAgreementRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAgreementRequestsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAgreementRequestsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists billing adjustment requests for a specific agreement. Sellers (proposers) can
        /// use this operation to view all billing adjustment requests associated with an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingAdjustmentRequests service method.</param>
        /// <returns>The response from the ListBillingAdjustmentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListBillingAdjustmentRequests">REST API Reference for ListBillingAdjustmentRequests Operation</seealso>
        public virtual ListBillingAdjustmentRequestsResponse ListBillingAdjustmentRequests(ListBillingAdjustmentRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingAdjustmentRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingAdjustmentRequestsResponseUnmarshaller.Instance;

            return Invoke<ListBillingAdjustmentRequestsResponse>(request, options);
        }
#else
        internal virtual ListBillingAdjustmentRequestsResponse ListBillingAdjustmentRequests(ListBillingAdjustmentRequestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingAdjustmentRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingAdjustmentRequestsResponseUnmarshaller.Instance;

            return Invoke<ListBillingAdjustmentRequestsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists billing adjustment requests for a specific agreement. Sellers (proposers) can
        /// use this operation to view all billing adjustment requests associated with an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingAdjustmentRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBillingAdjustmentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListBillingAdjustmentRequests">REST API Reference for ListBillingAdjustmentRequests Operation</seealso>
        public virtual Task<ListBillingAdjustmentRequestsResponse> ListBillingAdjustmentRequestsAsync(ListBillingAdjustmentRequestsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBillingAdjustmentRequestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBillingAdjustmentRequestsResponseUnmarshaller.Instance;

            return InvokeAsync<ListBillingAdjustmentRequestsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to reject an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once rejected,
        /// the agreement approval and its agreement request transition to <c>REJECTED</c> status.
        /// You must provide a reason for the rejection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementApproval service method.</param>
        /// <returns>The response from the RejectAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementApproval">REST API Reference for RejectAgreementApproval Operation</seealso>
        public virtual RejectAgreementApprovalResponse RejectAgreementApproval(RejectAgreementApprovalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementApprovalResponseUnmarshaller.Instance;

            return Invoke<RejectAgreementApprovalResponse>(request, options);
        }
#else
        internal virtual RejectAgreementApprovalResponse RejectAgreementApproval(RejectAgreementApprovalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementApprovalResponseUnmarshaller.Instance;

            return Invoke<RejectAgreementApprovalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to reject an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once rejected,
        /// the agreement approval and its agreement request transition to <c>REJECTED</c> status.
        /// You must provide a reason for the rejection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementApproval">REST API Reference for RejectAgreementApproval Operation</seealso>
        public virtual Task<RejectAgreementApprovalResponse> RejectAgreementApprovalAsync(RejectAgreementApprovalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementApprovalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementApprovalResponseUnmarshaller.Instance;

            return InvokeAsync<RejectAgreementApprovalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to reject a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the cancellation request transitions to <c>REJECTED</c> status
        /// and the agreement remains active. Buyers must provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementCancellationRequest service method.</param>
        /// <returns>The response from the RejectAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementCancellationRequest">REST API Reference for RejectAgreementCancellationRequest Operation</seealso>
        public virtual RejectAgreementCancellationRequestResponse RejectAgreementCancellationRequest(RejectAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<RejectAgreementCancellationRequestResponse>(request, options);
        }
#else
        internal virtual RejectAgreementCancellationRequestResponse RejectAgreementCancellationRequest(RejectAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<RejectAgreementCancellationRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows buyers (acceptors) to reject a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the cancellation request transitions to <c>REJECTED</c> status
        /// and the agreement remains active. Buyers must provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementCancellationRequest">REST API Reference for RejectAgreementCancellationRequest Operation</seealso>
        public virtual Task<RejectAgreementCancellationRequestResponse> RejectAgreementCancellationRequestAsync(RejectAgreementCancellationRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementCancellationRequestResponseUnmarshaller.Instance;

            return InvokeAsync<RejectAgreementCancellationRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to reject a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the payment request transitions to <c>REJECTED</c> status and
        /// cannot be accepted. Buyers can optionally provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementPaymentRequest service method.</param>
        /// <returns>The response from the RejectAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementPaymentRequest">REST API Reference for RejectAgreementPaymentRequest Operation</seealso>
        public virtual RejectAgreementPaymentRequestResponse RejectAgreementPaymentRequest(RejectAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<RejectAgreementPaymentRequestResponse>(request, options);
        }
#else
        internal virtual RejectAgreementPaymentRequestResponse RejectAgreementPaymentRequest(RejectAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<RejectAgreementPaymentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows buyers (acceptors) to reject a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the payment request transitions to <c>REJECTED</c> status and
        /// cannot be accepted. Buyers can optionally provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementPaymentRequest">REST API Reference for RejectAgreementPaymentRequest Operation</seealso>
        public virtual Task<RejectAgreementPaymentRequestResponse> RejectAgreementPaymentRequestAsync(RejectAgreementPaymentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectAgreementPaymentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<RejectAgreementPaymentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Searches across all agreements that a proposer or an acceptor has in AWS Marketplace.
        /// The search returns a list of agreements with basic agreement information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgreements service method.</param>
        /// <returns>The response from the SearchAgreements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SearchAgreements">REST API Reference for SearchAgreements Operation</seealso>
        public virtual SearchAgreementsResponse SearchAgreements(SearchAgreementsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchAgreementsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchAgreementsResponseUnmarshaller.Instance;

            return Invoke<SearchAgreementsResponse>(request, options);
        }
#else
        internal virtual SearchAgreementsResponse SearchAgreements(SearchAgreementsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchAgreementsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchAgreementsResponseUnmarshaller.Instance;

            return Invoke<SearchAgreementsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Searches across all agreements that a proposer or an acceptor has in AWS Marketplace.
        /// The search returns a list of agreements with basic agreement information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgreements service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchAgreements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SearchAgreements">REST API Reference for SearchAgreements Operation</seealso>
        public virtual Task<SearchAgreementsResponse> SearchAgreementsAsync(SearchAgreementsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SearchAgreementsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SearchAgreementsResponseUnmarshaller.Instance;

            return InvokeAsync<SearchAgreementsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to submit a cancellation request for an active agreement.
        /// The cancellation request is created in <c>PENDING_APPROVAL</c> status, at which point
        /// the buyer can review it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementCancellationRequest service method.</param>
        /// <returns>The response from the SendAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementCancellationRequest">REST API Reference for SendAgreementCancellationRequest Operation</seealso>
        public virtual SendAgreementCancellationRequestResponse SendAgreementCancellationRequest(SendAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<SendAgreementCancellationRequestResponse>(request, options);
        }
#else
        internal virtual SendAgreementCancellationRequestResponse SendAgreementCancellationRequest(SendAgreementCancellationRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendAgreementCancellationRequestResponseUnmarshaller.Instance;

            return Invoke<SendAgreementCancellationRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows sellers (proposers) to submit a cancellation request for an active agreement.
        /// The cancellation request is created in <c>PENDING_APPROVAL</c> status, at which point
        /// the buyer can review it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SendAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementCancellationRequest">REST API Reference for SendAgreementCancellationRequest Operation</seealso>
        public virtual Task<SendAgreementCancellationRequestResponse> SendAgreementCancellationRequestAsync(SendAgreementCancellationRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendAgreementCancellationRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendAgreementCancellationRequestResponseUnmarshaller.Instance;

            return InvokeAsync<SendAgreementCancellationRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to submit a payment request to buyers (acceptors) for a
        /// specific charge amount for an agreement that includes a <c>VariablePaymentTerm</c>.
        /// The payment request is created in <c>PENDING_APPROVAL</c> status, at which point the
        /// buyer can accept or reject it.
        /// 
        ///  <note> 
        /// <para>
        /// The agreement must be active and have a <c>VariablePaymentTerm</c> to support payment
        /// requests. The <c>chargeAmount</c> must not exceed the remaining available balance
        /// under the <c>VariablePaymentTerm</c> <c>maxTotalChargeAmount</c>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementPaymentRequest service method.</param>
        /// <returns>The response from the SendAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementPaymentRequest">REST API Reference for SendAgreementPaymentRequest Operation</seealso>
        public virtual SendAgreementPaymentRequestResponse SendAgreementPaymentRequest(SendAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<SendAgreementPaymentRequestResponse>(request, options);
        }
#else
        internal virtual SendAgreementPaymentRequestResponse SendAgreementPaymentRequest(SendAgreementPaymentRequestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendAgreementPaymentRequestResponseUnmarshaller.Instance;

            return Invoke<SendAgreementPaymentRequestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows sellers (proposers) to submit a payment request to buyers (acceptors) for a
        /// specific charge amount for an agreement that includes a <c>VariablePaymentTerm</c>.
        /// The payment request is created in <c>PENDING_APPROVAL</c> status, at which point the
        /// buyer can accept or reject it.
        /// 
        ///  <note> 
        /// <para>
        /// The agreement must be active and have a <c>VariablePaymentTerm</c> to support payment
        /// requests. The <c>chargeAmount</c> must not exceed the remaining available balance
        /// under the <c>VariablePaymentTerm</c> <c>maxTotalChargeAmount</c>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SendAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementPaymentRequest">REST API Reference for SendAgreementPaymentRequest Operation</seealso>
        public virtual Task<SendAgreementPaymentRequestResponse> SendAgreementPaymentRequestAsync(SendAgreementPaymentRequestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendAgreementPaymentRequestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendAgreementPaymentRequestResponseUnmarshaller.Instance;

            return InvokeAsync<SendAgreementPaymentRequestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to start the approvals that their organization requires
        /// for an agreement request. You start one agreement approval for each approval plan
        /// that you specify. Use <c>GetAgreementRequestApprovalPlans</c> to retrieve the approval
        /// plans of the agreement request. Once the agreement approvals start, the agreement
        /// request transitions to <c>PENDING_APPROVAL</c> status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAgreementApprovals service method.</param>
        /// <returns>The response from the StartAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/StartAgreementApprovals">REST API Reference for StartAgreementApprovals Operation</seealso>
        public virtual StartAgreementApprovalsResponse StartAgreementApprovals(StartAgreementApprovalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAgreementApprovalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAgreementApprovalsResponseUnmarshaller.Instance;

            return Invoke<StartAgreementApprovalsResponse>(request, options);
        }
#else
        internal virtual StartAgreementApprovalsResponse StartAgreementApprovals(StartAgreementApprovalsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAgreementApprovalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAgreementApprovalsResponseUnmarshaller.Instance;

            return Invoke<StartAgreementApprovalsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows buyers (acceptors) to start the approvals that their organization requires
        /// for an agreement request. You start one agreement approval for each approval plan
        /// that you specify. Use <c>GetAgreementRequestApprovalPlans</c> to retrieve the approval
        /// plans of the agreement request. Once the agreement approvals start, the agreement
        /// request transitions to <c>PENDING_APPROVAL</c> status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAgreementApprovals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/StartAgreementApprovals">REST API Reference for StartAgreementApprovals Operation</seealso>
        public virtual Task<StartAgreementApprovalsResponse> StartAgreementApprovalsAsync(StartAgreementApprovalsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAgreementApprovalsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAgreementApprovalsResponseUnmarshaller.Instance;

            return InvokeAsync<StartAgreementApprovalsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Allows acceptors to associate purchase orders with agreement charges after an agreement
        /// is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePurchaseOrders service method.</param>
        /// <returns>The response from the UpdatePurchaseOrders service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/UpdatePurchaseOrders">REST API Reference for UpdatePurchaseOrders Operation</seealso>
        public virtual UpdatePurchaseOrdersResponse UpdatePurchaseOrders(UpdatePurchaseOrdersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePurchaseOrdersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePurchaseOrdersResponseUnmarshaller.Instance;

            return Invoke<UpdatePurchaseOrdersResponse>(request, options);
        }
#else
        internal virtual UpdatePurchaseOrdersResponse UpdatePurchaseOrders(UpdatePurchaseOrdersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePurchaseOrdersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePurchaseOrdersResponseUnmarshaller.Instance;

            return Invoke<UpdatePurchaseOrdersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Allows acceptors to associate purchase orders with agreement charges after an agreement
        /// is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePurchaseOrders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePurchaseOrders service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/UpdatePurchaseOrders">REST API Reference for UpdatePurchaseOrders Operation</seealso>
        public virtual Task<UpdatePurchaseOrdersResponse> UpdatePurchaseOrdersAsync(UpdatePurchaseOrdersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePurchaseOrdersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePurchaseOrdersResponseUnmarshaller.Instance;

            return InvokeAsync<UpdatePurchaseOrdersResponse>(request, options, cancellationToken);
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
