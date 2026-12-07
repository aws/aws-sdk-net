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
using Amazon.Continuum.Model;
using Amazon.Continuum.Model.Internal.MarshallTransformations;
using Amazon.Continuum.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Continuum
{
    /// <summary>
    /// <para>Implementation for accessing Continuum</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS Continuum finds, validates, prioritizes, and remediates code vulnerabilities across
    /// the source repositories and AWS resources in your environments.
    /// </summary>
    public partial class AmazonContinuumClient : AmazonServiceClient, IAmazonContinuum
    {
        private static IServiceMetadata serviceMetadata = new AmazonContinuumMetadata();
        private IContinuumPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IContinuumPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new ContinuumPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonContinuumClient with the credentials loaded from the application's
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
        public AmazonContinuumClient() : base(new AmazonContinuumConfig()) { }

        /// <summary>
        /// Constructs AmazonContinuumClient with the credentials loaded from the application's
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
        public AmazonContinuumClient(RegionEndpoint region) : base(new AmazonContinuumConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonContinuumClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonContinuumClient Configuration Object</param>
        public AmazonContinuumClient(AmazonContinuumConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonContinuumClient(AWSCredentials credentials)
            : this(credentials, new AmazonContinuumConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonContinuumClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonContinuumConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Credentials and an
        /// AmazonContinuumClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonContinuumClient Configuration Object</param>
        public AmazonContinuumClient(AWSCredentials credentials, AmazonContinuumConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonContinuumClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonContinuumConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonContinuumClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonContinuumConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonContinuumClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonContinuumClient Configuration Object</param>
        public AmazonContinuumClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonContinuumConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonContinuumClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonContinuumConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonContinuumClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonContinuumConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonContinuumClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonContinuumClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonContinuumClient Configuration Object</param>
        public AmazonContinuumClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonContinuumConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonContinuumEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonContinuumAuthSchemeHandler());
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
        /// Associates one Collector with this Environment and configures the customer role Continuum
        /// uses to authorize access to associated Collector data. The caller must have permission
        /// on the Environment and permission to pass the role. Continuum assumes the supplied
        /// role and calls GetCollectorDataAccessAuthorization on the requested Collector; only
        /// a successful authorization response permits the association. The caller does not need
        /// Collector data-access permission. The Environment retains its other Collector associations.
        /// Calling again with an existing association is safe and does not create a duplicate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCollector service method.</param>
        /// <returns>The response from the AssociateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/AssociateCollector">REST API Reference for AssociateCollector Operation</seealso>
        public virtual AssociateCollectorResponse AssociateCollector(AssociateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCollectorResponseUnmarshaller.Instance;

            return Invoke<AssociateCollectorResponse>(request, options);
        }
#else
        internal virtual AssociateCollectorResponse AssociateCollector(AssociateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCollectorResponseUnmarshaller.Instance;

            return Invoke<AssociateCollectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates one Collector with this Environment and configures the customer role Continuum
        /// uses to authorize access to associated Collector data. The caller must have permission
        /// on the Environment and permission to pass the role. Continuum assumes the supplied
        /// role and calls GetCollectorDataAccessAuthorization on the requested Collector; only
        /// a successful authorization response permits the association. The caller does not need
        /// Collector data-access permission. The Environment retains its other Collector associations.
        /// Calling again with an existing association is safe and does not create a duplicate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCollector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/AssociateCollector">REST API Reference for AssociateCollector Operation</seealso>
        public virtual Task<AssociateCollectorResponse> AssociateCollectorAsync(AssociateCollectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCollectorResponseUnmarshaller.Instance;

            return InvokeAsync<AssociateCollectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Ingests a customer-supplied security finding into an environment. Continuum validates
        /// the document synchronously against the required overlay fields for the declared format;
        /// invalid documents are rejected with a ValidationException. The maximum accepted document
        /// size is 256 KB. The environment must have a source configured, and the finding must
        /// identify a code location so Continuum can tie it to a repository in the environment's
        /// build. Continuum assigns a findingId and stores the verbatim document. When no successful
        /// build yet contains the finding's repository, the finding stays SUBMITTED until the
        /// next successful build; if that build does not contain it either, the finding is DISCARDED
        /// with discardReason SOURCE_REPO_NOT_FOUND.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCodeFinding service method.</param>
        /// <returns>The response from the CreateCodeFinding service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateCodeFinding">REST API Reference for CreateCodeFinding Operation</seealso>
        public virtual CreateCodeFindingResponse CreateCodeFinding(CreateCodeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCodeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCodeFindingResponseUnmarshaller.Instance;

            return Invoke<CreateCodeFindingResponse>(request, options);
        }
#else
        internal virtual CreateCodeFindingResponse CreateCodeFinding(CreateCodeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCodeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCodeFindingResponseUnmarshaller.Instance;

            return Invoke<CreateCodeFindingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Ingests a customer-supplied security finding into an environment. Continuum validates
        /// the document synchronously against the required overlay fields for the declared format;
        /// invalid documents are rejected with a ValidationException. The maximum accepted document
        /// size is 256 KB. The environment must have a source configured, and the finding must
        /// identify a code location so Continuum can tie it to a repository in the environment's
        /// build. Continuum assigns a findingId and stores the verbatim document. When no successful
        /// build yet contains the finding's repository, the finding stays SUBMITTED until the
        /// next successful build; if that build does not contain it either, the finding is DISCARDED
        /// with discardReason SOURCE_REPO_NOT_FOUND.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCodeFinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCodeFinding service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateCodeFinding">REST API Reference for CreateCodeFinding Operation</seealso>
        public virtual Task<CreateCodeFindingResponse> CreateCodeFindingAsync(CreateCodeFindingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCodeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCodeFindingResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCodeFindingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an explicit scan request for one environment. CP creates durable work before
        /// any queue delivery occurs. Retrying a request that succeeded, with the same clientToken
        /// on the same environment, returns the original scan instead of starting another one.
        /// Token handling is not yet atomic: requests with the same token that run at the same
        /// time, or a retry after a request that failed partway through, can leave an additional
        /// scan, which may end in the FAILED state with a message that it was superseded. Deleting
        /// the environment makes its tokens unusable; a later request with one of them returns
        /// ResourceNotFoundException. Each environment can have a limited number of scans in
        /// progress at the same time. Once that limit is enforced, a request that would exceed
        /// it returns ServiceQuotaExceededException; wait for a scan to finish (ListCodeScans
        /// shows each scan's status), then retry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCodeScan service method.</param>
        /// <returns>The response from the CreateCodeScan service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateCodeScan">REST API Reference for CreateCodeScan Operation</seealso>
        public virtual CreateCodeScanResponse CreateCodeScan(CreateCodeScanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCodeScanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCodeScanResponseUnmarshaller.Instance;

            return Invoke<CreateCodeScanResponse>(request, options);
        }
#else
        internal virtual CreateCodeScanResponse CreateCodeScan(CreateCodeScanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCodeScanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCodeScanResponseUnmarshaller.Instance;

            return Invoke<CreateCodeScanResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an explicit scan request for one environment. CP creates durable work before
        /// any queue delivery occurs. Retrying a request that succeeded, with the same clientToken
        /// on the same environment, returns the original scan instead of starting another one.
        /// Token handling is not yet atomic: requests with the same token that run at the same
        /// time, or a retry after a request that failed partway through, can leave an additional
        /// scan, which may end in the FAILED state with a message that it was superseded. Deleting
        /// the environment makes its tokens unusable; a later request with one of them returns
        /// ResourceNotFoundException. Each environment can have a limited number of scans in
        /// progress at the same time. Once that limit is enforced, a request that would exceed
        /// it returns ServiceQuotaExceededException; wait for a scan to finish (ListCodeScans
        /// shows each scan's status), then retry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCodeScan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCodeScan service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateCodeScan">REST API Reference for CreateCodeScan Operation</seealso>
        public virtual Task<CreateCodeScanResponse> CreateCodeScanAsync(CreateCodeScanRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCodeScanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCodeScanResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCodeScanResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates the Collector for the caller's account. Provisions an AWS Config service-linked
        /// recorder using the caller's federated access session and begins recording infrastructure
        /// changes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCollector service method.</param>
        /// <returns>The response from the CreateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateCollector">REST API Reference for CreateCollector Operation</seealso>
        public virtual CreateCollectorResponse CreateCollector(CreateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCollectorResponseUnmarshaller.Instance;

            return Invoke<CreateCollectorResponse>(request, options);
        }
#else
        internal virtual CreateCollectorResponse CreateCollector(CreateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCollectorResponseUnmarshaller.Instance;

            return Invoke<CreateCollectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates the Collector for the caller's account. Provisions an AWS Config service-linked
        /// recorder using the caller's federated access session and begins recording infrastructure
        /// changes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCollector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateCollector">REST API Reference for CreateCollector Operation</seealso>
        public virtual Task<CreateCollectorResponse> CreateCollectorAsync(CreateCollectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCollectorResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCollectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an environment and starts its validation and any requested provisioning. Storage
        /// provisioning and dependency checks may continue after the initial 201 response; use
        /// GetEnvironment to observe completion.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <returns>The response from the CreateEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        public virtual CreateEnvironmentResponse CreateEnvironment(CreateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<CreateEnvironmentResponse>(request, options);
        }
#else
        internal virtual CreateEnvironmentResponse CreateEnvironment(CreateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<CreateEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an environment and starts its validation and any requested provisioning. Storage
        /// provisioning and dependency checks may continue after the initial 201 response; use
        /// GetEnvironment to observe completion.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        public virtual Task<CreateEnvironmentResponse> CreateEnvironmentAsync(CreateEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a Continuum Integration. The ContinuumControlPlane adapter Lambda forwards
        /// the API Gateway event (customer identity + FAS) to HoFES, which executes this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegration service method.</param>
        /// <returns>The response from the CreateIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateIntegration">REST API Reference for CreateIntegration Operation</seealso>
        public virtual CreateIntegrationResponse CreateIntegration(CreateIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationResponseUnmarshaller.Instance;

            return Invoke<CreateIntegrationResponse>(request, options);
        }
#else
        internal virtual CreateIntegrationResponse CreateIntegration(CreateIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationResponseUnmarshaller.Instance;

            return Invoke<CreateIntegrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a Continuum Integration. The ContinuumControlPlane adapter Lambda forwards
        /// the API Gateway event (customer identity + FAS) to HoFES, which executes this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Request a quota increase or reduce your
        /// usage, then try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateIntegration">REST API Reference for CreateIntegration Operation</seealso>
        public virtual Task<CreateIntegrationResponse> CreateIntegrationAsync(CreateIntegrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateIntegrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Evaluates one package against the service-managed malicious-package baseline and the
        /// calling account's policies, and records an immutable decision. Call it before installing
        /// a package to learn whether to allow or deny it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePackageDecision service method.</param>
        /// <returns>The response from the CreatePackageDecision service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreatePackageDecision">REST API Reference for CreatePackageDecision Operation</seealso>
        public virtual CreatePackageDecisionResponse CreatePackageDecision(CreatePackageDecisionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePackageDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePackageDecisionResponseUnmarshaller.Instance;

            return Invoke<CreatePackageDecisionResponse>(request, options);
        }
#else
        internal virtual CreatePackageDecisionResponse CreatePackageDecision(CreatePackageDecisionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePackageDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePackageDecisionResponseUnmarshaller.Instance;

            return Invoke<CreatePackageDecisionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Evaluates one package against the service-managed malicious-package baseline and the
        /// calling account's policies, and records an immutable decision. Call it before installing
        /// a package to learn whether to allow or deny it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePackageDecision service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePackageDecision service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreatePackageDecision">REST API Reference for CreatePackageDecision Operation</seealso>
        public virtual Task<CreatePackageDecisionResponse> CreatePackageDecisionAsync(CreatePackageDecisionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePackageDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePackageDecisionResponseUnmarshaller.Instance;

            return InvokeAsync<CreatePackageDecisionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a Supply Chain policy in the calling account and Region. A policy holds up
        /// to five deny rules, which CreatePackageDecision evaluates for every package.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSupplyChainPolicy service method.</param>
        /// <returns>The response from the CreateSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateSupplyChainPolicy">REST API Reference for CreateSupplyChainPolicy Operation</seealso>
        public virtual CreateSupplyChainPolicyResponse CreateSupplyChainPolicy(CreateSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<CreateSupplyChainPolicyResponse>(request, options);
        }
#else
        internal virtual CreateSupplyChainPolicyResponse CreateSupplyChainPolicy(CreateSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<CreateSupplyChainPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a Supply Chain policy in the calling account and Region. A policy holds up
        /// to five deny rules, which CreatePackageDecision evaluates for every package.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSupplyChainPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateSupplyChainPolicy">REST API Reference for CreateSupplyChainPolicy Operation</seealso>
        public virtual Task<CreateSupplyChainPolicyResponse> CreateSupplyChainPolicyAsync(CreateSupplyChainPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSupplyChainPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<CreateSupplyChainPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a policy exception that suppresses specific rules of one policy, customer-managed
        /// or service-managed, for packages that match a package identity, until the exception
        /// expires. An exception never produces an allow decision on its own.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSupplyChainPolicyException service method.</param>
        /// <returns>The response from the CreateSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateSupplyChainPolicyException">REST API Reference for CreateSupplyChainPolicyException Operation</seealso>
        public virtual CreateSupplyChainPolicyExceptionResponse CreateSupplyChainPolicyException(CreateSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<CreateSupplyChainPolicyExceptionResponse>(request, options);
        }
#else
        internal virtual CreateSupplyChainPolicyExceptionResponse CreateSupplyChainPolicyException(CreateSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<CreateSupplyChainPolicyExceptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a policy exception that suppresses specific rules of one policy, customer-managed
        /// or service-managed, for packages that match a package identity, until the exception
        /// expires. An exception never produces an allow decision on its own.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSupplyChainPolicyException service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/CreateSupplyChainPolicyException">REST API Reference for CreateSupplyChainPolicyException Operation</seealso>
        public virtual Task<CreateSupplyChainPolicyExceptionResponse> CreateSupplyChainPolicyExceptionAsync(CreateSupplyChainPolicyExceptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateSupplyChainPolicyExceptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the Collector for the caller's account. The Collector first enters PENDING_DELETION,
        /// then the service removes its schedule, AWS Config service-linked recorder, versioned
        /// S3 bucket, KMS key, and persisted record.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCollector service method.</param>
        /// <returns>The response from the DeleteCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteCollector">REST API Reference for DeleteCollector Operation</seealso>
        public virtual DeleteCollectorResponse DeleteCollector(DeleteCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCollectorResponseUnmarshaller.Instance;

            return Invoke<DeleteCollectorResponse>(request, options);
        }
#else
        internal virtual DeleteCollectorResponse DeleteCollector(DeleteCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCollectorResponseUnmarshaller.Instance;

            return Invoke<DeleteCollectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the Collector for the caller's account. The Collector first enters PENDING_DELETION,
        /// then the service removes its schedule, AWS Config service-linked recorder, versioned
        /// S3 bucket, KMS key, and persisted record.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCollector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteCollector">REST API Reference for DeleteCollector Operation</seealso>
        public virtual Task<DeleteCollectorResponse> DeleteCollectorAsync(DeleteCollectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCollectorResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCollectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an environment and its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        public virtual DeleteEnvironmentResponse DeleteEnvironment(DeleteEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentResponse>(request, options);
        }
#else
        internal virtual DeleteEnvironmentResponse DeleteEnvironment(DeleteEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an environment and its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        public virtual Task<DeleteEnvironmentResponse> DeleteEnvironmentAsync(DeleteEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a Continuum integration owned by the forwarded customer account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegration service method.</param>
        /// <returns>The response from the DeleteIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteIntegration">REST API Reference for DeleteIntegration Operation</seealso>
        public virtual DeleteIntegrationResponse DeleteIntegration(DeleteIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationResponseUnmarshaller.Instance;

            return Invoke<DeleteIntegrationResponse>(request, options);
        }
#else
        internal virtual DeleteIntegrationResponse DeleteIntegration(DeleteIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationResponseUnmarshaller.Instance;

            return Invoke<DeleteIntegrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a Continuum integration owned by the forwarded customer account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteIntegration">REST API Reference for DeleteIntegration Operation</seealso>
        public virtual Task<DeleteIntegrationResponse> DeleteIntegrationAsync(DeleteIntegrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteIntegrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a policy and every policy exception that references it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSupplyChainPolicy service method.</param>
        /// <returns>The response from the DeleteSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteSupplyChainPolicy">REST API Reference for DeleteSupplyChainPolicy Operation</seealso>
        public virtual DeleteSupplyChainPolicyResponse DeleteSupplyChainPolicy(DeleteSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteSupplyChainPolicyResponse>(request, options);
        }
#else
        internal virtual DeleteSupplyChainPolicyResponse DeleteSupplyChainPolicy(DeleteSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteSupplyChainPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a policy and every policy exception that references it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSupplyChainPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteSupplyChainPolicy">REST API Reference for DeleteSupplyChainPolicy Operation</seealso>
        public virtual Task<DeleteSupplyChainPolicyResponse> DeleteSupplyChainPolicyAsync(DeleteSupplyChainPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSupplyChainPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteSupplyChainPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a policy exception. Subsequent decisions no longer consider this exception.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSupplyChainPolicyException service method.</param>
        /// <returns>The response from the DeleteSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteSupplyChainPolicyException">REST API Reference for DeleteSupplyChainPolicyException Operation</seealso>
        public virtual DeleteSupplyChainPolicyExceptionResponse DeleteSupplyChainPolicyException(DeleteSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<DeleteSupplyChainPolicyExceptionResponse>(request, options);
        }
#else
        internal virtual DeleteSupplyChainPolicyExceptionResponse DeleteSupplyChainPolicyException(DeleteSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<DeleteSupplyChainPolicyExceptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a policy exception. Subsequent decisions no longer consider this exception.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSupplyChainPolicyException service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DeleteSupplyChainPolicyException">REST API Reference for DeleteSupplyChainPolicyException Operation</seealso>
        public virtual Task<DeleteSupplyChainPolicyExceptionResponse> DeleteSupplyChainPolicyExceptionAsync(DeleteSupplyChainPolicyExceptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteSupplyChainPolicyExceptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes one Collector association from this Environment, preserving its other associations.
        /// The stored Collector data-access role is cleared when no Collector associations remain.
        /// The Environment owner must have permission to disassociate. A current Collector access
        /// grant is not required, and the Collector does not need to remain active or present,
        /// so stale or revoked associations can be cleaned up.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCollector service method.</param>
        /// <returns>The response from the DisassociateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DisassociateCollector">REST API Reference for DisassociateCollector Operation</seealso>
        public virtual DisassociateCollectorResponse DisassociateCollector(DisassociateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCollectorResponseUnmarshaller.Instance;

            return Invoke<DisassociateCollectorResponse>(request, options);
        }
#else
        internal virtual DisassociateCollectorResponse DisassociateCollector(DisassociateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCollectorResponseUnmarshaller.Instance;

            return Invoke<DisassociateCollectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes one Collector association from this Environment, preserving its other associations.
        /// The stored Collector data-access role is cleared when no Collector associations remain.
        /// The Environment owner must have permission to disassociate. A current Collector access
        /// grant is not required, and the Collector does not need to remain active or present,
        /// so stale or revoked associations can be cleaned up.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCollector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/DisassociateCollector">REST API Reference for DisassociateCollector Operation</seealso>
        public virtual Task<DisassociateCollectorResponse> DisassociateCollectorAsync(DisassociateCollectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCollectorResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateCollectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the current state and details of a finding.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeFinding service method.</param>
        /// <returns>The response from the GetCodeFinding service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeFinding">REST API Reference for GetCodeFinding Operation</seealso>
        public virtual GetCodeFindingResponse GetCodeFinding(GetCodeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeFindingResponseUnmarshaller.Instance;

            return Invoke<GetCodeFindingResponse>(request, options);
        }
#else
        internal virtual GetCodeFindingResponse GetCodeFinding(GetCodeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeFindingResponseUnmarshaller.Instance;

            return Invoke<GetCodeFindingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the current state and details of a finding.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeFinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCodeFinding service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeFinding">REST API Reference for GetCodeFinding Operation</seealso>
        public virtual Task<GetCodeFindingResponse> GetCodeFindingAsync(GetCodeFindingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeFindingResponseUnmarshaller.Instance;

            return InvokeAsync<GetCodeFindingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the current state and details of an issue.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeIssue service method.</param>
        /// <returns>The response from the GetCodeIssue service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeIssue">REST API Reference for GetCodeIssue Operation</seealso>
        public virtual GetCodeIssueResponse GetCodeIssue(GetCodeIssueRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeIssueRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeIssueResponseUnmarshaller.Instance;

            return Invoke<GetCodeIssueResponse>(request, options);
        }
#else
        internal virtual GetCodeIssueResponse GetCodeIssue(GetCodeIssueRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeIssueRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeIssueResponseUnmarshaller.Instance;

            return Invoke<GetCodeIssueResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the current state and details of an issue.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeIssue service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCodeIssue service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeIssue">REST API Reference for GetCodeIssue Operation</seealso>
        public virtual Task<GetCodeIssueResponse> GetCodeIssueAsync(GetCodeIssueRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeIssueRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeIssueResponseUnmarshaller.Instance;

            return InvokeAsync<GetCodeIssueResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves one immutable artifact attached to an issue, including its content.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeIssueArtifact service method.</param>
        /// <returns>The response from the GetCodeIssueArtifact service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeIssueArtifact">REST API Reference for GetCodeIssueArtifact Operation</seealso>
        public virtual GetCodeIssueArtifactResponse GetCodeIssueArtifact(GetCodeIssueArtifactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeIssueArtifactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeIssueArtifactResponseUnmarshaller.Instance;

            return Invoke<GetCodeIssueArtifactResponse>(request, options);
        }
#else
        internal virtual GetCodeIssueArtifactResponse GetCodeIssueArtifact(GetCodeIssueArtifactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeIssueArtifactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeIssueArtifactResponseUnmarshaller.Instance;

            return Invoke<GetCodeIssueArtifactResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves one immutable artifact attached to an issue, including its content.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeIssueArtifact service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCodeIssueArtifact service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeIssueArtifact">REST API Reference for GetCodeIssueArtifact Operation</seealso>
        public virtual Task<GetCodeIssueArtifactResponse> GetCodeIssueArtifactAsync(GetCodeIssueArtifactRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeIssueArtifactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeIssueArtifactResponseUnmarshaller.Instance;

            return InvokeAsync<GetCodeIssueArtifactResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves one customer-visible environment scan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeScan service method.</param>
        /// <returns>The response from the GetCodeScan service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeScan">REST API Reference for GetCodeScan Operation</seealso>
        public virtual GetCodeScanResponse GetCodeScan(GetCodeScanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeScanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeScanResponseUnmarshaller.Instance;

            return Invoke<GetCodeScanResponse>(request, options);
        }
#else
        internal virtual GetCodeScanResponse GetCodeScan(GetCodeScanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeScanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeScanResponseUnmarshaller.Instance;

            return Invoke<GetCodeScanResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves one customer-visible environment scan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCodeScan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCodeScan service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCodeScan">REST API Reference for GetCodeScan Operation</seealso>
        public virtual Task<GetCodeScanResponse> GetCodeScanAsync(GetCodeScanRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCodeScanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCodeScanResponseUnmarshaller.Instance;

            return InvokeAsync<GetCodeScanResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the current state of the Collector for the caller's account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCollector service method.</param>
        /// <returns>The response from the GetCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCollector">REST API Reference for GetCollector Operation</seealso>
        public virtual GetCollectorResponse GetCollector(GetCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCollectorResponseUnmarshaller.Instance;

            return Invoke<GetCollectorResponse>(request, options);
        }
#else
        internal virtual GetCollectorResponse GetCollector(GetCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCollectorResponseUnmarshaller.Instance;

            return Invoke<GetCollectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the current state of the Collector for the caller's account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCollector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCollector">REST API Reference for GetCollector Operation</seealso>
        public virtual Task<GetCollectorResponse> GetCollectorAsync(GetCollectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCollectorResponseUnmarshaller.Instance;

            return InvokeAsync<GetCollectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Authorizes an Environment's access to a Collector's data. Continuum calls this operation
        /// with the Environment's Collector data-access role before it reads the Collector's
        /// inventory, so grant continuum:GetCollectorDataAccessAuthorization to that role and,
        /// for a Collector in another account, in the Collector's resource policy. The operation
        /// evaluates the action against the exact Collector ARN and the Collector's current resource
        /// policy using IAM and the caller's authenticated request context, with environmentArn
        /// as the continuum:EnvironmentArn condition key. A successful request returns HTTP 200
        /// with no response members. If access is not granted, the operation returns AccessDeniedException
        /// without disclosing Collector existence, ownership, or the policy layer that denied
        /// access. The service does not reinterpret the policy using only an account ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCollectorDataAccessAuthorization service method.</param>
        /// <returns>The response from the GetCollectorDataAccessAuthorization service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCollectorDataAccessAuthorization">REST API Reference for GetCollectorDataAccessAuthorization Operation</seealso>
        public virtual GetCollectorDataAccessAuthorizationResponse GetCollectorDataAccessAuthorization(GetCollectorDataAccessAuthorizationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCollectorDataAccessAuthorizationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCollectorDataAccessAuthorizationResponseUnmarshaller.Instance;

            return Invoke<GetCollectorDataAccessAuthorizationResponse>(request, options);
        }
#else
        internal virtual GetCollectorDataAccessAuthorizationResponse GetCollectorDataAccessAuthorization(GetCollectorDataAccessAuthorizationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCollectorDataAccessAuthorizationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCollectorDataAccessAuthorizationResponseUnmarshaller.Instance;

            return Invoke<GetCollectorDataAccessAuthorizationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Authorizes an Environment's access to a Collector's data. Continuum calls this operation
        /// with the Environment's Collector data-access role before it reads the Collector's
        /// inventory, so grant continuum:GetCollectorDataAccessAuthorization to that role and,
        /// for a Collector in another account, in the Collector's resource policy. The operation
        /// evaluates the action against the exact Collector ARN and the Collector's current resource
        /// policy using IAM and the caller's authenticated request context, with environmentArn
        /// as the continuum:EnvironmentArn condition key. A successful request returns HTTP 200
        /// with no response members. If access is not granted, the operation returns AccessDeniedException
        /// without disclosing Collector existence, ownership, or the policy layer that denied
        /// access. The service does not reinterpret the policy using only an account ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCollectorDataAccessAuthorization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCollectorDataAccessAuthorization service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetCollectorDataAccessAuthorization">REST API Reference for GetCollectorDataAccessAuthorization Operation</seealso>
        public virtual Task<GetCollectorDataAccessAuthorizationResponse> GetCollectorDataAccessAuthorizationAsync(GetCollectorDataAccessAuthorizationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCollectorDataAccessAuthorizationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCollectorDataAccessAuthorizationResponseUnmarshaller.Instance;

            return InvokeAsync<GetCollectorDataAccessAuthorizationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the current state and configuration of an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <returns>The response from the GetEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        public virtual GetEnvironmentResponse GetEnvironment(GetEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return Invoke<GetEnvironmentResponse>(request, options);
        }
#else
        internal virtual GetEnvironmentResponse GetEnvironment(GetEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return Invoke<GetEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the current state and configuration of an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        public virtual Task<GetEnvironmentResponse> GetEnvironmentAsync(GetEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Reads a Continuum integration owned by the forwarded customer account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegration service method.</param>
        /// <returns>The response from the GetIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetIntegration">REST API Reference for GetIntegration Operation</seealso>
        public virtual GetIntegrationResponse GetIntegration(GetIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationResponseUnmarshaller.Instance;

            return Invoke<GetIntegrationResponse>(request, options);
        }
#else
        internal virtual GetIntegrationResponse GetIntegration(GetIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationResponseUnmarshaller.Instance;

            return Invoke<GetIntegrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Reads a Continuum integration owned by the forwarded customer account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetIntegration">REST API Reference for GetIntegration Operation</seealso>
        public virtual Task<GetIntegrationResponse> GetIntegrationAsync(GetIntegrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationResponseUnmarshaller.Instance;

            return InvokeAsync<GetIntegrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns one package decision owned by the calling account. Never re-evaluates. Use
        /// ListDecisionEvidence to read the evidence recorded for the decision.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPackageDecision service method.</param>
        /// <returns>The response from the GetPackageDecision service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetPackageDecision">REST API Reference for GetPackageDecision Operation</seealso>
        public virtual GetPackageDecisionResponse GetPackageDecision(GetPackageDecisionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPackageDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPackageDecisionResponseUnmarshaller.Instance;

            return Invoke<GetPackageDecisionResponse>(request, options);
        }
#else
        internal virtual GetPackageDecisionResponse GetPackageDecision(GetPackageDecisionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPackageDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPackageDecisionResponseUnmarshaller.Instance;

            return Invoke<GetPackageDecisionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns one package decision owned by the calling account. Never re-evaluates. Use
        /// ListDecisionEvidence to read the evidence recorded for the decision.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPackageDecision service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPackageDecision service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetPackageDecision">REST API Reference for GetPackageDecision Operation</seealso>
        public virtual Task<GetPackageDecisionResponse> GetPackageDecisionAsync(GetPackageDecisionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPackageDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPackageDecisionResponseUnmarshaller.Instance;

            return InvokeAsync<GetPackageDecisionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the resource policy attached to a Continuum resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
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
        /// Retrieves the resource policy attached to a Continuum resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        public virtual Task<GetResourcePolicyResponse> GetResourcePolicyAsync(GetResourcePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourcePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns one read-only policy created and managed by an AWS service, such as the malicious-package
        /// baseline. You can read a service-managed policy and create policy exceptions for it,
        /// but you can't change or delete it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSupplyChainManagedPolicy service method.</param>
        /// <returns>The response from the GetSupplyChainManagedPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetSupplyChainManagedPolicy">REST API Reference for GetSupplyChainManagedPolicy Operation</seealso>
        public virtual GetSupplyChainManagedPolicyResponse GetSupplyChainManagedPolicy(GetSupplyChainManagedPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainManagedPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainManagedPolicyResponseUnmarshaller.Instance;

            return Invoke<GetSupplyChainManagedPolicyResponse>(request, options);
        }
#else
        internal virtual GetSupplyChainManagedPolicyResponse GetSupplyChainManagedPolicy(GetSupplyChainManagedPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainManagedPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainManagedPolicyResponseUnmarshaller.Instance;

            return Invoke<GetSupplyChainManagedPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns one read-only policy created and managed by an AWS service, such as the malicious-package
        /// baseline. You can read a service-managed policy and create policy exceptions for it,
        /// but you can't change or delete it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSupplyChainManagedPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSupplyChainManagedPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetSupplyChainManagedPolicy">REST API Reference for GetSupplyChainManagedPolicy Operation</seealso>
        public virtual Task<GetSupplyChainManagedPolicyResponse> GetSupplyChainManagedPolicyAsync(GetSupplyChainManagedPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainManagedPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainManagedPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetSupplyChainManagedPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns one policy owned by the calling account. The path identifier is the opaque
        /// ID returned by CreateSupplyChainPolicy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSupplyChainPolicy service method.</param>
        /// <returns>The response from the GetSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetSupplyChainPolicy">REST API Reference for GetSupplyChainPolicy Operation</seealso>
        public virtual GetSupplyChainPolicyResponse GetSupplyChainPolicy(GetSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<GetSupplyChainPolicyResponse>(request, options);
        }
#else
        internal virtual GetSupplyChainPolicyResponse GetSupplyChainPolicy(GetSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<GetSupplyChainPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns one policy owned by the calling account. The path identifier is the opaque
        /// ID returned by CreateSupplyChainPolicy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSupplyChainPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetSupplyChainPolicy">REST API Reference for GetSupplyChainPolicy Operation</seealso>
        public virtual Task<GetSupplyChainPolicyResponse> GetSupplyChainPolicyAsync(GetSupplyChainPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetSupplyChainPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns one policy exception owned by the calling account, with its status computed
        /// from expiresAt. The path identifier is the opaque ID returned by CreateSupplyChainPolicyException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSupplyChainPolicyException service method.</param>
        /// <returns>The response from the GetSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetSupplyChainPolicyException">REST API Reference for GetSupplyChainPolicyException Operation</seealso>
        public virtual GetSupplyChainPolicyExceptionResponse GetSupplyChainPolicyException(GetSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<GetSupplyChainPolicyExceptionResponse>(request, options);
        }
#else
        internal virtual GetSupplyChainPolicyExceptionResponse GetSupplyChainPolicyException(GetSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<GetSupplyChainPolicyExceptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns one policy exception owned by the calling account, with its status computed
        /// from expiresAt. The path identifier is the opaque ID returned by CreateSupplyChainPolicyException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSupplyChainPolicyException service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetSupplyChainPolicyException">REST API Reference for GetSupplyChainPolicyException Operation</seealso>
        public virtual Task<GetSupplyChainPolicyExceptionResponse> GetSupplyChainPolicyExceptionAsync(GetSupplyChainPolicyExceptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return InvokeAsync<GetSupplyChainPolicyExceptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns metadata for one vulnerability ID, such as an ID from MandatoryBaselineEvidence.vulnerabilityIds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetVulnerability service method.</param>
        /// <returns>The response from the GetVulnerability service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetVulnerability">REST API Reference for GetVulnerability Operation</seealso>
        public virtual GetVulnerabilityResponse GetVulnerability(GetVulnerabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetVulnerabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetVulnerabilityResponseUnmarshaller.Instance;

            return Invoke<GetVulnerabilityResponse>(request, options);
        }
#else
        internal virtual GetVulnerabilityResponse GetVulnerability(GetVulnerabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetVulnerabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetVulnerabilityResponseUnmarshaller.Instance;

            return Invoke<GetVulnerabilityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns metadata for one vulnerability ID, such as an ID from MandatoryBaselineEvidence.vulnerabilityIds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetVulnerability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetVulnerability service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/GetVulnerability">REST API Reference for GetVulnerability Operation</seealso>
        public virtual Task<GetVulnerabilityResponse> GetVulnerabilityAsync(GetVulnerabilityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetVulnerabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetVulnerabilityResponseUnmarshaller.Instance;

            return InvokeAsync<GetVulnerabilityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the Collectors currently associated with one Environment in ascending collectorId
        /// order. Each entry carries the Collector ARN, so a listed association can be passed
        /// straight to DisassociateCollector, including when the Collector belongs to another
        /// account. An association recorded before Continuum persisted the ARN is omitted from
        /// the response, because without the ARN it cannot be acted on.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssociatedCollectors service method.</param>
        /// <returns>The response from the ListAssociatedCollectors service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListAssociatedCollectors">REST API Reference for ListAssociatedCollectors Operation</seealso>
        public virtual ListAssociatedCollectorsResponse ListAssociatedCollectors(ListAssociatedCollectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssociatedCollectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssociatedCollectorsResponseUnmarshaller.Instance;

            return Invoke<ListAssociatedCollectorsResponse>(request, options);
        }
#else
        internal virtual ListAssociatedCollectorsResponse ListAssociatedCollectors(ListAssociatedCollectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssociatedCollectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssociatedCollectorsResponseUnmarshaller.Instance;

            return Invoke<ListAssociatedCollectorsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the Collectors currently associated with one Environment in ascending collectorId
        /// order. Each entry carries the Collector ARN, so a listed association can be passed
        /// straight to DisassociateCollector, including when the Collector belongs to another
        /// account. An association recorded before Continuum persisted the ARN is omitted from
        /// the response, because without the ARN it cannot be acted on.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssociatedCollectors service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssociatedCollectors service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListAssociatedCollectors">REST API Reference for ListAssociatedCollectors Operation</seealso>
        public virtual Task<ListAssociatedCollectorsResponse> ListAssociatedCollectorsAsync(ListAssociatedCollectorsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssociatedCollectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssociatedCollectorsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssociatedCollectorsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the Environments currently associated with one Collector in lexicographically
        /// ascending environmentArn order. The ARN identifies each Environment across accounts
        /// within the Collector's Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssociatedEnvironments service method.</param>
        /// <returns>The response from the ListAssociatedEnvironments service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListAssociatedEnvironments">REST API Reference for ListAssociatedEnvironments Operation</seealso>
        public virtual ListAssociatedEnvironmentsResponse ListAssociatedEnvironments(ListAssociatedEnvironmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssociatedEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssociatedEnvironmentsResponseUnmarshaller.Instance;

            return Invoke<ListAssociatedEnvironmentsResponse>(request, options);
        }
#else
        internal virtual ListAssociatedEnvironmentsResponse ListAssociatedEnvironments(ListAssociatedEnvironmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssociatedEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssociatedEnvironmentsResponseUnmarshaller.Instance;

            return Invoke<ListAssociatedEnvironmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the Environments currently associated with one Collector in lexicographically
        /// ascending environmentArn order. The ARN identifies each Environment across accounts
        /// within the Collector's Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssociatedEnvironments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssociatedEnvironments service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListAssociatedEnvironments">REST API Reference for ListAssociatedEnvironments Operation</seealso>
        public virtual Task<ListAssociatedEnvironmentsResponse> ListAssociatedEnvironmentsAsync(ListAssociatedEnvironmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssociatedEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssociatedEnvironmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssociatedEnvironmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the findings in an environment in descending findingId order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeFindings service method.</param>
        /// <returns>The response from the ListCodeFindings service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeFindings">REST API Reference for ListCodeFindings Operation</seealso>
        public virtual ListCodeFindingsResponse ListCodeFindings(ListCodeFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeFindingsResponseUnmarshaller.Instance;

            return Invoke<ListCodeFindingsResponse>(request, options);
        }
#else
        internal virtual ListCodeFindingsResponse ListCodeFindings(ListCodeFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeFindingsResponseUnmarshaller.Instance;

            return Invoke<ListCodeFindingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the findings in an environment in descending findingId order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCodeFindings service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeFindings">REST API Reference for ListCodeFindings Operation</seealso>
        public virtual Task<ListCodeFindingsResponse> ListCodeFindingsAsync(ListCodeFindingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeFindingsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCodeFindingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the artifacts attached to an issue in descending artifactId order. Content is
        /// returned by GetCodeIssueArtifact.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeIssueArtifacts service method.</param>
        /// <returns>The response from the ListCodeIssueArtifacts service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeIssueArtifacts">REST API Reference for ListCodeIssueArtifacts Operation</seealso>
        public virtual ListCodeIssueArtifactsResponse ListCodeIssueArtifacts(ListCodeIssueArtifactsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeIssueArtifactsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeIssueArtifactsResponseUnmarshaller.Instance;

            return Invoke<ListCodeIssueArtifactsResponse>(request, options);
        }
#else
        internal virtual ListCodeIssueArtifactsResponse ListCodeIssueArtifacts(ListCodeIssueArtifactsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeIssueArtifactsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeIssueArtifactsResponseUnmarshaller.Instance;

            return Invoke<ListCodeIssueArtifactsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the artifacts attached to an issue in descending artifactId order. Content is
        /// returned by GetCodeIssueArtifact.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeIssueArtifacts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCodeIssueArtifacts service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeIssueArtifacts">REST API Reference for ListCodeIssueArtifacts Operation</seealso>
        public virtual Task<ListCodeIssueArtifactsResponse> ListCodeIssueArtifactsAsync(ListCodeIssueArtifactsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeIssueArtifactsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeIssueArtifactsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCodeIssueArtifactsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the issues in an environment in descending issueId order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeIssues service method.</param>
        /// <returns>The response from the ListCodeIssues service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeIssues">REST API Reference for ListCodeIssues Operation</seealso>
        public virtual ListCodeIssuesResponse ListCodeIssues(ListCodeIssuesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeIssuesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeIssuesResponseUnmarshaller.Instance;

            return Invoke<ListCodeIssuesResponse>(request, options);
        }
#else
        internal virtual ListCodeIssuesResponse ListCodeIssues(ListCodeIssuesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeIssuesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeIssuesResponseUnmarshaller.Instance;

            return Invoke<ListCodeIssuesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the issues in an environment in descending issueId order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeIssues service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCodeIssues service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeIssues">REST API Reference for ListCodeIssues Operation</seealso>
        public virtual Task<ListCodeIssuesResponse> ListCodeIssuesAsync(ListCodeIssuesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeIssuesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeIssuesResponseUnmarshaller.Instance;

            return InvokeAsync<ListCodeIssuesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists customer-visible scans for one environment in descending scanRunId order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeScans service method.</param>
        /// <returns>The response from the ListCodeScans service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeScans">REST API Reference for ListCodeScans Operation</seealso>
        public virtual ListCodeScansResponse ListCodeScans(ListCodeScansRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeScansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeScansResponseUnmarshaller.Instance;

            return Invoke<ListCodeScansResponse>(request, options);
        }
#else
        internal virtual ListCodeScansResponse ListCodeScans(ListCodeScansRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeScansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeScansResponseUnmarshaller.Instance;

            return Invoke<ListCodeScansResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists customer-visible scans for one environment in descending scanRunId order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCodeScans service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCodeScans service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCodeScans">REST API Reference for ListCodeScans Operation</seealso>
        public virtual Task<ListCodeScansResponse> ListCodeScansAsync(ListCodeScansRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCodeScansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCodeScansResponseUnmarshaller.Instance;

            return InvokeAsync<ListCodeScansResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the Collectors owned by the authenticated caller's account, including a Collector
        /// whose deletion is in progress. A Collector that is still being created is omitted.
        /// The account-scoped Collector quota currently permits at most one result, so no result
        /// ordering applies.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCollectors service method.</param>
        /// <returns>The response from the ListCollectors service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCollectors">REST API Reference for ListCollectors Operation</seealso>
        public virtual ListCollectorsResponse ListCollectors(ListCollectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCollectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCollectorsResponseUnmarshaller.Instance;

            return Invoke<ListCollectorsResponse>(request, options);
        }
#else
        internal virtual ListCollectorsResponse ListCollectors(ListCollectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCollectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCollectorsResponseUnmarshaller.Instance;

            return Invoke<ListCollectorsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the Collectors owned by the authenticated caller's account, including a Collector
        /// whose deletion is in progress. A Collector that is still being created is omitted.
        /// The account-scoped Collector quota currently permits at most one result, so no result
        /// ordering applies.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCollectors service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCollectors service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListCollectors">REST API Reference for ListCollectors Operation</seealso>
        public virtual Task<ListCollectorsResponse> ListCollectorsAsync(ListCollectorsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCollectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCollectorsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCollectorsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the immutable evidence recorded for one decision: which baseline, rules, and
        /// policy exceptions applied to the package. Never re-evaluates.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDecisionEvidence service method.</param>
        /// <returns>The response from the ListDecisionEvidence service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListDecisionEvidence">REST API Reference for ListDecisionEvidence Operation</seealso>
        public virtual ListDecisionEvidenceResponse ListDecisionEvidence(ListDecisionEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDecisionEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDecisionEvidenceResponseUnmarshaller.Instance;

            return Invoke<ListDecisionEvidenceResponse>(request, options);
        }
#else
        internal virtual ListDecisionEvidenceResponse ListDecisionEvidence(ListDecisionEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDecisionEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDecisionEvidenceResponseUnmarshaller.Instance;

            return Invoke<ListDecisionEvidenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the immutable evidence recorded for one decision: which baseline, rules, and
        /// policy exceptions applied to the package. Never re-evaluates.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDecisionEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDecisionEvidence service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListDecisionEvidence">REST API Reference for ListDecisionEvidence Operation</seealso>
        public virtual Task<ListDecisionEvidenceResponse> ListDecisionEvidenceAsync(ListDecisionEvidenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDecisionEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDecisionEvidenceResponseUnmarshaller.Instance;

            return InvokeAsync<ListDecisionEvidenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all environments in your account in descending environmentId order. This complete-inventory
        /// operation intentionally has no response filters; see the input documentation for the
        /// API standards justification.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <returns>The response from the ListEnvironments service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        public virtual ListEnvironmentsResponse ListEnvironments(ListEnvironmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentsResponse>(request, options);
        }
#else
        internal virtual ListEnvironmentsResponse ListEnvironments(ListEnvironmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists all environments in your account in descending environmentId order. This complete-inventory
        /// operation intentionally has no response filters; see the input documentation for the
        /// API standards justification.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironments service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        public virtual Task<ListEnvironmentsResponse> ListEnvironmentsAsync(ListEnvironmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnvironmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists Continuum integrations owned by the forwarded customer account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrations service method.</param>
        /// <returns>The response from the ListIntegrations service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListIntegrations">REST API Reference for ListIntegrations Operation</seealso>
        public virtual ListIntegrationsResponse ListIntegrations(ListIntegrationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationsResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationsResponse>(request, options);
        }
#else
        internal virtual ListIntegrationsResponse ListIntegrations(ListIntegrationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationsResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists Continuum integrations owned by the forwarded customer account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListIntegrations service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListIntegrations">REST API Reference for ListIntegrations Operation</seealso>
        public virtual Task<ListIntegrationsResponse> ListIntegrationsAsync(ListIntegrationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListIntegrationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the package decisions made for the calling account, newest first by completedAt.
        /// Decisions are retained for 45 days.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPackageDecisions service method.</param>
        /// <returns>The response from the ListPackageDecisions service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListPackageDecisions">REST API Reference for ListPackageDecisions Operation</seealso>
        public virtual ListPackageDecisionsResponse ListPackageDecisions(ListPackageDecisionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPackageDecisionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPackageDecisionsResponseUnmarshaller.Instance;

            return Invoke<ListPackageDecisionsResponse>(request, options);
        }
#else
        internal virtual ListPackageDecisionsResponse ListPackageDecisions(ListPackageDecisionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPackageDecisionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPackageDecisionsResponseUnmarshaller.Instance;

            return Invoke<ListPackageDecisionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the package decisions made for the calling account, newest first by completedAt.
        /// Decisions are retained for 45 days.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPackageDecisions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPackageDecisions service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListPackageDecisions">REST API Reference for ListPackageDecisions Operation</seealso>
        public virtual Task<ListPackageDecisionsResponse> ListPackageDecisionsAsync(ListPackageDecisionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPackageDecisionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPackageDecisionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPackageDecisionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists customer-managed and service-managed policies visible to the calling account
        /// in the current Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSupplyChainPolicies service method.</param>
        /// <returns>The response from the ListSupplyChainPolicies service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListSupplyChainPolicies">REST API Reference for ListSupplyChainPolicies Operation</seealso>
        public virtual ListSupplyChainPoliciesResponse ListSupplyChainPolicies(ListSupplyChainPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSupplyChainPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSupplyChainPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListSupplyChainPoliciesResponse>(request, options);
        }
#else
        internal virtual ListSupplyChainPoliciesResponse ListSupplyChainPolicies(ListSupplyChainPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSupplyChainPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSupplyChainPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListSupplyChainPoliciesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists customer-managed and service-managed policies visible to the calling account
        /// in the current Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSupplyChainPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSupplyChainPolicies service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListSupplyChainPolicies">REST API Reference for ListSupplyChainPolicies Operation</seealso>
        public virtual Task<ListSupplyChainPoliciesResponse> ListSupplyChainPoliciesAsync(ListSupplyChainPoliciesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSupplyChainPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSupplyChainPoliciesResponseUnmarshaller.Instance;

            return InvokeAsync<ListSupplyChainPoliciesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists policy exceptions owned by the calling account in the current Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSupplyChainPolicyExceptions service method.</param>
        /// <returns>The response from the ListSupplyChainPolicyExceptions service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListSupplyChainPolicyExceptions">REST API Reference for ListSupplyChainPolicyExceptions Operation</seealso>
        public virtual ListSupplyChainPolicyExceptionsResponse ListSupplyChainPolicyExceptions(ListSupplyChainPolicyExceptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSupplyChainPolicyExceptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSupplyChainPolicyExceptionsResponseUnmarshaller.Instance;

            return Invoke<ListSupplyChainPolicyExceptionsResponse>(request, options);
        }
#else
        internal virtual ListSupplyChainPolicyExceptionsResponse ListSupplyChainPolicyExceptions(ListSupplyChainPolicyExceptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSupplyChainPolicyExceptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSupplyChainPolicyExceptionsResponseUnmarshaller.Instance;

            return Invoke<ListSupplyChainPolicyExceptionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists policy exceptions owned by the calling account in the current Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSupplyChainPolicyExceptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSupplyChainPolicyExceptions service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListSupplyChainPolicyExceptions">REST API Reference for ListSupplyChainPolicyExceptions Operation</seealso>
        public virtual Task<ListSupplyChainPolicyExceptionsResponse> ListSupplyChainPolicyExceptionsAsync(ListSupplyChainPolicyExceptionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSupplyChainPolicyExceptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSupplyChainPolicyExceptionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListSupplyChainPolicyExceptionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the tags on a Continuum resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Returns the tags on a Continuum resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates or replaces the resource policy attached to a Continuum resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutResourcePolicy service method.</param>
        /// <returns>The response from the PutResourcePolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/PutResourcePolicy">REST API Reference for PutResourcePolicy Operation</seealso>
        public virtual PutResourcePolicyResponse PutResourcePolicy(PutResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<PutResourcePolicyResponse>(request, options);
        }
#else
        internal virtual PutResourcePolicyResponse PutResourcePolicy(PutResourcePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutResourcePolicyResponseUnmarshaller.Instance;

            return Invoke<PutResourcePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates or replaces the resource policy attached to a Continuum resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutResourcePolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/PutResourcePolicy">REST API Reference for PutResourcePolicy Operation</seealso>
        public virtual Task<PutResourcePolicyResponse> PutResourcePolicyAsync(PutResourcePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutResourcePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutResourcePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<PutResourcePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts an OAuth authorization for a new Continuum integration. Returns a server-stored
        /// OAuth `state` nonce and the PKCE code challenge for the matching code verifier HoFES
        /// retains. The caller sends the state and code challenge to the provider's authorize
        /// endpoint; CreateIntegration redeems the authorization code with the matching state.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartIntegrationAuthorization service method.</param>
        /// <returns>The response from the StartIntegrationAuthorization service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/StartIntegrationAuthorization">REST API Reference for StartIntegrationAuthorization Operation</seealso>
        public virtual StartIntegrationAuthorizationResponse StartIntegrationAuthorization(StartIntegrationAuthorizationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartIntegrationAuthorizationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartIntegrationAuthorizationResponseUnmarshaller.Instance;

            return Invoke<StartIntegrationAuthorizationResponse>(request, options);
        }
#else
        internal virtual StartIntegrationAuthorizationResponse StartIntegrationAuthorization(StartIntegrationAuthorizationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartIntegrationAuthorizationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartIntegrationAuthorizationResponseUnmarshaller.Instance;

            return Invoke<StartIntegrationAuthorizationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts an OAuth authorization for a new Continuum integration. Returns a server-stored
        /// OAuth `state` nonce and the PKCE code challenge for the matching code verifier HoFES
        /// retains. The caller sends the state and code challenge to the provider's authorize
        /// endpoint; CreateIntegration redeems the authorization code with the matching state.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartIntegrationAuthorization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartIntegrationAuthorization service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/StartIntegrationAuthorization">REST API Reference for StartIntegrationAuthorization Operation</seealso>
        public virtual Task<StartIntegrationAuthorizationResponse> StartIntegrationAuthorizationAsync(StartIntegrationAuthorizationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartIntegrationAuthorizationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartIntegrationAuthorizationResponseUnmarshaller.Instance;

            return InvokeAsync<StartIntegrationAuthorizationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to a Continuum resource, or changes the values of tags that it already has.
        /// Tags that the request doesn't name stay as they are.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds tags to a Continuum resource, or changes the values of tags that it already has.
        /// Tags that the request doesn't name stay as they are.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a Continuum resource. A key that the resource doesn't have is ignored.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes tags from a Continuum resource. A key that the resource doesn't have is ignored.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the customer-controlled mutable properties of a Collector. Only the name and
        /// Kubernetes cluster IAM role can be changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCollector service method.</param>
        /// <returns>The response from the UpdateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateCollector">REST API Reference for UpdateCollector Operation</seealso>
        public virtual UpdateCollectorResponse UpdateCollector(UpdateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCollectorResponseUnmarshaller.Instance;

            return Invoke<UpdateCollectorResponse>(request, options);
        }
#else
        internal virtual UpdateCollectorResponse UpdateCollector(UpdateCollectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCollectorResponseUnmarshaller.Instance;

            return Invoke<UpdateCollectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the customer-controlled mutable properties of a Collector. Only the name and
        /// Kubernetes cluster IAM role can be changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCollector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCollector service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateCollector">REST API Reference for UpdateCollector Operation</seealso>
        public virtual Task<UpdateCollectorResponse> UpdateCollectorAsync(UpdateCollectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCollectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCollectorResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateCollectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the customer-controlled mutable properties of an environment. Only the name,
        /// the environment's S3 integration source and repository selections, its scan frequency,
        /// its network policy, its patch creation policy, its focus mode, and its pentest configuration
        /// can be changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        public virtual UpdateEnvironmentResponse UpdateEnvironment(UpdateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<UpdateEnvironmentResponse>(request, options);
        }
#else
        internal virtual UpdateEnvironmentResponse UpdateEnvironment(UpdateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<UpdateEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the customer-controlled mutable properties of an environment. Only the name,
        /// the environment's S3 integration source and repository selections, its scan frequency,
        /// its network policy, its patch creation policy, its focus mode, and its pentest configuration
        /// can be changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        public virtual Task<UpdateEnvironmentResponse> UpdateEnvironmentAsync(UpdateEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a Continuum integration. Only S3 integrations can be updated today; GitHub
        /// integrations cannot be modified. The integration's name, provider type, and bucket
        /// remain fixed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateIntegration service method.</param>
        /// <returns>The response from the UpdateIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateIntegration">REST API Reference for UpdateIntegration Operation</seealso>
        public virtual UpdateIntegrationResponse UpdateIntegration(UpdateIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateIntegrationResponseUnmarshaller.Instance;

            return Invoke<UpdateIntegrationResponse>(request, options);
        }
#else
        internal virtual UpdateIntegrationResponse UpdateIntegration(UpdateIntegrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateIntegrationResponseUnmarshaller.Instance;

            return Invoke<UpdateIntegrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a Continuum integration. Only S3 integrations can be updated today; GitHub
        /// integrations cannot be modified. The integration's name, provider type, and bucket
        /// remain fixed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateIntegration service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateIntegration">REST API Reference for UpdateIntegration Operation</seealso>
        public virtual Task<UpdateIntegrationResponse> UpdateIntegrationAsync(UpdateIntegrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateIntegrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateIntegrationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateIntegrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing policy. You can change the description, add rules, and change
        /// rules that have no active policy exception. The name can't be changed, existing rules
        /// can't be removed, and rules with an active policy exception can't be changed until
        /// the exception expires or is deleted. The policy's ID, ARN, and tags don't change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSupplyChainPolicy service method.</param>
        /// <returns>The response from the UpdateSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateSupplyChainPolicy">REST API Reference for UpdateSupplyChainPolicy Operation</seealso>
        public virtual UpdateSupplyChainPolicyResponse UpdateSupplyChainPolicy(UpdateSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<UpdateSupplyChainPolicyResponse>(request, options);
        }
#else
        internal virtual UpdateSupplyChainPolicyResponse UpdateSupplyChainPolicy(UpdateSupplyChainPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSupplyChainPolicyResponseUnmarshaller.Instance;

            return Invoke<UpdateSupplyChainPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing policy. You can change the description, add rules, and change
        /// rules that have no active policy exception. The name can't be changed, existing rules
        /// can't be removed, and rules with an active policy exception can't be changed until
        /// the exception expires or is deleted. The policy's ID, ARN, and tags don't change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSupplyChainPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSupplyChainPolicy service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateSupplyChainPolicy">REST API Reference for UpdateSupplyChainPolicy Operation</seealso>
        public virtual Task<UpdateSupplyChainPolicyResponse> UpdateSupplyChainPolicyAsync(UpdateSupplyChainPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSupplyChainPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSupplyChainPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSupplyChainPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Replaces the mutable fields of an active policy exception: the rules it suppresses,
        /// the package it applies to, the justification, and the expiry time. The name and the
        /// referenced policy can't be changed, and an expired exception can't be updated. The
        /// exception's ID, ARN, and tags don't change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSupplyChainPolicyException service method.</param>
        /// <returns>The response from the UpdateSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateSupplyChainPolicyException">REST API Reference for UpdateSupplyChainPolicyException Operation</seealso>
        public virtual UpdateSupplyChainPolicyExceptionResponse UpdateSupplyChainPolicyException(UpdateSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<UpdateSupplyChainPolicyExceptionResponse>(request, options);
        }
#else
        internal virtual UpdateSupplyChainPolicyExceptionResponse UpdateSupplyChainPolicyException(UpdateSupplyChainPolicyExceptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return Invoke<UpdateSupplyChainPolicyExceptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Replaces the mutable fields of an active policy exception: the rules it suppresses,
        /// the package it applies to, the justification, and the expiry time. The name and the
        /// referenced policy can't be changed, and an expired exception can't be updated. The
        /// exception's ID, ARN, and tags don't change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSupplyChainPolicyException service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSupplyChainPolicyException service method, as returned by Continuum.</returns>
        /// <exception cref="Amazon.Continuum.Model.AccessDeniedException">
        /// You don't have permission to perform this action. Verify that your IAM policy includes
        /// the required permissions.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the state of the
        /// resource and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.InternalServerException">
        /// An unexpected error occurred on the server. Try the request again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ResourceNotFoundException">
        /// The resource you requested doesn't exist. Check the identifier and try again.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.Continuum.Model.ValidationException">
        /// The request isn't valid. Check the request parameters and try again.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/continuum-2022-07-26/UpdateSupplyChainPolicyException">REST API Reference for UpdateSupplyChainPolicyException Operation</seealso>
        public virtual Task<UpdateSupplyChainPolicyExceptionResponse> UpdateSupplyChainPolicyExceptionAsync(UpdateSupplyChainPolicyExceptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSupplyChainPolicyExceptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSupplyChainPolicyExceptionResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSupplyChainPolicyExceptionResponse>(request, options, cancellationToken);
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
