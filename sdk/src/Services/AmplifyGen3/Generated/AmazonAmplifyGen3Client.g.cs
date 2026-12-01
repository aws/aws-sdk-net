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
using Amazon.AmplifyGen3.Model;
using Amazon.AmplifyGen3.Model.Internal.MarshallTransformations;
using Amazon.AmplifyGen3.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.AmplifyGen3
{
    /// <summary>
    /// <para>Implementation for accessing AmplifyGen3</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Provides API operations to create and manage Amplify Gen 3 apps, environments, deployments,
    /// custom domains, integrations, and related resources.
    /// </summary>
    public partial class AmazonAmplifyGen3Client : AmazonServiceClient, IAmazonAmplifyGen3
    {
        private static IServiceMetadata serviceMetadata = new AmazonAmplifyGen3Metadata();
        private IAmplifyGen3PaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IAmplifyGen3PaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new AmplifyGen3PaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with the credentials loaded from the application's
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
        public AmazonAmplifyGen3Client() : base(new AmazonAmplifyGen3Config()) { }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with the credentials loaded from the application's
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
        public AmazonAmplifyGen3Client(RegionEndpoint region) : base(new AmazonAmplifyGen3Config { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with the credentials loaded from the application's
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
        /// <param name="config">The AmazonAmplifyGen3Client Configuration Object</param>
        public AmazonAmplifyGen3Client(AmazonAmplifyGen3Config config) : base(config) { }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonAmplifyGen3Client(AWSCredentials credentials)
            : this(credentials, new AmazonAmplifyGen3Config())
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAmplifyGen3Client(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonAmplifyGen3Config { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Credentials and an
        /// AmazonAmplifyGen3Client Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonAmplifyGen3Client Configuration Object</param>
        public AmazonAmplifyGen3Client(AWSCredentials credentials, AmazonAmplifyGen3Config clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonAmplifyGen3Client(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAmplifyGen3Config())
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAmplifyGen3Client(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAmplifyGen3Config { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAmplifyGen3Client Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonAmplifyGen3Client Configuration Object</param>
        public AmazonAmplifyGen3Client(string awsAccessKeyId, string awsSecretAccessKey, AmazonAmplifyGen3Config clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonAmplifyGen3Client(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAmplifyGen3Config())
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAmplifyGen3Client(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAmplifyGen3Config { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAmplifyGen3Client with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAmplifyGen3Client Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonAmplifyGen3Client Configuration Object</param>
        public AmazonAmplifyGen3Client(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonAmplifyGen3Config clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAmplifyGen3EndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAmplifyGen3AuthSchemeHandler());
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
        /// Accepts a deployment for a specific commit from a forked-repository pull request.
        /// Each commit must be accepted before it can be deployed to a preview environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptForkPullRequestDeployment service method.</param>
        /// <returns>The response from the AcceptForkPullRequestDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/AcceptForkPullRequestDeployment">REST API Reference for AcceptForkPullRequestDeployment Operation</seealso>
        public virtual AcceptForkPullRequestDeploymentResponse AcceptForkPullRequestDeployment(AcceptForkPullRequestDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptForkPullRequestDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptForkPullRequestDeploymentResponseUnmarshaller.Instance;

            return Invoke<AcceptForkPullRequestDeploymentResponse>(request, options);
        }
#else
        internal virtual AcceptForkPullRequestDeploymentResponse AcceptForkPullRequestDeployment(AcceptForkPullRequestDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptForkPullRequestDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptForkPullRequestDeploymentResponseUnmarshaller.Instance;

            return Invoke<AcceptForkPullRequestDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts a deployment for a specific commit from a forked-repository pull request.
        /// Each commit must be accepted before it can be deployed to a preview environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptForkPullRequestDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptForkPullRequestDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/AcceptForkPullRequestDeployment">REST API Reference for AcceptForkPullRequestDeployment Operation</seealso>
        public virtual Task<AcceptForkPullRequestDeploymentResponse> AcceptForkPullRequestDeploymentAsync(AcceptForkPullRequestDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptForkPullRequestDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptForkPullRequestDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptForkPullRequestDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels an in-progress gradual rollout for an alias of an environment and returns
        /// traffic to the previous deployment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelGradualRollout service method.</param>
        /// <returns>The response from the CancelGradualRollout service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CancelGradualRollout">REST API Reference for CancelGradualRollout Operation</seealso>
        public virtual CancelGradualRolloutResponse CancelGradualRollout(CancelGradualRolloutRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelGradualRolloutRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelGradualRolloutResponseUnmarshaller.Instance;

            return Invoke<CancelGradualRolloutResponse>(request, options);
        }
#else
        internal virtual CancelGradualRolloutResponse CancelGradualRollout(CancelGradualRolloutRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelGradualRolloutRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelGradualRolloutResponseUnmarshaller.Instance;

            return Invoke<CancelGradualRolloutResponse>(request, options);
        }
#endif

        /// <summary>
        /// Cancels an in-progress gradual rollout for an alias of an environment and returns
        /// traffic to the previous deployment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelGradualRollout service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelGradualRollout service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CancelGradualRollout">REST API Reference for CancelGradualRollout Operation</seealso>
        public virtual Task<CancelGradualRolloutResponse> CancelGradualRolloutAsync(CancelGradualRolloutRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelGradualRolloutRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelGradualRolloutResponseUnmarshaller.Instance;

            return InvokeAsync<CancelGradualRolloutResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new Amplify Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateApp service method.</param>
        /// <returns>The response from the CreateApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateApp">REST API Reference for CreateApp Operation</seealso>
        public virtual CreateAppResponse CreateApp(CreateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppResponseUnmarshaller.Instance;

            return Invoke<CreateAppResponse>(request, options);
        }
#else
        internal virtual CreateAppResponse CreateApp(CreateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppResponseUnmarshaller.Instance;

            return Invoke<CreateAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new Amplify Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateApp">REST API Reference for CreateApp Operation</seealso>
        public virtual Task<CreateAppResponse> CreateAppAsync(CreateAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a deployment for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDeployment service method.</param>
        /// <returns>The response from the CreateDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.RoleNotAssumableException">
        /// The specified IAM role cannot be assumed. Verify the role and its trust policy, and
        /// try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateDeployment">REST API Reference for CreateDeployment Operation</seealso>
        public virtual CreateDeploymentResponse CreateDeployment(CreateDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDeploymentResponseUnmarshaller.Instance;

            return Invoke<CreateDeploymentResponse>(request, options);
        }
#else
        internal virtual CreateDeploymentResponse CreateDeployment(CreateDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDeploymentResponseUnmarshaller.Instance;

            return Invoke<CreateDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a deployment for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.RoleNotAssumableException">
        /// The specified IAM role cannot be assumed. Verify the role and its trust policy, and
        /// try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateDeployment">REST API Reference for CreateDeployment Operation</seealso>
        public virtual Task<CreateDeploymentResponse> CreateDeploymentAsync(CreateDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a domain association that connects a custom domain to a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomainAssociation service method.</param>
        /// <returns>The response from the CreateDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateDomainAssociation">REST API Reference for CreateDomainAssociation Operation</seealso>
        public virtual CreateDomainAssociationResponse CreateDomainAssociation(CreateDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<CreateDomainAssociationResponse>(request, options);
        }
#else
        internal virtual CreateDomainAssociationResponse CreateDomainAssociation(CreateDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<CreateDomainAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a domain association that connects a custom domain to a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomainAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateDomainAssociation">REST API Reference for CreateDomainAssociation Operation</seealso>
        public virtual Task<CreateDomainAssociationResponse> CreateDomainAssociationAsync(CreateDomainAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDomainAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateDomainAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <returns>The response from the CreateEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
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
        /// Creates an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        public virtual Task<CreateEnvironmentResponse> CreateEnvironmentAsync(CreateEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an integration configuration that makes an external resource available to
        /// app environments. Amplify Gen 3 handles IAM permissions and credential management
        /// automatically, so there are no role assumptions in your application code.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegrationConfiguration service method.</param>
        /// <returns>The response from the CreateIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateIntegrationConfiguration">REST API Reference for CreateIntegrationConfiguration Operation</seealso>
        public virtual CreateIntegrationConfigurationResponse CreateIntegrationConfiguration(CreateIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<CreateIntegrationConfigurationResponse>(request, options);
        }
#else
        internal virtual CreateIntegrationConfigurationResponse CreateIntegrationConfiguration(CreateIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<CreateIntegrationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an integration configuration that makes an external resource available to
        /// app environments. Amplify Gen 3 handles IAM permissions and credential management
        /// automatically, so there are no role assumptions in your application code.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegrationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateIntegrationConfiguration">REST API Reference for CreateIntegrationConfiguration Operation</seealso>
        public virtual Task<CreateIntegrationConfigurationResponse> CreateIntegrationConfigurationAsync(CreateIntegrationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateIntegrationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a connection between an integration configuration and an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegrationConnection service method.</param>
        /// <returns>The response from the CreateIntegrationConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateIntegrationConnection">REST API Reference for CreateIntegrationConnection Operation</seealso>
        public virtual CreateIntegrationConnectionResponse CreateIntegrationConnection(CreateIntegrationConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationConnectionResponseUnmarshaller.Instance;

            return Invoke<CreateIntegrationConnectionResponse>(request, options);
        }
#else
        internal virtual CreateIntegrationConnectionResponse CreateIntegrationConnection(CreateIntegrationConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationConnectionResponseUnmarshaller.Instance;

            return Invoke<CreateIntegrationConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a connection between an integration configuration and an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegrationConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateIntegrationConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateIntegrationConnection">REST API Reference for CreateIntegrationConnection Operation</seealso>
        public virtual Task<CreateIntegrationConnectionResponse> CreateIntegrationConnectionAsync(CreateIntegrationConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateIntegrationConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateIntegrationConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a network connector that provides a Gen 3 app with access to a virtual private
        /// cloud (VPC).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateNetworkConnector service method.</param>
        /// <returns>The response from the CreateNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateNetworkConnector">REST API Reference for CreateNetworkConnector Operation</seealso>
        public virtual CreateNetworkConnectorResponse CreateNetworkConnector(CreateNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<CreateNetworkConnectorResponse>(request, options);
        }
#else
        internal virtual CreateNetworkConnectorResponse CreateNetworkConnector(CreateNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<CreateNetworkConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a network connector that provides a Gen 3 app with access to a virtual private
        /// cloud (VPC).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateNetworkConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateNetworkConnector">REST API Reference for CreateNetworkConnector Operation</seealso>
        public virtual Task<CreateNetworkConnectorResponse> CreateNetworkConnectorAsync(CreateNetworkConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateNetworkConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<CreateNetworkConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a source upload and returns a presigned URL for uploading application source
        /// artifacts from .zip files.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSourceUpload service method.</param>
        /// <returns>The response from the CreateSourceUpload service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateSourceUpload">REST API Reference for CreateSourceUpload Operation</seealso>
        public virtual CreateSourceUploadResponse CreateSourceUpload(CreateSourceUploadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSourceUploadResponseUnmarshaller.Instance;

            return Invoke<CreateSourceUploadResponse>(request, options);
        }
#else
        internal virtual CreateSourceUploadResponse CreateSourceUpload(CreateSourceUploadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSourceUploadResponseUnmarshaller.Instance;

            return Invoke<CreateSourceUploadResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a source upload and returns a presigned URL for uploading application source
        /// artifacts from .zip files.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSourceUpload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSourceUpload service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/CreateSourceUpload">REST API Reference for CreateSourceUpload Operation</seealso>
        public virtual Task<CreateSourceUploadResponse> CreateSourceUploadAsync(CreateSourceUploadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSourceUploadResponseUnmarshaller.Instance;

            return InvokeAsync<CreateSourceUploadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an alias for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAlias service method.</param>
        /// <returns>The response from the DeleteAlias service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteAlias">REST API Reference for DeleteAlias Operation</seealso>
        public virtual DeleteAliasResponse DeleteAlias(DeleteAliasRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAliasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAliasResponseUnmarshaller.Instance;

            return Invoke<DeleteAliasResponse>(request, options);
        }
#else
        internal virtual DeleteAliasResponse DeleteAlias(DeleteAliasRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAliasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAliasResponseUnmarshaller.Instance;

            return Invoke<DeleteAliasResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an alias for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAlias service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAlias service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteAlias">REST API Reference for DeleteAlias Operation</seealso>
        public virtual Task<DeleteAliasResponse> DeleteAliasAsync(DeleteAliasRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAliasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAliasResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAliasResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteApp service method.</param>
        /// <returns>The response from the DeleteApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteApp">REST API Reference for DeleteApp Operation</seealso>
        public virtual DeleteAppResponse DeleteApp(DeleteAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAppResponseUnmarshaller.Instance;

            return Invoke<DeleteAppResponse>(request, options);
        }
#else
        internal virtual DeleteAppResponse DeleteApp(DeleteAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAppResponseUnmarshaller.Instance;

            return Invoke<DeleteAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteApp">REST API Reference for DeleteApp Operation</seealso>
        public virtual Task<DeleteAppResponse> DeleteAppAsync(DeleteAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAppResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the backend from an app. The app remains as a frontend-only app. The request
        /// returns after the backend is detached from the app, and the backend and its branches
        /// are deleted asynchronously. This permanently deletes the backend's data. If the app
        /// has no backend, the request succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteBackendFromApp service method.</param>
        /// <returns>The response from the DeleteBackendFromApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteBackendFromApp">REST API Reference for DeleteBackendFromApp Operation</seealso>
        public virtual DeleteBackendFromAppResponse DeleteBackendFromApp(DeleteBackendFromAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBackendFromAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBackendFromAppResponseUnmarshaller.Instance;

            return Invoke<DeleteBackendFromAppResponse>(request, options);
        }
#else
        internal virtual DeleteBackendFromAppResponse DeleteBackendFromApp(DeleteBackendFromAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBackendFromAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBackendFromAppResponseUnmarshaller.Instance;

            return Invoke<DeleteBackendFromAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes the backend from an app. The app remains as a frontend-only app. The request
        /// returns after the backend is detached from the app, and the backend and its branches
        /// are deleted asynchronously. This permanently deletes the backend's data. If the app
        /// has no backend, the request succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteBackendFromApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteBackendFromApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteBackendFromApp">REST API Reference for DeleteBackendFromApp Operation</seealso>
        public virtual Task<DeleteBackendFromAppResponse> DeleteBackendFromAppAsync(DeleteBackendFromAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBackendFromAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBackendFromAppResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteBackendFromAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a branch of an environment and its data. The deletion happens asynchronously.
        /// You can't delete the production branch. You can delete other branches even while deployments
        /// use them.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteBranch service method.</param>
        /// <returns>The response from the DeleteBranch service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteBranch">REST API Reference for DeleteBranch Operation</seealso>
        public virtual DeleteBranchResponse DeleteBranch(DeleteBranchRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBranchResponseUnmarshaller.Instance;

            return Invoke<DeleteBranchResponse>(request, options);
        }
#else
        internal virtual DeleteBranchResponse DeleteBranch(DeleteBranchRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBranchResponseUnmarshaller.Instance;

            return Invoke<DeleteBranchResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a branch of an environment and its data. The deletion happens asynchronously.
        /// You can't delete the production branch. You can delete other branches even while deployments
        /// use them.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteBranch service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteBranch service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteBranch">REST API Reference for DeleteBranch Operation</seealso>
        public virtual Task<DeleteBranchResponse> DeleteBranchAsync(DeleteBranchRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteBranchResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteBranchResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a deployment for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDeployment service method.</param>
        /// <returns>The response from the DeleteDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteDeployment">REST API Reference for DeleteDeployment Operation</seealso>
        public virtual DeleteDeploymentResponse DeleteDeployment(DeleteDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteDeploymentResponseUnmarshaller.Instance;

            return Invoke<DeleteDeploymentResponse>(request, options);
        }
#else
        internal virtual DeleteDeploymentResponse DeleteDeployment(DeleteDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteDeploymentResponseUnmarshaller.Instance;

            return Invoke<DeleteDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a deployment for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteDeployment">REST API Reference for DeleteDeployment Operation</seealso>
        public virtual Task<DeleteDeploymentResponse> DeleteDeploymentAsync(DeleteDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a domain association for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomainAssociation service method.</param>
        /// <returns>The response from the DeleteDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteDomainAssociation">REST API Reference for DeleteDomainAssociation Operation</seealso>
        public virtual DeleteDomainAssociationResponse DeleteDomainAssociation(DeleteDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<DeleteDomainAssociationResponse>(request, options);
        }
#else
        internal virtual DeleteDomainAssociationResponse DeleteDomainAssociation(DeleteDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<DeleteDomainAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a domain association for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomainAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteDomainAssociation">REST API Reference for DeleteDomainAssociation Operation</seealso>
        public virtual Task<DeleteDomainAssociationResponse> DeleteDomainAssociationAsync(DeleteDomainAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteDomainAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteDomainAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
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
        /// Deletes an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        public virtual Task<DeleteEnvironmentResponse> DeleteEnvironmentAsync(DeleteEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes environment variables for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironmentVariables service method.</param>
        /// <returns>The response from the DeleteEnvironmentVariables service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteEnvironmentVariables">REST API Reference for DeleteEnvironmentVariables Operation</seealso>
        public virtual DeleteEnvironmentVariablesResponse DeleteEnvironmentVariables(DeleteEnvironmentVariablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentVariablesResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentVariablesResponse>(request, options);
        }
#else
        internal virtual DeleteEnvironmentVariablesResponse DeleteEnvironmentVariables(DeleteEnvironmentVariablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentVariablesResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentVariablesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes environment variables for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironmentVariables service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironmentVariables service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteEnvironmentVariables">REST API Reference for DeleteEnvironmentVariables Operation</seealso>
        public virtual Task<DeleteEnvironmentVariablesResponse> DeleteEnvironmentVariablesAsync(DeleteEnvironmentVariablesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentVariablesResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteEnvironmentVariablesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a Git connection, so that the service can no longer access repositories through
        /// it. This operation doesn't remove the app installation or authorization from your
        /// Git provider account. To remove them, use your Git provider's settings. If the connection
        /// doesn't exist, the operation succeeds and does nothing.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteGitConnection service method.</param>
        /// <returns>The response from the DeleteGitConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteGitConnection">REST API Reference for DeleteGitConnection Operation</seealso>
        public virtual DeleteGitConnectionResponse DeleteGitConnection(DeleteGitConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteGitConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteGitConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteGitConnectionResponse>(request, options);
        }
#else
        internal virtual DeleteGitConnectionResponse DeleteGitConnection(DeleteGitConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteGitConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteGitConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteGitConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a Git connection, so that the service can no longer access repositories through
        /// it. This operation doesn't remove the app installation or authorization from your
        /// Git provider account. To remove them, use your Git provider's settings. If the connection
        /// doesn't exist, the operation succeeds and does nothing.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteGitConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteGitConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteGitConnection">REST API Reference for DeleteGitConnection Operation</seealso>
        public virtual Task<DeleteGitConnectionResponse> DeleteGitConnectionAsync(DeleteGitConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteGitConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteGitConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteGitConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the identity provider configuration for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIdentityProviderConfig service method.</param>
        /// <returns>The response from the DeleteIdentityProviderConfig service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteIdentityProviderConfig">REST API Reference for DeleteIdentityProviderConfig Operation</seealso>
        public virtual DeleteIdentityProviderConfigResponse DeleteIdentityProviderConfig(DeleteIdentityProviderConfigRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIdentityProviderConfigResponseUnmarshaller.Instance;

            return Invoke<DeleteIdentityProviderConfigResponse>(request, options);
        }
#else
        internal virtual DeleteIdentityProviderConfigResponse DeleteIdentityProviderConfig(DeleteIdentityProviderConfigRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIdentityProviderConfigResponseUnmarshaller.Instance;

            return Invoke<DeleteIdentityProviderConfigResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the identity provider configuration for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIdentityProviderConfig service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteIdentityProviderConfig service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteIdentityProviderConfig">REST API Reference for DeleteIdentityProviderConfig Operation</seealso>
        public virtual Task<DeleteIdentityProviderConfigResponse> DeleteIdentityProviderConfigAsync(DeleteIdentityProviderConfigRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIdentityProviderConfigResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteIdentityProviderConfigResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an integration configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegrationConfiguration service method.</param>
        /// <returns>The response from the DeleteIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteIntegrationConfiguration">REST API Reference for DeleteIntegrationConfiguration Operation</seealso>
        public virtual DeleteIntegrationConfigurationResponse DeleteIntegrationConfiguration(DeleteIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteIntegrationConfigurationResponse>(request, options);
        }
#else
        internal virtual DeleteIntegrationConfigurationResponse DeleteIntegrationConfiguration(DeleteIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteIntegrationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an integration configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegrationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteIntegrationConfiguration">REST API Reference for DeleteIntegrationConfiguration Operation</seealso>
        public virtual Task<DeleteIntegrationConfigurationResponse> DeleteIntegrationConfigurationAsync(DeleteIntegrationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteIntegrationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an integration connection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegrationConnection service method.</param>
        /// <returns>The response from the DeleteIntegrationConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteIntegrationConnection">REST API Reference for DeleteIntegrationConnection Operation</seealso>
        public virtual DeleteIntegrationConnectionResponse DeleteIntegrationConnection(DeleteIntegrationConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteIntegrationConnectionResponse>(request, options);
        }
#else
        internal virtual DeleteIntegrationConnectionResponse DeleteIntegrationConnection(DeleteIntegrationConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteIntegrationConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an integration connection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegrationConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteIntegrationConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteIntegrationConnection">REST API Reference for DeleteIntegrationConnection Operation</seealso>
        public virtual Task<DeleteIntegrationConnectionResponse> DeleteIntegrationConnectionAsync(DeleteIntegrationConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteIntegrationConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteIntegrationConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteNetworkConnector service method.</param>
        /// <returns>The response from the DeleteNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteNetworkConnector">REST API Reference for DeleteNetworkConnector Operation</seealso>
        public virtual DeleteNetworkConnectorResponse DeleteNetworkConnector(DeleteNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<DeleteNetworkConnectorResponse>(request, options);
        }
#else
        internal virtual DeleteNetworkConnectorResponse DeleteNetworkConnector(DeleteNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<DeleteNetworkConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteNetworkConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteNetworkConnector">REST API Reference for DeleteNetworkConnector Operation</seealso>
        public virtual Task<DeleteNetworkConnectorResponse> DeleteNetworkConnectorAsync(DeleteNetworkConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNetworkConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteNetworkConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a source upload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSourceUpload service method.</param>
        /// <returns>The response from the DeleteSourceUpload service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteSourceUpload">REST API Reference for DeleteSourceUpload Operation</seealso>
        public virtual DeleteSourceUploadResponse DeleteSourceUpload(DeleteSourceUploadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSourceUploadResponseUnmarshaller.Instance;

            return Invoke<DeleteSourceUploadResponse>(request, options);
        }
#else
        internal virtual DeleteSourceUploadResponse DeleteSourceUpload(DeleteSourceUploadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSourceUploadResponseUnmarshaller.Instance;

            return Invoke<DeleteSourceUploadResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a source upload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSourceUpload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteSourceUpload service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DeleteSourceUpload">REST API Reference for DeleteSourceUpload Operation</seealso>
        public virtual Task<DeleteSourceUploadResponse> DeleteSourceUploadAsync(DeleteSourceUploadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSourceUploadResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteSourceUploadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables access control for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableAccessControl service method.</param>
        /// <returns>The response from the DisableAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DisableAccessControl">REST API Reference for DisableAccessControl Operation</seealso>
        public virtual DisableAccessControlResponse DisableAccessControl(DisableAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableAccessControlResponseUnmarshaller.Instance;

            return Invoke<DisableAccessControlResponse>(request, options);
        }
#else
        internal virtual DisableAccessControlResponse DisableAccessControl(DisableAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableAccessControlResponseUnmarshaller.Instance;

            return Invoke<DisableAccessControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables access control for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableAccessControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/DisableAccessControl">REST API Reference for DisableAccessControl Operation</seealso>
        public virtual Task<DisableAccessControlResponse> DisableAccessControlAsync(DisableAccessControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableAccessControlResponseUnmarshaller.Instance;

            return InvokeAsync<DisableAccessControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables access control for an environment of a Gen 3 app so that only authorized users
        /// can access it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableAccessControl service method.</param>
        /// <returns>The response from the EnableAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/EnableAccessControl">REST API Reference for EnableAccessControl Operation</seealso>
        public virtual EnableAccessControlResponse EnableAccessControl(EnableAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableAccessControlResponseUnmarshaller.Instance;

            return Invoke<EnableAccessControlResponse>(request, options);
        }
#else
        internal virtual EnableAccessControlResponse EnableAccessControl(EnableAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableAccessControlResponseUnmarshaller.Instance;

            return Invoke<EnableAccessControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables access control for an environment of a Gen 3 app so that only authorized users
        /// can access it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableAccessControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/EnableAccessControl">REST API Reference for EnableAccessControl Operation</seealso>
        public virtual Task<EnableAccessControlResponse> EnableAccessControlAsync(EnableAccessControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableAccessControlResponseUnmarshaller.Instance;

            return InvokeAsync<EnableAccessControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the access control configuration for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessControl service method.</param>
        /// <returns>The response from the GetAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetAccessControl">REST API Reference for GetAccessControl Operation</seealso>
        public virtual GetAccessControlResponse GetAccessControl(GetAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessControlResponseUnmarshaller.Instance;

            return Invoke<GetAccessControlResponse>(request, options);
        }
#else
        internal virtual GetAccessControlResponse GetAccessControl(GetAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessControlResponseUnmarshaller.Instance;

            return Invoke<GetAccessControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the access control configuration for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetAccessControl">REST API Reference for GetAccessControl Operation</seealso>
        public virtual Task<GetAccessControlResponse> GetAccessControlAsync(GetAccessControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessControlResponseUnmarshaller.Instance;

            return InvokeAsync<GetAccessControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves an alias for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAlias service method.</param>
        /// <returns>The response from the GetAlias service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetAlias">REST API Reference for GetAlias Operation</seealso>
        public virtual GetAliasResponse GetAlias(GetAliasRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAliasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAliasResponseUnmarshaller.Instance;

            return Invoke<GetAliasResponse>(request, options);
        }
#else
        internal virtual GetAliasResponse GetAlias(GetAliasRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAliasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAliasResponseUnmarshaller.Instance;

            return Invoke<GetAliasResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves an alias for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAlias service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAlias service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetAlias">REST API Reference for GetAlias Operation</seealso>
        public virtual Task<GetAliasResponse> GetAliasAsync(GetAliasRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAliasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAliasResponseUnmarshaller.Instance;

            return InvokeAsync<GetAliasResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an API key for a branch, including the key value. The key value is a credential.
        /// Store it securely and don't log it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApiKey service method.</param>
        /// <returns>The response from the GetApiKey service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetApiKey">REST API Reference for GetApiKey Operation</seealso>
        public virtual GetApiKeyResponse GetApiKey(GetApiKeyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApiKeyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApiKeyResponseUnmarshaller.Instance;

            return Invoke<GetApiKeyResponse>(request, options);
        }
#else
        internal virtual GetApiKeyResponse GetApiKey(GetApiKeyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApiKeyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApiKeyResponseUnmarshaller.Instance;

            return Invoke<GetApiKeyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an API key for a branch, including the key value. The key value is a credential.
        /// Store it securely and don't log it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApiKey service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetApiKey service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetApiKey">REST API Reference for GetApiKey Operation</seealso>
        public virtual Task<GetApiKeyResponse> GetApiKeyAsync(GetApiKeyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApiKeyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApiKeyResponseUnmarshaller.Instance;

            return InvokeAsync<GetApiKeyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApp service method.</param>
        /// <returns>The response from the GetApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetApp">REST API Reference for GetApp Operation</seealso>
        public virtual GetAppResponse GetApp(GetAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppResponseUnmarshaller.Instance;

            return Invoke<GetAppResponse>(request, options);
        }
#else
        internal virtual GetAppResponse GetApp(GetAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppResponseUnmarshaller.Instance;

            return Invoke<GetAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetApp">REST API Reference for GetApp Operation</seealso>
        public virtual Task<GetAppResponse> GetAppAsync(GetAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns information about a branch of an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBranch service method.</param>
        /// <returns>The response from the GetBranch service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetBranch">REST API Reference for GetBranch Operation</seealso>
        public virtual GetBranchResponse GetBranch(GetBranchRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBranchResponseUnmarshaller.Instance;

            return Invoke<GetBranchResponse>(request, options);
        }
#else
        internal virtual GetBranchResponse GetBranch(GetBranchRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBranchResponseUnmarshaller.Instance;

            return Invoke<GetBranchResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns information about a branch of an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBranch service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetBranch service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetBranch">REST API Reference for GetBranch Operation</seealso>
        public virtual Task<GetBranchResponse> GetBranchAsync(GetBranchRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetBranchResponseUnmarshaller.Instance;

            return InvokeAsync<GetBranchResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a deployment for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDeployment service method.</param>
        /// <returns>The response from the GetDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetDeployment">REST API Reference for GetDeployment Operation</seealso>
        public virtual GetDeploymentResponse GetDeployment(GetDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDeploymentResponseUnmarshaller.Instance;

            return Invoke<GetDeploymentResponse>(request, options);
        }
#else
        internal virtual GetDeploymentResponse GetDeployment(GetDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDeploymentResponseUnmarshaller.Instance;

            return Invoke<GetDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a deployment for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDeployment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetDeployment">REST API Reference for GetDeployment Operation</seealso>
        public virtual Task<GetDeploymentResponse> GetDeploymentAsync(GetDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<GetDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a domain association for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainAssociation service method.</param>
        /// <returns>The response from the GetDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetDomainAssociation">REST API Reference for GetDomainAssociation Operation</seealso>
        public virtual GetDomainAssociationResponse GetDomainAssociation(GetDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<GetDomainAssociationResponse>(request, options);
        }
#else
        internal virtual GetDomainAssociationResponse GetDomainAssociation(GetDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<GetDomainAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a domain association for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetDomainAssociation">REST API Reference for GetDomainAssociation Operation</seealso>
        public virtual Task<GetDomainAssociationResponse> GetDomainAssociationAsync(GetDomainAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDomainAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<GetDomainAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a signed URL you can use to configure DNS for a custom domain through a
        /// supported registrar.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainConnectUrl service method.</param>
        /// <returns>The response from the GetDomainConnectUrl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetDomainConnectUrl">REST API Reference for GetDomainConnectUrl Operation</seealso>
        public virtual GetDomainConnectUrlResponse GetDomainConnectUrl(GetDomainConnectUrlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDomainConnectUrlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDomainConnectUrlResponseUnmarshaller.Instance;

            return Invoke<GetDomainConnectUrlResponse>(request, options);
        }
#else
        internal virtual GetDomainConnectUrlResponse GetDomainConnectUrl(GetDomainConnectUrlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDomainConnectUrlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDomainConnectUrlResponseUnmarshaller.Instance;

            return Invoke<GetDomainConnectUrlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a signed URL you can use to configure DNS for a custom domain through a
        /// supported registrar.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainConnectUrl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDomainConnectUrl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetDomainConnectUrl">REST API Reference for GetDomainConnectUrl Operation</seealso>
        public virtual Task<GetDomainConnectUrlResponse> GetDomainConnectUrlAsync(GetDomainConnectUrlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDomainConnectUrlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDomainConnectUrlResponseUnmarshaller.Instance;

            return InvokeAsync<GetDomainConnectUrlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <returns>The response from the GetEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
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
        /// Retrieves an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        public virtual Task<GetEnvironmentResponse> GetEnvironmentAsync(GetEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the environments that have a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironmentsForNetworkConnector service method.</param>
        /// <returns>The response from the GetEnvironmentsForNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetEnvironmentsForNetworkConnector">REST API Reference for GetEnvironmentsForNetworkConnector Operation</seealso>
        public virtual GetEnvironmentsForNetworkConnectorResponse GetEnvironmentsForNetworkConnector(GetEnvironmentsForNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentsForNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentsForNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<GetEnvironmentsForNetworkConnectorResponse>(request, options);
        }
#else
        internal virtual GetEnvironmentsForNetworkConnectorResponse GetEnvironmentsForNetworkConnector(GetEnvironmentsForNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentsForNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentsForNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<GetEnvironmentsForNetworkConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the environments that have a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironmentsForNetworkConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnvironmentsForNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetEnvironmentsForNetworkConnector">REST API Reference for GetEnvironmentsForNetworkConnector Operation</seealso>
        public virtual Task<GetEnvironmentsForNetworkConnectorResponse> GetEnvironmentsForNetworkConnectorAsync(GetEnvironmentsForNetworkConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentsForNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentsForNetworkConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnvironmentsForNetworkConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the contents of a file from a repository branch. Files can be up to 1 MiB. The
        /// AWS Management Console uses this operation when you create an app from a repository.
        /// To view files in detail, use your Git provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFile service method.</param>
        /// <returns>The response from the GetFile service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetFile">REST API Reference for GetFile Operation</seealso>
        public virtual GetFileResponse GetFile(GetFileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFileResponseUnmarshaller.Instance;

            return Invoke<GetFileResponse>(request, options);
        }
#else
        internal virtual GetFileResponse GetFile(GetFileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFileResponseUnmarshaller.Instance;

            return Invoke<GetFileResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the contents of a file from a repository branch. Files can be up to 1 MiB. The
        /// AWS Management Console uses this operation when you create an app from a repository.
        /// To view files in detail, use your Git provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFile service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetFile">REST API Reference for GetFile Operation</seealso>
        public virtual Task<GetFileResponse> GetFileAsync(GetFileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFileResponseUnmarshaller.Instance;

            return InvokeAsync<GetFileResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the files and subfolders directly inside a folder of a repository branch. The
        /// AWS Management Console uses this operation when you create an app from a repository.
        /// To browse a repository in detail, use your Git provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFolder service method.</param>
        /// <returns>The response from the GetFolder service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetFolder">REST API Reference for GetFolder Operation</seealso>
        public virtual GetFolderResponse GetFolder(GetFolderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFolderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFolderResponseUnmarshaller.Instance;

            return Invoke<GetFolderResponse>(request, options);
        }
#else
        internal virtual GetFolderResponse GetFolder(GetFolderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFolderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFolderResponseUnmarshaller.Instance;

            return Invoke<GetFolderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the files and subfolders directly inside a folder of a repository branch. The
        /// AWS Management Console uses this operation when you create an app from a repository.
        /// To browse a repository in detail, use your Git provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFolder service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFolder service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetFolder">REST API Reference for GetFolder Operation</seealso>
        public virtual Task<GetFolderResponse> GetFolderAsync(GetFolderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFolderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFolderResponseUnmarshaller.Instance;

            return InvokeAsync<GetFolderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the identity provider configuration for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIdentityProviderConfig service method.</param>
        /// <returns>The response from the GetIdentityProviderConfig service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetIdentityProviderConfig">REST API Reference for GetIdentityProviderConfig Operation</seealso>
        public virtual GetIdentityProviderConfigResponse GetIdentityProviderConfig(GetIdentityProviderConfigRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIdentityProviderConfigResponseUnmarshaller.Instance;

            return Invoke<GetIdentityProviderConfigResponse>(request, options);
        }
#else
        internal virtual GetIdentityProviderConfigResponse GetIdentityProviderConfig(GetIdentityProviderConfigRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIdentityProviderConfigResponseUnmarshaller.Instance;

            return Invoke<GetIdentityProviderConfigResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the identity provider configuration for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIdentityProviderConfig service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetIdentityProviderConfig service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetIdentityProviderConfig">REST API Reference for GetIdentityProviderConfig Operation</seealso>
        public virtual Task<GetIdentityProviderConfigResponse> GetIdentityProviderConfigAsync(GetIdentityProviderConfigRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIdentityProviderConfigResponseUnmarshaller.Instance;

            return InvokeAsync<GetIdentityProviderConfigResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves an integration configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegrationConfiguration service method.</param>
        /// <returns>The response from the GetIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetIntegrationConfiguration">REST API Reference for GetIntegrationConfiguration Operation</seealso>
        public virtual GetIntegrationConfigurationResponse GetIntegrationConfiguration(GetIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetIntegrationConfigurationResponse>(request, options);
        }
#else
        internal virtual GetIntegrationConfigurationResponse GetIntegrationConfiguration(GetIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetIntegrationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves an integration configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegrationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetIntegrationConfiguration">REST API Reference for GetIntegrationConfiguration Operation</seealso>
        public virtual Task<GetIntegrationConfigurationResponse> GetIntegrationConfigurationAsync(GetIntegrationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetIntegrationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves an integration connection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegrationConnection service method.</param>
        /// <returns>The response from the GetIntegrationConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetIntegrationConnection">REST API Reference for GetIntegrationConnection Operation</seealso>
        public virtual GetIntegrationConnectionResponse GetIntegrationConnection(GetIntegrationConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationConnectionResponseUnmarshaller.Instance;

            return Invoke<GetIntegrationConnectionResponse>(request, options);
        }
#else
        internal virtual GetIntegrationConnectionResponse GetIntegrationConnection(GetIntegrationConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationConnectionResponseUnmarshaller.Instance;

            return Invoke<GetIntegrationConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves an integration connection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegrationConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetIntegrationConnection service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetIntegrationConnection">REST API Reference for GetIntegrationConnection Operation</seealso>
        public virtual Task<GetIntegrationConnectionResponse> GetIntegrationConnectionAsync(GetIntegrationConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetIntegrationConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetIntegrationConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<GetIntegrationConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetNetworkConnector service method.</param>
        /// <returns>The response from the GetNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetNetworkConnector">REST API Reference for GetNetworkConnector Operation</seealso>
        public virtual GetNetworkConnectorResponse GetNetworkConnector(GetNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<GetNetworkConnectorResponse>(request, options);
        }
#else
        internal virtual GetNetworkConnectorResponse GetNetworkConnector(GetNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<GetNetworkConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetNetworkConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetNetworkConnector">REST API Reference for GetNetworkConnector Operation</seealso>
        public virtual Task<GetNetworkConnectorResponse> GetNetworkConnectorAsync(GetNetworkConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNetworkConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<GetNetworkConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the point-in-time restore window for the production branch. The window is
        /// the range of times that you can specify in a RestoreBranch request. The latest restorable
        /// time advances continuously. If no restore window is available yet, for example because
        /// the production branch has no completed deployment, the response omits both times.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRestoreWindow service method.</param>
        /// <returns>The response from the GetRestoreWindow service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetRestoreWindow">REST API Reference for GetRestoreWindow Operation</seealso>
        public virtual GetRestoreWindowResponse GetRestoreWindow(GetRestoreWindowRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRestoreWindowRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRestoreWindowResponseUnmarshaller.Instance;

            return Invoke<GetRestoreWindowResponse>(request, options);
        }
#else
        internal virtual GetRestoreWindowResponse GetRestoreWindow(GetRestoreWindowRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRestoreWindowRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRestoreWindowResponseUnmarshaller.Instance;

            return Invoke<GetRestoreWindowResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the point-in-time restore window for the production branch. The window is
        /// the range of times that you can specify in a RestoreBranch request. The latest restorable
        /// time advances continuously. If no restore window is available yet, for example because
        /// the production branch has no completed deployment, the response omits both times.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRestoreWindow service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRestoreWindow service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetRestoreWindow">REST API Reference for GetRestoreWindow Operation</seealso>
        public virtual Task<GetRestoreWindowResponse> GetRestoreWindowAsync(GetRestoreWindowRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRestoreWindowRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRestoreWindowResponseUnmarshaller.Instance;

            return InvokeAsync<GetRestoreWindowResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a source upload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSourceUpload service method.</param>
        /// <returns>The response from the GetSourceUpload service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetSourceUpload">REST API Reference for GetSourceUpload Operation</seealso>
        public virtual GetSourceUploadResponse GetSourceUpload(GetSourceUploadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSourceUploadResponseUnmarshaller.Instance;

            return Invoke<GetSourceUploadResponse>(request, options);
        }
#else
        internal virtual GetSourceUploadResponse GetSourceUpload(GetSourceUploadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSourceUploadResponseUnmarshaller.Instance;

            return Invoke<GetSourceUploadResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a source upload.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSourceUpload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSourceUpload service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/GetSourceUpload">REST API Reference for GetSourceUpload Operation</seealso>
        public virtual Task<GetSourceUploadResponse> GetSourceUploadAsync(GetSourceUploadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSourceUploadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSourceUploadResponseUnmarshaller.Instance;

            return InvokeAsync<GetSourceUploadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the access control configurations for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessControls service method.</param>
        /// <returns>The response from the ListAccessControls service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListAccessControls">REST API Reference for ListAccessControls Operation</seealso>
        public virtual ListAccessControlsResponse ListAccessControls(ListAccessControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAccessControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAccessControlsResponseUnmarshaller.Instance;

            return Invoke<ListAccessControlsResponse>(request, options);
        }
#else
        internal virtual ListAccessControlsResponse ListAccessControls(ListAccessControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAccessControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAccessControlsResponseUnmarshaller.Instance;

            return Invoke<ListAccessControlsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the access control configurations for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessControls service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAccessControls service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListAccessControls">REST API Reference for ListAccessControls Operation</seealso>
        public virtual Task<ListAccessControlsResponse> ListAccessControlsAsync(ListAccessControlsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAccessControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAccessControlsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAccessControlsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the aliases for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAliases service method.</param>
        /// <returns>The response from the ListAliases service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListAliases">REST API Reference for ListAliases Operation</seealso>
        public virtual ListAliasesResponse ListAliases(ListAliasesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAliasesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAliasesResponseUnmarshaller.Instance;

            return Invoke<ListAliasesResponse>(request, options);
        }
#else
        internal virtual ListAliasesResponse ListAliases(ListAliasesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAliasesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAliasesResponseUnmarshaller.Instance;

            return Invoke<ListAliasesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the aliases for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAliases service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAliases service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListAliases">REST API Reference for ListAliases Operation</seealso>
        public virtual Task<ListAliasesResponse> ListAliasesAsync(ListAliasesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAliasesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAliasesResponseUnmarshaller.Instance;

            return InvokeAsync<ListAliasesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the API keys for a branch. The response includes only the metadata
        /// for each key, not the key value. To get the value of a key, use GetApiKey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApiKeys service method.</param>
        /// <returns>The response from the ListApiKeys service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListApiKeys">REST API Reference for ListApiKeys Operation</seealso>
        public virtual ListApiKeysResponse ListApiKeys(ListApiKeysRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListApiKeysRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListApiKeysResponseUnmarshaller.Instance;

            return Invoke<ListApiKeysResponse>(request, options);
        }
#else
        internal virtual ListApiKeysResponse ListApiKeys(ListApiKeysRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListApiKeysRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListApiKeysResponseUnmarshaller.Instance;

            return Invoke<ListApiKeysResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the API keys for a branch. The response includes only the metadata
        /// for each key, not the key value. To get the value of a key, use GetApiKey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApiKeys service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListApiKeys service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListApiKeys">REST API Reference for ListApiKeys Operation</seealso>
        public virtual Task<ListApiKeysResponse> ListApiKeysAsync(ListApiKeysRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListApiKeysRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListApiKeysResponseUnmarshaller.Instance;

            return InvokeAsync<ListApiKeysResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the existing Gen 3 apps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApps service method.</param>
        /// <returns>The response from the ListApps service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListApps">REST API Reference for ListApps Operation</seealso>
        public virtual ListAppsResponse ListApps(ListAppsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppsResponseUnmarshaller.Instance;

            return Invoke<ListAppsResponse>(request, options);
        }
#else
        internal virtual ListAppsResponse ListApps(ListAppsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppsResponseUnmarshaller.Instance;

            return Invoke<ListAppsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the existing Gen 3 apps.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApps service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListApps service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListApps">REST API Reference for ListApps Operation</seealso>
        public virtual Task<ListAppsResponse> ListAppsAsync(ListAppsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAppsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the branches for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBranches service method.</param>
        /// <returns>The response from the ListBranches service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListBranches">REST API Reference for ListBranches Operation</seealso>
        public virtual ListBranchesResponse ListBranches(ListBranchesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBranchesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBranchesResponseUnmarshaller.Instance;

            return Invoke<ListBranchesResponse>(request, options);
        }
#else
        internal virtual ListBranchesResponse ListBranches(ListBranchesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBranchesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBranchesResponseUnmarshaller.Instance;

            return Invoke<ListBranchesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the branches for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBranches service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBranches service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListBranches">REST API Reference for ListBranches Operation</seealso>
        public virtual Task<ListBranchesResponse> ListBranchesAsync(ListBranchesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListBranchesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListBranchesResponseUnmarshaller.Instance;

            return InvokeAsync<ListBranchesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the deployments for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDeploymentsForApp service method.</param>
        /// <returns>The response from the ListDeploymentsForApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDeploymentsForApp">REST API Reference for ListDeploymentsForApp Operation</seealso>
        public virtual ListDeploymentsForAppResponse ListDeploymentsForApp(ListDeploymentsForAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDeploymentsForAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDeploymentsForAppResponseUnmarshaller.Instance;

            return Invoke<ListDeploymentsForAppResponse>(request, options);
        }
#else
        internal virtual ListDeploymentsForAppResponse ListDeploymentsForApp(ListDeploymentsForAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDeploymentsForAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDeploymentsForAppResponseUnmarshaller.Instance;

            return Invoke<ListDeploymentsForAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the deployments for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDeploymentsForApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDeploymentsForApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDeploymentsForApp">REST API Reference for ListDeploymentsForApp Operation</seealso>
        public virtual Task<ListDeploymentsForAppResponse> ListDeploymentsForAppAsync(ListDeploymentsForAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDeploymentsForAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDeploymentsForAppResponseUnmarshaller.Instance;

            return InvokeAsync<ListDeploymentsForAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the deployments for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDeploymentsForEnvironment service method.</param>
        /// <returns>The response from the ListDeploymentsForEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDeploymentsForEnvironment">REST API Reference for ListDeploymentsForEnvironment Operation</seealso>
        public virtual ListDeploymentsForEnvironmentResponse ListDeploymentsForEnvironment(ListDeploymentsForEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDeploymentsForEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDeploymentsForEnvironmentResponseUnmarshaller.Instance;

            return Invoke<ListDeploymentsForEnvironmentResponse>(request, options);
        }
#else
        internal virtual ListDeploymentsForEnvironmentResponse ListDeploymentsForEnvironment(ListDeploymentsForEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDeploymentsForEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDeploymentsForEnvironmentResponseUnmarshaller.Instance;

            return Invoke<ListDeploymentsForEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the deployments for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDeploymentsForEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDeploymentsForEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDeploymentsForEnvironment">REST API Reference for ListDeploymentsForEnvironment Operation</seealso>
        public virtual Task<ListDeploymentsForEnvironmentResponse> ListDeploymentsForEnvironmentAsync(ListDeploymentsForEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDeploymentsForEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDeploymentsForEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<ListDeploymentsForEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the domain associations for all Gen 3 apps in the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomainAssociationsForAccount service method.</param>
        /// <returns>The response from the ListDomainAssociationsForAccount service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDomainAssociationsForAccount">REST API Reference for ListDomainAssociationsForAccount Operation</seealso>
        public virtual ListDomainAssociationsForAccountResponse ListDomainAssociationsForAccount(ListDomainAssociationsForAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDomainAssociationsForAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDomainAssociationsForAccountResponseUnmarshaller.Instance;

            return Invoke<ListDomainAssociationsForAccountResponse>(request, options);
        }
#else
        internal virtual ListDomainAssociationsForAccountResponse ListDomainAssociationsForAccount(ListDomainAssociationsForAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDomainAssociationsForAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDomainAssociationsForAccountResponseUnmarshaller.Instance;

            return Invoke<ListDomainAssociationsForAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the domain associations for all Gen 3 apps in the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomainAssociationsForAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDomainAssociationsForAccount service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDomainAssociationsForAccount">REST API Reference for ListDomainAssociationsForAccount Operation</seealso>
        public virtual Task<ListDomainAssociationsForAccountResponse> ListDomainAssociationsForAccountAsync(ListDomainAssociationsForAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDomainAssociationsForAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDomainAssociationsForAccountResponseUnmarshaller.Instance;

            return InvokeAsync<ListDomainAssociationsForAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the domain associations for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomainAssociationsForApp service method.</param>
        /// <returns>The response from the ListDomainAssociationsForApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDomainAssociationsForApp">REST API Reference for ListDomainAssociationsForApp Operation</seealso>
        public virtual ListDomainAssociationsForAppResponse ListDomainAssociationsForApp(ListDomainAssociationsForAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDomainAssociationsForAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDomainAssociationsForAppResponseUnmarshaller.Instance;

            return Invoke<ListDomainAssociationsForAppResponse>(request, options);
        }
#else
        internal virtual ListDomainAssociationsForAppResponse ListDomainAssociationsForApp(ListDomainAssociationsForAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDomainAssociationsForAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDomainAssociationsForAppResponseUnmarshaller.Instance;

            return Invoke<ListDomainAssociationsForAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the domain associations for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomainAssociationsForApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDomainAssociationsForApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListDomainAssociationsForApp">REST API Reference for ListDomainAssociationsForApp Operation</seealso>
        public virtual Task<ListDomainAssociationsForAppResponse> ListDomainAssociationsForAppAsync(ListDomainAssociationsForAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDomainAssociationsForAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDomainAssociationsForAppResponseUnmarshaller.Instance;

            return InvokeAsync<ListDomainAssociationsForAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the environment variables for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironmentVariables service method.</param>
        /// <returns>The response from the ListEnvironmentVariables service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListEnvironmentVariables">REST API Reference for ListEnvironmentVariables Operation</seealso>
        public virtual ListEnvironmentVariablesResponse ListEnvironmentVariables(ListEnvironmentVariablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentVariablesResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentVariablesResponse>(request, options);
        }
#else
        internal virtual ListEnvironmentVariablesResponse ListEnvironmentVariables(ListEnvironmentVariablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentVariablesResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentVariablesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the environment variables for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironmentVariables service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironmentVariables service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListEnvironmentVariables">REST API Reference for ListEnvironmentVariables Operation</seealso>
        public virtual Task<ListEnvironmentVariablesResponse> ListEnvironmentVariablesAsync(ListEnvironmentVariablesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentVariablesResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnvironmentVariablesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the environments for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <returns>The response from the ListEnvironments service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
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
        /// Returns a list of the environments for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironments service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        public virtual Task<ListEnvironmentsResponse> ListEnvironmentsAsync(ListEnvironmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnvironmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the branches of a repository. The AWS Management Console uses this operation
        /// to show the branches that you can choose from when you create an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGitBranches service method.</param>
        /// <returns>The response from the ListGitBranches service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListGitBranches">REST API Reference for ListGitBranches Operation</seealso>
        public virtual ListGitBranchesResponse ListGitBranches(ListGitBranchesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGitBranchesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGitBranchesResponseUnmarshaller.Instance;

            return Invoke<ListGitBranchesResponse>(request, options);
        }
#else
        internal virtual ListGitBranchesResponse ListGitBranches(ListGitBranchesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGitBranchesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGitBranchesResponseUnmarshaller.Instance;

            return Invoke<ListGitBranchesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the branches of a repository. The AWS Management Console uses this operation
        /// to show the branches that you can choose from when you create an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGitBranches service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListGitBranches service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListGitBranches">REST API Reference for ListGitBranches Operation</seealso>
        public virtual Task<ListGitBranchesResponse> ListGitBranchesAsync(ListGitBranchesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGitBranchesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGitBranchesResponseUnmarshaller.Instance;

            return InvokeAsync<ListGitBranchesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the GitHub and GitLab accounts that are connected to your AWS account in this
        /// Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGitConnections service method.</param>
        /// <returns>The response from the ListGitConnections service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListGitConnections">REST API Reference for ListGitConnections Operation</seealso>
        public virtual ListGitConnectionsResponse ListGitConnections(ListGitConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGitConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGitConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListGitConnectionsResponse>(request, options);
        }
#else
        internal virtual ListGitConnectionsResponse ListGitConnections(ListGitConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGitConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGitConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListGitConnectionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the GitHub and GitLab accounts that are connected to your AWS account in this
        /// Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGitConnections service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListGitConnections service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListGitConnections">REST API Reference for ListGitConnections Operation</seealso>
        public virtual Task<ListGitConnectionsResponse> ListGitConnectionsAsync(ListGitConnectionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGitConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGitConnectionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListGitConnectionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the integration configurations in the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrationConfigurations service method.</param>
        /// <returns>The response from the ListIntegrationConfigurations service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListIntegrationConfigurations">REST API Reference for ListIntegrationConfigurations Operation</seealso>
        public virtual ListIntegrationConfigurationsResponse ListIntegrationConfigurations(ListIntegrationConfigurationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationConfigurationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationConfigurationsResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationConfigurationsResponse>(request, options);
        }
#else
        internal virtual ListIntegrationConfigurationsResponse ListIntegrationConfigurations(ListIntegrationConfigurationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationConfigurationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationConfigurationsResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationConfigurationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the integration configurations in the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrationConfigurations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListIntegrationConfigurations service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListIntegrationConfigurations">REST API Reference for ListIntegrationConfigurations Operation</seealso>
        public virtual Task<ListIntegrationConfigurationsResponse> ListIntegrationConfigurationsAsync(ListIntegrationConfigurationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationConfigurationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationConfigurationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListIntegrationConfigurationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the integration connections.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrationConnections service method.</param>
        /// <returns>The response from the ListIntegrationConnections service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListIntegrationConnections">REST API Reference for ListIntegrationConnections Operation</seealso>
        public virtual ListIntegrationConnectionsResponse ListIntegrationConnections(ListIntegrationConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationConnectionsResponse>(request, options);
        }
#else
        internal virtual ListIntegrationConnectionsResponse ListIntegrationConnections(ListIntegrationConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationConnectionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the integration connections.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrationConnections service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListIntegrationConnections service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListIntegrationConnections">REST API Reference for ListIntegrationConnections Operation</seealso>
        public virtual Task<ListIntegrationConnectionsResponse> ListIntegrationConnectionsAsync(ListIntegrationConnectionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationConnectionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListIntegrationConnectionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the available integrations.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrationTypes service method.</param>
        /// <returns>The response from the ListIntegrationTypes service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListIntegrationTypes">REST API Reference for ListIntegrationTypes Operation</seealso>
        public virtual ListIntegrationTypesResponse ListIntegrationTypes(ListIntegrationTypesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationTypesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationTypesResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationTypesResponse>(request, options);
        }
#else
        internal virtual ListIntegrationTypesResponse ListIntegrationTypes(ListIntegrationTypesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationTypesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationTypesResponseUnmarshaller.Instance;

            return Invoke<ListIntegrationTypesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the available integrations.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrationTypes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListIntegrationTypes service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListIntegrationTypes">REST API Reference for ListIntegrationTypes Operation</seealso>
        public virtual Task<ListIntegrationTypesResponse> ListIntegrationTypesAsync(ListIntegrationTypesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListIntegrationTypesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListIntegrationTypesResponseUnmarshaller.Instance;

            return InvokeAsync<ListIntegrationTypesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the network connectors.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListNetworkConnectors service method.</param>
        /// <returns>The response from the ListNetworkConnectors service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListNetworkConnectors">REST API Reference for ListNetworkConnectors Operation</seealso>
        public virtual ListNetworkConnectorsResponse ListNetworkConnectors(ListNetworkConnectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNetworkConnectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNetworkConnectorsResponseUnmarshaller.Instance;

            return Invoke<ListNetworkConnectorsResponse>(request, options);
        }
#else
        internal virtual ListNetworkConnectorsResponse ListNetworkConnectors(ListNetworkConnectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNetworkConnectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNetworkConnectorsResponseUnmarshaller.Instance;

            return Invoke<ListNetworkConnectorsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the network connectors.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListNetworkConnectors service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListNetworkConnectors service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListNetworkConnectors">REST API Reference for ListNetworkConnectors Operation</seealso>
        public virtual Task<ListNetworkConnectorsResponse> ListNetworkConnectorsAsync(ListNetworkConnectorsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNetworkConnectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNetworkConnectorsResponseUnmarshaller.Instance;

            return InvokeAsync<ListNetworkConnectorsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// List the violations preventing an account to change flat rate plans. An empty list
        /// means the account already fits the target plan. If you allow the ListPlanViolations
        /// permission for your account, any requestor can see all project names that violate
        /// a downgrade from all Regions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPlanViolations service method.</param>
        /// <returns>The response from the ListPlanViolations service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListPlanViolations">REST API Reference for ListPlanViolations Operation</seealso>
        public virtual ListPlanViolationsResponse ListPlanViolations(ListPlanViolationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPlanViolationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPlanViolationsResponseUnmarshaller.Instance;

            return Invoke<ListPlanViolationsResponse>(request, options);
        }
#else
        internal virtual ListPlanViolationsResponse ListPlanViolations(ListPlanViolationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPlanViolationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPlanViolationsResponseUnmarshaller.Instance;

            return Invoke<ListPlanViolationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// List the violations preventing an account to change flat rate plans. An empty list
        /// means the account already fits the target plan. If you allow the ListPlanViolations
        /// permission for your account, any requestor can see all project names that violate
        /// a downgrade from all Regions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPlanViolations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPlanViolations service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListPlanViolations">REST API Reference for ListPlanViolations Operation</seealso>
        public virtual Task<ListPlanViolationsResponse> ListPlanViolationsAsync(ListPlanViolationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPlanViolationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPlanViolationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPlanViolationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the repositories that a Git connection can access. For GitHub, these are the
        /// repositories that you granted to the app installation. For GitLab, these are the projects
        /// that you're a member of, with the most recently active first. The AWS Management Console
        /// uses this operation to show the repositories that you can choose from when you create
        /// an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRepositories service method.</param>
        /// <returns>The response from the ListRepositories service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListRepositories">REST API Reference for ListRepositories Operation</seealso>
        public virtual ListRepositoriesResponse ListRepositories(ListRepositoriesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListRepositoriesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListRepositoriesResponseUnmarshaller.Instance;

            return Invoke<ListRepositoriesResponse>(request, options);
        }
#else
        internal virtual ListRepositoriesResponse ListRepositories(ListRepositoriesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListRepositoriesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListRepositoriesResponseUnmarshaller.Instance;

            return Invoke<ListRepositoriesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the repositories that a Git connection can access. For GitHub, these are the
        /// repositories that you granted to the app installation. For GitLab, these are the projects
        /// that you're a member of, with the most recently active first. The AWS Management Console
        /// uses this operation to show the repositories that you can choose from when you create
        /// an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRepositories service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListRepositories service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.GitConnectionDisconnectedException">
        /// The Git connection doesn't exist, or the Git provider no longer accepts its access.
        /// For example, the app was uninstalled or access was revoked. Reconnect the Git provider
        /// account, and then try again.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListRepositories">REST API Reference for ListRepositories Operation</seealso>
        public virtual Task<ListRepositoriesResponse> ListRepositoriesAsync(ListRepositoriesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListRepositoriesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListRepositoriesResponseUnmarshaller.Instance;

            return InvokeAsync<ListRepositoriesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the source uploads in the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSourceUploads service method.</param>
        /// <returns>The response from the ListSourceUploads service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListSourceUploads">REST API Reference for ListSourceUploads Operation</seealso>
        public virtual ListSourceUploadsResponse ListSourceUploads(ListSourceUploadsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSourceUploadsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSourceUploadsResponseUnmarshaller.Instance;

            return Invoke<ListSourceUploadsResponse>(request, options);
        }
#else
        internal virtual ListSourceUploadsResponse ListSourceUploads(ListSourceUploadsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSourceUploadsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSourceUploadsResponseUnmarshaller.Instance;

            return Invoke<ListSourceUploadsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the source uploads in the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSourceUploads service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSourceUploads service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListSourceUploads">REST API Reference for ListSourceUploads Operation</seealso>
        public virtual Task<ListSourceUploadsResponse> ListSourceUploadsAsync(ListSourceUploadsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSourceUploadsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSourceUploadsResponseUnmarshaller.Instance;

            return InvokeAsync<ListSourceUploadsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the tags for an Amplify resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Returns the tags for an Amplify resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates environment variables for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEnvironmentVariables service method.</param>
        /// <returns>The response from the PutEnvironmentVariables service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/PutEnvironmentVariables">REST API Reference for PutEnvironmentVariables Operation</seealso>
        public virtual PutEnvironmentVariablesResponse PutEnvironmentVariables(PutEnvironmentVariablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEnvironmentVariablesResponseUnmarshaller.Instance;

            return Invoke<PutEnvironmentVariablesResponse>(request, options);
        }
#else
        internal virtual PutEnvironmentVariablesResponse PutEnvironmentVariables(PutEnvironmentVariablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEnvironmentVariablesResponseUnmarshaller.Instance;

            return Invoke<PutEnvironmentVariablesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates environment variables for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEnvironmentVariables service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutEnvironmentVariables service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/PutEnvironmentVariables">REST API Reference for PutEnvironmentVariables Operation</seealso>
        public virtual Task<PutEnvironmentVariablesResponse> PutEnvironmentVariablesAsync(PutEnvironmentVariablesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEnvironmentVariablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEnvironmentVariablesResponseUnmarshaller.Instance;

            return InvokeAsync<PutEnvironmentVariablesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the identity provider configuration for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutIdentityProviderConfig service method.</param>
        /// <returns>The response from the PutIdentityProviderConfig service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/PutIdentityProviderConfig">REST API Reference for PutIdentityProviderConfig Operation</seealso>
        public virtual PutIdentityProviderConfigResponse PutIdentityProviderConfig(PutIdentityProviderConfigRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutIdentityProviderConfigResponseUnmarshaller.Instance;

            return Invoke<PutIdentityProviderConfigResponse>(request, options);
        }
#else
        internal virtual PutIdentityProviderConfigResponse PutIdentityProviderConfig(PutIdentityProviderConfigRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutIdentityProviderConfigResponseUnmarshaller.Instance;

            return Invoke<PutIdentityProviderConfigResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the identity provider configuration for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutIdentityProviderConfig service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutIdentityProviderConfig service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/PutIdentityProviderConfig">REST API Reference for PutIdentityProviderConfig Operation</seealso>
        public virtual Task<PutIdentityProviderConfigResponse> PutIdentityProviderConfigAsync(PutIdentityProviderConfigRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutIdentityProviderConfigRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutIdentityProviderConfigResponseUnmarshaller.Instance;

            return InvokeAsync<PutIdentityProviderConfigResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes cached content for a deployment of an environment by cache tag.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResetCache service method.</param>
        /// <returns>The response from the ResetCache service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ResetCache">REST API Reference for ResetCache Operation</seealso>
        public virtual ResetCacheResponse ResetCache(ResetCacheRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResetCacheRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResetCacheResponseUnmarshaller.Instance;

            return Invoke<ResetCacheResponse>(request, options);
        }
#else
        internal virtual ResetCacheResponse ResetCache(ResetCacheRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResetCacheRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResetCacheResponseUnmarshaller.Instance;

            return Invoke<ResetCacheResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes cached content for a deployment of an environment by cache tag.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResetCache service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ResetCache service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ResetCache">REST API Reference for ResetCache Operation</seealso>
        public virtual Task<ResetCacheResponse> ResetCacheAsync(ResetCacheRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResetCacheRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResetCacheResponseUnmarshaller.Instance;

            return InvokeAsync<ResetCacheResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Restores the data of the production branch to a point in time in a new branch of the
        /// Production environment. The production branch isn't changed, and no deployment uses
        /// the new branch. The name of the new branch is production- followed by the restore
        /// time in seconds since the epoch. The restore runs asynchronously. To connect to the
        /// new branch, call GetBranch with the returned branch ARN until it returns a DatabaseConnection.
        /// When you no longer need the branch, delete it with DeleteBranch. A request to restore
        /// to the same time as an earlier request returns the branch that the earlier request
        /// created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RestoreBranch service method.</param>
        /// <returns>The response from the RestoreBranch service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/RestoreBranch">REST API Reference for RestoreBranch Operation</seealso>
        public virtual RestoreBranchResponse RestoreBranch(RestoreBranchRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RestoreBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RestoreBranchResponseUnmarshaller.Instance;

            return Invoke<RestoreBranchResponse>(request, options);
        }
#else
        internal virtual RestoreBranchResponse RestoreBranch(RestoreBranchRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RestoreBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RestoreBranchResponseUnmarshaller.Instance;

            return Invoke<RestoreBranchResponse>(request, options);
        }
#endif

        /// <summary>
        /// Restores the data of the production branch to a point in time in a new branch of the
        /// Production environment. The production branch isn't changed, and no deployment uses
        /// the new branch. The name of the new branch is production- followed by the restore
        /// time in seconds since the epoch. The restore runs asynchronously. To connect to the
        /// new branch, call GetBranch with the returned branch ARN until it returns a DatabaseConnection.
        /// When you no longer need the branch, delete it with DeleteBranch. A request to restore
        /// to the same time as an earlier request returns the branch that the earlier request
        /// created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RestoreBranch service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RestoreBranch service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/RestoreBranch">REST API Reference for RestoreBranch Operation</seealso>
        public virtual Task<RestoreBranchResponse> RestoreBranchAsync(RestoreBranchRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RestoreBranchRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RestoreBranchResponseUnmarshaller.Instance;

            return InvokeAsync<RestoreBranchResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Resumes the paused backend of an app by restoring its database from a snapshot. The
        /// resume runs asynchronously. Call GetApp until the backend status is READY. You can
        /// resume only a backend that is PAUSED or PAUSING. For any other status, the request
        /// fails with a ConflictException. The operation isn't idempotent: repeating the request
        /// after the backend is RESUMING or READY fails with a ConflictException. A backend that
        /// was paused because a database reached its storage limit can't be resumed until the
        /// plan covers the size of the database or the database is deleted. A backend that used
        /// its plan's monthly allowance can't be resumed until the plan is upgraded or the allowance
        /// resets at the start of the next month (UTC). In both cases, the request fails with
        /// a ConflictException. If the account already has the maximum number of backends and
        /// the resume needs a new backend, the request fails with a ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResumeBackend service method.</param>
        /// <returns>The response from the ResumeBackend service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ResumeBackend">REST API Reference for ResumeBackend Operation</seealso>
        public virtual ResumeBackendResponse ResumeBackend(ResumeBackendRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResumeBackendRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResumeBackendResponseUnmarshaller.Instance;

            return Invoke<ResumeBackendResponse>(request, options);
        }
#else
        internal virtual ResumeBackendResponse ResumeBackend(ResumeBackendRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResumeBackendRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResumeBackendResponseUnmarshaller.Instance;

            return Invoke<ResumeBackendResponse>(request, options);
        }
#endif

        /// <summary>
        /// Resumes the paused backend of an app by restoring its database from a snapshot. The
        /// resume runs asynchronously. Call GetApp until the backend status is READY. You can
        /// resume only a backend that is PAUSED or PAUSING. For any other status, the request
        /// fails with a ConflictException. The operation isn't idempotent: repeating the request
        /// after the backend is RESUMING or READY fails with a ConflictException. A backend that
        /// was paused because a database reached its storage limit can't be resumed until the
        /// plan covers the size of the database or the database is deleted. A backend that used
        /// its plan's monthly allowance can't be resumed until the plan is upgraded or the allowance
        /// resets at the start of the next month (UTC). In both cases, the request fails with
        /// a ConflictException. If the account already has the maximum number of backends and
        /// the resume needs a new backend, the request fails with a ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ResumeBackend service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ResumeBackend service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/ResumeBackend">REST API Reference for ResumeBackend Operation</seealso>
        public virtual Task<ResumeBackendResponse> ResumeBackendAsync(ResumeBackendRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ResumeBackendRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ResumeBackendResponseUnmarshaller.Instance;

            return InvokeAsync<ResumeBackendResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Revokes an API key for a branch. A revoked key has a status of INACTIVE and is rejected.
        /// You can't reactivate a revoked key, and Amplify doesn't create a replacement key.
        /// Revoking a key that is already revoked succeeds and leaves the key INACTIVE.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeApiKey service method.</param>
        /// <returns>The response from the RevokeApiKey service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/RevokeApiKey">REST API Reference for RevokeApiKey Operation</seealso>
        public virtual RevokeApiKeyResponse RevokeApiKey(RevokeApiKeyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeApiKeyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeApiKeyResponseUnmarshaller.Instance;

            return Invoke<RevokeApiKeyResponse>(request, options);
        }
#else
        internal virtual RevokeApiKeyResponse RevokeApiKey(RevokeApiKeyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeApiKeyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeApiKeyResponseUnmarshaller.Instance;

            return Invoke<RevokeApiKeyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Revokes an API key for a branch. A revoked key has a status of INACTIVE and is rejected.
        /// You can't reactivate a revoked key, and Amplify doesn't create a replacement key.
        /// Revoking a key that is already revoked succeeds and leaves the key INACTIVE.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeApiKey service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RevokeApiKey service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/RevokeApiKey">REST API Reference for RevokeApiKey Operation</seealso>
        public virtual Task<RevokeApiKeyResponse> RevokeApiKeyAsync(RevokeApiKeyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeApiKeyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeApiKeyResponseUnmarshaller.Instance;

            return InvokeAsync<RevokeApiKeyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Rotates the client secret for the identity provider configuration of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RotateIdentityProviderSecret service method.</param>
        /// <returns>The response from the RotateIdentityProviderSecret service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/RotateIdentityProviderSecret">REST API Reference for RotateIdentityProviderSecret Operation</seealso>
        public virtual RotateIdentityProviderSecretResponse RotateIdentityProviderSecret(RotateIdentityProviderSecretRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RotateIdentityProviderSecretRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RotateIdentityProviderSecretResponseUnmarshaller.Instance;

            return Invoke<RotateIdentityProviderSecretResponse>(request, options);
        }
#else
        internal virtual RotateIdentityProviderSecretResponse RotateIdentityProviderSecret(RotateIdentityProviderSecretRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RotateIdentityProviderSecretRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RotateIdentityProviderSecretResponseUnmarshaller.Instance;

            return Invoke<RotateIdentityProviderSecretResponse>(request, options);
        }
#endif

        /// <summary>
        /// Rotates the client secret for the identity provider configuration of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RotateIdentityProviderSecret service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RotateIdentityProviderSecret service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/RotateIdentityProviderSecret">REST API Reference for RotateIdentityProviderSecret Operation</seealso>
        public virtual Task<RotateIdentityProviderSecretResponse> RotateIdentityProviderSecretAsync(RotateIdentityProviderSecretRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RotateIdentityProviderSecretRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RotateIdentityProviderSecretResponseUnmarshaller.Instance;

            return InvokeAsync<RotateIdentityProviderSecretResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts connecting a GitHub or GitLab account to your AWS account. The returned URL
        /// opens the Git provider page where you sign in and grant access. The AWS Management
        /// Console uses this operation when you connect a Git provider account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAuthorizationFlow service method.</param>
        /// <returns>The response from the StartAuthorizationFlow service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/StartAuthorizationFlow">REST API Reference for StartAuthorizationFlow Operation</seealso>
        public virtual StartAuthorizationFlowResponse StartAuthorizationFlow(StartAuthorizationFlowRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAuthorizationFlowRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAuthorizationFlowResponseUnmarshaller.Instance;

            return Invoke<StartAuthorizationFlowResponse>(request, options);
        }
#else
        internal virtual StartAuthorizationFlowResponse StartAuthorizationFlow(StartAuthorizationFlowRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAuthorizationFlowRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAuthorizationFlowResponseUnmarshaller.Instance;

            return Invoke<StartAuthorizationFlowResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts connecting a GitHub or GitLab account to your AWS account. The returned URL
        /// opens the Git provider page where you sign in and grant access. The AWS Management
        /// Console uses this operation when you connect a Git provider account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAuthorizationFlow service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAuthorizationFlow service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/StartAuthorizationFlow">REST API Reference for StartAuthorizationFlow Operation</seealso>
        public virtual Task<StartAuthorizationFlowResponse> StartAuthorizationFlowAsync(StartAuthorizationFlowRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAuthorizationFlowRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAuthorizationFlowResponseUnmarshaller.Instance;

            return InvokeAsync<StartAuthorizationFlowResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Revalidates cached content for a deployment of an environment by cache tag.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartCacheRevalidation service method.</param>
        /// <returns>The response from the StartCacheRevalidation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/StartCacheRevalidation">REST API Reference for StartCacheRevalidation Operation</seealso>
        public virtual StartCacheRevalidationResponse StartCacheRevalidation(StartCacheRevalidationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartCacheRevalidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartCacheRevalidationResponseUnmarshaller.Instance;

            return Invoke<StartCacheRevalidationResponse>(request, options);
        }
#else
        internal virtual StartCacheRevalidationResponse StartCacheRevalidation(StartCacheRevalidationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartCacheRevalidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartCacheRevalidationResponseUnmarshaller.Instance;

            return Invoke<StartCacheRevalidationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Revalidates cached content for a deployment of an environment by cache tag.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartCacheRevalidation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartCacheRevalidation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/StartCacheRevalidation">REST API Reference for StartCacheRevalidation Operation</seealso>
        public virtual Task<StartCacheRevalidationResponse> StartCacheRevalidationAsync(StartCacheRevalidationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartCacheRevalidationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartCacheRevalidationResponseUnmarshaller.Instance;

            return InvokeAsync<StartCacheRevalidationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to an Amplify resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds tags to an Amplify resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from an Amplify resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes tags from an Amplify resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the access control configuration for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessControl service method.</param>
        /// <returns>The response from the UpdateAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateAccessControl">REST API Reference for UpdateAccessControl Operation</seealso>
        public virtual UpdateAccessControlResponse UpdateAccessControl(UpdateAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAccessControlResponseUnmarshaller.Instance;

            return Invoke<UpdateAccessControlResponse>(request, options);
        }
#else
        internal virtual UpdateAccessControlResponse UpdateAccessControl(UpdateAccessControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAccessControlResponseUnmarshaller.Instance;

            return Invoke<UpdateAccessControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the access control configuration for an environment of a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAccessControl service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateAccessControl">REST API Reference for UpdateAccessControl Operation</seealso>
        public virtual Task<UpdateAccessControlResponse> UpdateAccessControlAsync(UpdateAccessControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAccessControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAccessControlResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAccessControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the traffic routing for an alias of an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAliasRouting service method.</param>
        /// <returns>The response from the UpdateAliasRouting service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateAliasRouting">REST API Reference for UpdateAliasRouting Operation</seealso>
        public virtual UpdateAliasRoutingResponse UpdateAliasRouting(UpdateAliasRoutingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAliasRoutingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAliasRoutingResponseUnmarshaller.Instance;

            return Invoke<UpdateAliasRoutingResponse>(request, options);
        }
#else
        internal virtual UpdateAliasRoutingResponse UpdateAliasRouting(UpdateAliasRoutingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAliasRoutingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAliasRoutingResponseUnmarshaller.Instance;

            return Invoke<UpdateAliasRoutingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the traffic routing for an alias of an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAliasRouting service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAliasRouting service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateAliasRouting">REST API Reference for UpdateAliasRouting Operation</seealso>
        public virtual Task<UpdateAliasRoutingResponse> UpdateAliasRoutingAsync(UpdateAliasRoutingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAliasRoutingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAliasRoutingResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAliasRoutingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateApp service method.</param>
        /// <returns>The response from the UpdateApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateApp">REST API Reference for UpdateApp Operation</seealso>
        public virtual UpdateAppResponse UpdateApp(UpdateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppResponseUnmarshaller.Instance;

            return Invoke<UpdateAppResponse>(request, options);
        }
#else
        internal virtual UpdateAppResponse UpdateApp(UpdateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppResponseUnmarshaller.Instance;

            return Invoke<UpdateAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateApp service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateApp">REST API Reference for UpdateApp Operation</seealso>
        public virtual Task<UpdateAppResponse> UpdateAppAsync(UpdateAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a domain association for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDomainAssociation service method.</param>
        /// <returns>The response from the UpdateDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateDomainAssociation">REST API Reference for UpdateDomainAssociation Operation</seealso>
        public virtual UpdateDomainAssociationResponse UpdateDomainAssociation(UpdateDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<UpdateDomainAssociationResponse>(request, options);
        }
#else
        internal virtual UpdateDomainAssociationResponse UpdateDomainAssociation(UpdateDomainAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateDomainAssociationResponseUnmarshaller.Instance;

            return Invoke<UpdateDomainAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a domain association for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDomainAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateDomainAssociation service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateDomainAssociation">REST API Reference for UpdateDomainAssociation Operation</seealso>
        public virtual Task<UpdateDomainAssociationResponse> UpdateDomainAssociationAsync(UpdateDomainAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateDomainAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateDomainAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateDomainAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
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
        /// Updates an environment for a Gen 3 app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for your account.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        public virtual Task<UpdateEnvironmentResponse> UpdateEnvironmentAsync(UpdateEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an integration configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateIntegrationConfiguration service method.</param>
        /// <returns>The response from the UpdateIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateIntegrationConfiguration">REST API Reference for UpdateIntegrationConfiguration Operation</seealso>
        public virtual UpdateIntegrationConfigurationResponse UpdateIntegrationConfiguration(UpdateIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<UpdateIntegrationConfigurationResponse>(request, options);
        }
#else
        internal virtual UpdateIntegrationConfigurationResponse UpdateIntegrationConfiguration(UpdateIntegrationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateIntegrationConfigurationResponseUnmarshaller.Instance;

            return Invoke<UpdateIntegrationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an integration configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateIntegrationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateIntegrationConfiguration service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateIntegrationConfiguration">REST API Reference for UpdateIntegrationConfiguration Operation</seealso>
        public virtual Task<UpdateIntegrationConfigurationResponse> UpdateIntegrationConfigurationAsync(UpdateIntegrationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateIntegrationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateIntegrationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateIntegrationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateNetworkConnector service method.</param>
        /// <returns>The response from the UpdateNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateNetworkConnector">REST API Reference for UpdateNetworkConnector Operation</seealso>
        public virtual UpdateNetworkConnectorResponse UpdateNetworkConnector(UpdateNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<UpdateNetworkConnectorResponse>(request, options);
        }
#else
        internal virtual UpdateNetworkConnectorResponse UpdateNetworkConnector(UpdateNetworkConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateNetworkConnectorResponseUnmarshaller.Instance;

            return Invoke<UpdateNetworkConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a network connector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateNetworkConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateNetworkConnector service method, as returned by AmplifyGen3.</returns>
        /// <exception cref="Amazon.AmplifyGen3.Model.AccessDeniedException">
        /// You do not have sufficient permissions to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.InternalServerException">
        /// An internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ThrottlingException">
        /// The request was denied because the request rate exceeds the allowed limit.
        /// </exception>
        /// <exception cref="Amazon.AmplifyGen3.Model.ValidationException">
        /// The request contains invalid parameters or is otherwise malformed.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/amplifygen3-2025-09-18/UpdateNetworkConnector">REST API Reference for UpdateNetworkConnector Operation</seealso>
        public virtual Task<UpdateNetworkConnectorResponse> UpdateNetworkConnectorAsync(UpdateNetworkConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateNetworkConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateNetworkConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateNetworkConnectorResponse>(request, options, cancellationToken);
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
