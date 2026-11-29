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
using Amazon.BackupExternal.Model;
using Amazon.BackupExternal.Model.Internal.MarshallTransformations;
using Amazon.BackupExternal.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.BackupExternal
{
    /// <summary>
    /// <para>Implementation for accessing BackupExternal</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Provides operations to manage appliances, resource providers, and resource targets
    /// in AWS Backup External.
    /// </summary>
    public partial class AmazonBackupExternalClient : AmazonServiceClient, IAmazonBackupExternal
    {
        private static IServiceMetadata serviceMetadata = new AmazonBackupExternalMetadata();
        private IBackupExternalPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IBackupExternalPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new BackupExternalPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonBackupExternalClient with the credentials loaded from the application's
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
        public AmazonBackupExternalClient() : base(new AmazonBackupExternalConfig()) { }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with the credentials loaded from the application's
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
        public AmazonBackupExternalClient(RegionEndpoint region) : base(new AmazonBackupExternalConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonBackupExternalClient Configuration Object</param>
        public AmazonBackupExternalClient(AmazonBackupExternalConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonBackupExternalClient(AWSCredentials credentials)
            : this(credentials, new AmazonBackupExternalConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonBackupExternalClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonBackupExternalConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Credentials and an
        /// AmazonBackupExternalClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonBackupExternalClient Configuration Object</param>
        public AmazonBackupExternalClient(AWSCredentials credentials, AmazonBackupExternalConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonBackupExternalClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonBackupExternalConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonBackupExternalClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonBackupExternalConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonBackupExternalClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonBackupExternalClient Configuration Object</param>
        public AmazonBackupExternalClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonBackupExternalConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonBackupExternalClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonBackupExternalConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonBackupExternalClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonBackupExternalConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonBackupExternalClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonBackupExternalClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonBackupExternalClient Configuration Object</param>
        public AmazonBackupExternalClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonBackupExternalConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonBackupExternalEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonBackupExternalAuthSchemeHandler());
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
        /// Associates a disk with the specified appliance node for data or metadata storage.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateDisk service method.</param>
        /// <returns>The response from the AssociateDisk service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/AssociateDisk">REST API Reference for AssociateDisk Operation</seealso>
        public virtual AssociateDiskResponse AssociateDisk(AssociateDiskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateDiskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateDiskResponseUnmarshaller.Instance;

            return Invoke<AssociateDiskResponse>(request, options);
        }
#else
        internal virtual AssociateDiskResponse AssociateDisk(AssociateDiskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateDiskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateDiskResponseUnmarshaller.Instance;

            return Invoke<AssociateDiskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates a disk with the specified appliance node for data or metadata storage.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateDisk service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateDisk service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/AssociateDisk">REST API Reference for AssociateDisk Operation</seealso>
        public virtual Task<AssociateDiskResponse> AssociateDiskAsync(AssociateDiskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateDiskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateDiskResponseUnmarshaller.Instance;

            return InvokeAsync<AssociateDiskResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an appliance with the specified network configuration and returns its activation
        /// information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAppliance service method.</param>
        /// <returns>The response from the CreateAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/CreateAppliance">REST API Reference for CreateAppliance Operation</seealso>
        public virtual CreateApplianceResponse CreateAppliance(CreateApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateApplianceResponseUnmarshaller.Instance;

            return Invoke<CreateApplianceResponse>(request, options);
        }
#else
        internal virtual CreateApplianceResponse CreateAppliance(CreateApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateApplianceResponseUnmarshaller.Instance;

            return Invoke<CreateApplianceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an appliance with the specified network configuration and returns its activation
        /// information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAppliance service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/CreateAppliance">REST API Reference for CreateAppliance Operation</seealso>
        public virtual Task<CreateApplianceResponse> CreateApplianceAsync(CreateApplianceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateApplianceResponseUnmarshaller.Instance;

            return InvokeAsync<CreateApplianceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a resource provider on the specified appliance with configuration for the
        /// provider and its resource targets.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateResourceProvider service method.</param>
        /// <returns>The response from the CreateResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/CreateResourceProvider">REST API Reference for CreateResourceProvider Operation</seealso>
        public virtual CreateResourceProviderResponse CreateResourceProvider(CreateResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateResourceProviderResponseUnmarshaller.Instance;

            return Invoke<CreateResourceProviderResponse>(request, options);
        }
#else
        internal virtual CreateResourceProviderResponse CreateResourceProvider(CreateResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateResourceProviderResponseUnmarshaller.Instance;

            return Invoke<CreateResourceProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a resource provider on the specified appliance with configuration for the
        /// provider and its resource targets.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateResourceProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/CreateResourceProvider">REST API Reference for CreateResourceProvider Operation</seealso>
        public virtual Task<CreateResourceProviderResponse> CreateResourceProviderAsync(CreateResourceProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateResourceProviderResponseUnmarshaller.Instance;

            return InvokeAsync<CreateResourceProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAppliance service method.</param>
        /// <returns>The response from the DeleteAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteAppliance">REST API Reference for DeleteAppliance Operation</seealso>
        public virtual DeleteApplianceResponse DeleteAppliance(DeleteApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteApplianceResponseUnmarshaller.Instance;

            return Invoke<DeleteApplianceResponse>(request, options);
        }
#else
        internal virtual DeleteApplianceResponse DeleteAppliance(DeleteApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteApplianceResponseUnmarshaller.Instance;

            return Invoke<DeleteApplianceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAppliance service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteAppliance">REST API Reference for DeleteAppliance Operation</seealso>
        public virtual Task<DeleteApplianceResponse> DeleteApplianceAsync(DeleteApplianceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteApplianceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteApplianceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified node from an appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteNode service method.</param>
        /// <returns>The response from the DeleteNode service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteNode">REST API Reference for DeleteNode Operation</seealso>
        public virtual DeleteNodeResponse DeleteNode(DeleteNodeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNodeResponseUnmarshaller.Instance;

            return Invoke<DeleteNodeResponse>(request, options);
        }
#else
        internal virtual DeleteNodeResponse DeleteNode(DeleteNodeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNodeResponseUnmarshaller.Instance;

            return Invoke<DeleteNodeResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified node from an appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteNode service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteNode service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteNode">REST API Reference for DeleteNode Operation</seealso>
        public virtual Task<DeleteNodeResponse> DeleteNodeAsync(DeleteNodeRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNodeResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteNodeResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified resource provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourceProvider service method.</param>
        /// <returns>The response from the DeleteResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteResourceProvider">REST API Reference for DeleteResourceProvider Operation</seealso>
        public virtual DeleteResourceProviderResponse DeleteResourceProvider(DeleteResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourceProviderResponseUnmarshaller.Instance;

            return Invoke<DeleteResourceProviderResponse>(request, options);
        }
#else
        internal virtual DeleteResourceProviderResponse DeleteResourceProvider(DeleteResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourceProviderResponseUnmarshaller.Instance;

            return Invoke<DeleteResourceProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified resource provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourceProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteResourceProvider">REST API Reference for DeleteResourceProvider Operation</seealso>
        public virtual Task<DeleteResourceProviderResponse> DeleteResourceProviderAsync(DeleteResourceProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourceProviderResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteResourceProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified resource target.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourceTarget service method.</param>
        /// <returns>The response from the DeleteResourceTarget service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteResourceTarget">REST API Reference for DeleteResourceTarget Operation</seealso>
        public virtual DeleteResourceTargetResponse DeleteResourceTarget(DeleteResourceTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourceTargetResponseUnmarshaller.Instance;

            return Invoke<DeleteResourceTargetResponse>(request, options);
        }
#else
        internal virtual DeleteResourceTargetResponse DeleteResourceTarget(DeleteResourceTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourceTargetResponseUnmarshaller.Instance;

            return Invoke<DeleteResourceTargetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified resource target.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourceTarget service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteResourceTarget service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/DeleteResourceTarget">REST API Reference for DeleteResourceTarget Operation</seealso>
        public virtual Task<DeleteResourceTargetResponse> DeleteResourceTargetAsync(DeleteResourceTargetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteResourceTargetResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteResourceTargetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns activation credentials and image information for the specified appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetActivationCredentials service method.</param>
        /// <returns>The response from the GetActivationCredentials service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetActivationCredentials">REST API Reference for GetActivationCredentials Operation</seealso>
        public virtual GetActivationCredentialsResponse GetActivationCredentials(GetActivationCredentialsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetActivationCredentialsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetActivationCredentialsResponseUnmarshaller.Instance;

            return Invoke<GetActivationCredentialsResponse>(request, options);
        }
#else
        internal virtual GetActivationCredentialsResponse GetActivationCredentials(GetActivationCredentialsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetActivationCredentialsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetActivationCredentialsResponseUnmarshaller.Instance;

            return Invoke<GetActivationCredentialsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns activation credentials and image information for the specified appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetActivationCredentials service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetActivationCredentials service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetActivationCredentials">REST API Reference for GetActivationCredentials Operation</seealso>
        public virtual Task<GetActivationCredentialsResponse> GetActivationCredentialsAsync(GetActivationCredentialsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetActivationCredentialsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetActivationCredentialsResponseUnmarshaller.Instance;

            return InvokeAsync<GetActivationCredentialsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the agent installer download URL and version for the specified appliance and
        /// platform.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentDownload service method.</param>
        /// <returns>The response from the GetAgentDownload service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetAgentDownload">REST API Reference for GetAgentDownload Operation</seealso>
        public virtual GetAgentDownloadResponse GetAgentDownload(GetAgentDownloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentDownloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentDownloadResponseUnmarshaller.Instance;

            return Invoke<GetAgentDownloadResponse>(request, options);
        }
#else
        internal virtual GetAgentDownloadResponse GetAgentDownload(GetAgentDownloadRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentDownloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentDownloadResponseUnmarshaller.Instance;

            return Invoke<GetAgentDownloadResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the agent installer download URL and version for the specified appliance and
        /// platform.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentDownload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgentDownload service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetAgentDownload">REST API Reference for GetAgentDownload Operation</seealso>
        public virtual Task<GetAgentDownloadResponse> GetAgentDownloadAsync(GetAgentDownloadRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentDownloadRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentDownloadResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgentDownloadResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the current auto-upgrade settings for an appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentUpgradeSettings service method.</param>
        /// <returns>The response from the GetAgentUpgradeSettings service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetAgentUpgradeSettings">REST API Reference for GetAgentUpgradeSettings Operation</seealso>
        public virtual GetAgentUpgradeSettingsResponse GetAgentUpgradeSettings(GetAgentUpgradeSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentUpgradeSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentUpgradeSettingsResponseUnmarshaller.Instance;

            return Invoke<GetAgentUpgradeSettingsResponse>(request, options);
        }
#else
        internal virtual GetAgentUpgradeSettingsResponse GetAgentUpgradeSettings(GetAgentUpgradeSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentUpgradeSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentUpgradeSettingsResponseUnmarshaller.Instance;

            return Invoke<GetAgentUpgradeSettingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the current auto-upgrade settings for an appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentUpgradeSettings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgentUpgradeSettings service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetAgentUpgradeSettings">REST API Reference for GetAgentUpgradeSettings Operation</seealso>
        public virtual Task<GetAgentUpgradeSettingsResponse> GetAgentUpgradeSettingsAsync(GetAgentUpgradeSettingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAgentUpgradeSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAgentUpgradeSettingsResponseUnmarshaller.Instance;

            return InvokeAsync<GetAgentUpgradeSettingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the configuration and status of the specified appliance. To retrieve the nodes
        /// belonging to the appliance, use ListNodes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppliance service method.</param>
        /// <returns>The response from the GetAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetAppliance">REST API Reference for GetAppliance Operation</seealso>
        public virtual GetApplianceResponse GetAppliance(GetApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApplianceResponseUnmarshaller.Instance;

            return Invoke<GetApplianceResponse>(request, options);
        }
#else
        internal virtual GetApplianceResponse GetAppliance(GetApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApplianceResponseUnmarshaller.Instance;

            return Invoke<GetApplianceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the configuration and status of the specified appliance. To retrieve the nodes
        /// belonging to the appliance, use ListNodes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppliance service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetAppliance">REST API Reference for GetAppliance Operation</seealso>
        public virtual Task<GetApplianceResponse> GetApplianceAsync(GetApplianceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApplianceResponseUnmarshaller.Instance;

            return InvokeAsync<GetApplianceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns appliance sizing recommendations for the specified workloads and projection
        /// period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApplianceSizingRecommendation service method.</param>
        /// <returns>The response from the GetApplianceSizingRecommendation service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetApplianceSizingRecommendation">REST API Reference for GetApplianceSizingRecommendation Operation</seealso>
        public virtual GetApplianceSizingRecommendationResponse GetApplianceSizingRecommendation(GetApplianceSizingRecommendationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApplianceSizingRecommendationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApplianceSizingRecommendationResponseUnmarshaller.Instance;

            return Invoke<GetApplianceSizingRecommendationResponse>(request, options);
        }
#else
        internal virtual GetApplianceSizingRecommendationResponse GetApplianceSizingRecommendation(GetApplianceSizingRecommendationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApplianceSizingRecommendationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApplianceSizingRecommendationResponseUnmarshaller.Instance;

            return Invoke<GetApplianceSizingRecommendationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns appliance sizing recommendations for the specified workloads and projection
        /// period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApplianceSizingRecommendation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetApplianceSizingRecommendation service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetApplianceSizingRecommendation">REST API Reference for GetApplianceSizingRecommendation Operation</seealso>
        public virtual Task<GetApplianceSizingRecommendationResponse> GetApplianceSizingRecommendationAsync(GetApplianceSizingRecommendationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetApplianceSizingRecommendationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetApplianceSizingRecommendationResponseUnmarshaller.Instance;

            return InvokeAsync<GetApplianceSizingRecommendationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns information about the specified appliance node.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetNode service method.</param>
        /// <returns>The response from the GetNode service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetNode">REST API Reference for GetNode Operation</seealso>
        public virtual GetNodeResponse GetNode(GetNodeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNodeResponseUnmarshaller.Instance;

            return Invoke<GetNodeResponse>(request, options);
        }
#else
        internal virtual GetNodeResponse GetNode(GetNodeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNodeResponseUnmarshaller.Instance;

            return Invoke<GetNodeResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns information about the specified appliance node.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetNode service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetNode service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetNode">REST API Reference for GetNode Operation</seealso>
        public virtual Task<GetNodeResponse> GetNodeAsync(GetNodeRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNodeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNodeResponseUnmarshaller.Instance;

            return InvokeAsync<GetNodeResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns configuration, metadata, and status information for the specified resource
        /// provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceProvider service method.</param>
        /// <returns>The response from the GetResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetResourceProvider">REST API Reference for GetResourceProvider Operation</seealso>
        public virtual GetResourceProviderResponse GetResourceProvider(GetResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceProviderResponseUnmarshaller.Instance;

            return Invoke<GetResourceProviderResponse>(request, options);
        }
#else
        internal virtual GetResourceProviderResponse GetResourceProvider(GetResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceProviderResponseUnmarshaller.Instance;

            return Invoke<GetResourceProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns configuration, metadata, and status information for the specified resource
        /// provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetResourceProvider">REST API Reference for GetResourceProvider Operation</seealso>
        public virtual Task<GetResourceProviderResponse> GetResourceProviderAsync(GetResourceProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceProviderResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourceProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns configuration, metadata, and status information for the specified resource
        /// target.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceTarget service method.</param>
        /// <returns>The response from the GetResourceTarget service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetResourceTarget">REST API Reference for GetResourceTarget Operation</seealso>
        public virtual GetResourceTargetResponse GetResourceTarget(GetResourceTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceTargetResponseUnmarshaller.Instance;

            return Invoke<GetResourceTargetResponse>(request, options);
        }
#else
        internal virtual GetResourceTargetResponse GetResourceTarget(GetResourceTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceTargetResponseUnmarshaller.Instance;

            return Invoke<GetResourceTargetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns configuration, metadata, and status information for the specified resource
        /// target.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceTarget service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourceTarget service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/GetResourceTarget">REST API Reference for GetResourceTarget Operation</seealso>
        public virtual Task<GetResourceTargetResponse> GetResourceTargetAsync(GetResourceTargetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceTargetResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourceTargetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of appliances. Use the pagination token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAppliances service method.</param>
        /// <returns>The response from the ListAppliances service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListAppliances">REST API Reference for ListAppliances Operation</seealso>
        public virtual ListAppliancesResponse ListAppliances(ListAppliancesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppliancesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppliancesResponseUnmarshaller.Instance;

            return Invoke<ListAppliancesResponse>(request, options);
        }
#else
        internal virtual ListAppliancesResponse ListAppliances(ListAppliancesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppliancesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppliancesResponseUnmarshaller.Instance;

            return Invoke<ListAppliancesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of appliances. Use the pagination token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAppliances service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAppliances service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListAppliances">REST API Reference for ListAppliances Operation</seealso>
        public virtual Task<ListAppliancesResponse> ListAppliancesAsync(ListAppliancesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppliancesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppliancesResponseUnmarshaller.Instance;

            return InvokeAsync<ListAppliancesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of disks attached to the specified appliance node. Use the pagination
        /// token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDisks service method.</param>
        /// <returns>The response from the ListDisks service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListDisks">REST API Reference for ListDisks Operation</seealso>
        public virtual ListDisksResponse ListDisks(ListDisksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDisksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDisksResponseUnmarshaller.Instance;

            return Invoke<ListDisksResponse>(request, options);
        }
#else
        internal virtual ListDisksResponse ListDisks(ListDisksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDisksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDisksResponseUnmarshaller.Instance;

            return Invoke<ListDisksResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of disks attached to the specified appliance node. Use the pagination
        /// token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDisks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDisks service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListDisks">REST API Reference for ListDisks Operation</seealso>
        public virtual Task<ListDisksResponse> ListDisksAsync(ListDisksRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDisksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDisksResponseUnmarshaller.Instance;

            return InvokeAsync<ListDisksResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of nodes belonging to the specified appliance. Use the pagination token
        /// to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListNodes service method.</param>
        /// <returns>The response from the ListNodes service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListNodes">REST API Reference for ListNodes Operation</seealso>
        public virtual ListNodesResponse ListNodes(ListNodesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNodesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNodesResponseUnmarshaller.Instance;

            return Invoke<ListNodesResponse>(request, options);
        }
#else
        internal virtual ListNodesResponse ListNodes(ListNodesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNodesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNodesResponseUnmarshaller.Instance;

            return Invoke<ListNodesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of nodes belonging to the specified appliance. Use the pagination token
        /// to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListNodes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListNodes service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListNodes">REST API Reference for ListNodes Operation</seealso>
        public virtual Task<ListNodesResponse> ListNodesAsync(ListNodesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNodesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNodesResponseUnmarshaller.Instance;

            return InvokeAsync<ListNodesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of resource providers, optionally filtered by appliance or provider
        /// type. Use the pagination token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResourceProviders service method.</param>
        /// <returns>The response from the ListResourceProviders service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListResourceProviders">REST API Reference for ListResourceProviders Operation</seealso>
        public virtual ListResourceProvidersResponse ListResourceProviders(ListResourceProvidersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourceProvidersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourceProvidersResponseUnmarshaller.Instance;

            return Invoke<ListResourceProvidersResponse>(request, options);
        }
#else
        internal virtual ListResourceProvidersResponse ListResourceProviders(ListResourceProvidersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourceProvidersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourceProvidersResponseUnmarshaller.Instance;

            return Invoke<ListResourceProvidersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of resource providers, optionally filtered by appliance or provider
        /// type. Use the pagination token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResourceProviders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListResourceProviders service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListResourceProviders">REST API Reference for ListResourceProviders Operation</seealso>
        public virtual Task<ListResourceProvidersResponse> ListResourceProvidersAsync(ListResourceProvidersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourceProvidersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourceProvidersResponseUnmarshaller.Instance;

            return InvokeAsync<ListResourceProvidersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of resource targets, optionally filtered by resource provider or target
        /// type. Use the pagination token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResourceTargets service method.</param>
        /// <returns>The response from the ListResourceTargets service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListResourceTargets">REST API Reference for ListResourceTargets Operation</seealso>
        public virtual ListResourceTargetsResponse ListResourceTargets(ListResourceTargetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourceTargetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourceTargetsResponseUnmarshaller.Instance;

            return Invoke<ListResourceTargetsResponse>(request, options);
        }
#else
        internal virtual ListResourceTargetsResponse ListResourceTargets(ListResourceTargetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourceTargetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourceTargetsResponseUnmarshaller.Instance;

            return Invoke<ListResourceTargetsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of resource targets, optionally filtered by resource provider or target
        /// type. Use the pagination token to retrieve additional results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResourceTargets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListResourceTargets service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListResourceTargets">REST API Reference for ListResourceTargets Operation</seealso>
        public virtual Task<ListResourceTargetsResponse> ListResourceTargetsAsync(ListResourceTargetsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourceTargetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourceTargetsResponseUnmarshaller.Instance;

            return InvokeAsync<ListResourceTargetsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the tags associated with the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTags service method.</param>
        /// <returns>The response from the ListTags service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListTags">REST API Reference for ListTags Operation</seealso>
        public virtual ListTagsResponse ListTags(ListTagsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsResponseUnmarshaller.Instance;

            return Invoke<ListTagsResponse>(request, options);
        }
#else
        internal virtual ListTagsResponse ListTags(ListTagsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsResponseUnmarshaller.Instance;

            return Invoke<ListTagsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the tags associated with the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTags service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTags service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/ListTags">REST API Reference for ListTags Operation</seealso>
        public virtual Task<ListTagsResponse> ListTagsAsync(ListTagsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Configures per-appliance daily auto-upgrade settings. When `EnableAutoUpgrade` is
        /// true, `StartHourUtc` and `EndHourUtc` are required and define the daily UTC window
        /// during which the appliance may be upgraded automatically. The upgrade fires once daily
        /// at a random time within the configured window. Validation rules: - If EnableAutoUpgrade=true,
        /// StartHourUtc and EndHourUtc MUST both be provided. - If EnableAutoUpgrade=false, StartHourUtc
        /// and EndHourUtc are ignored. - Wrap-around is supported (e.g., StartHourUtc=22, EndHourUtc=4
        /// means 10pm-4am UTC). - Window must be ≥1 hour (StartHourUtc != EndHourUtc).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAgentUpgradeSettings service method.</param>
        /// <returns>The response from the PutAgentUpgradeSettings service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/PutAgentUpgradeSettings">REST API Reference for PutAgentUpgradeSettings Operation</seealso>
        public virtual PutAgentUpgradeSettingsResponse PutAgentUpgradeSettings(PutAgentUpgradeSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAgentUpgradeSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAgentUpgradeSettingsResponseUnmarshaller.Instance;

            return Invoke<PutAgentUpgradeSettingsResponse>(request, options);
        }
#else
        internal virtual PutAgentUpgradeSettingsResponse PutAgentUpgradeSettings(PutAgentUpgradeSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAgentUpgradeSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAgentUpgradeSettingsResponseUnmarshaller.Instance;

            return Invoke<PutAgentUpgradeSettingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Configures per-appliance daily auto-upgrade settings. When `EnableAutoUpgrade` is
        /// true, `StartHourUtc` and `EndHourUtc` are required and define the daily UTC window
        /// during which the appliance may be upgraded automatically. The upgrade fires once daily
        /// at a random time within the configured window. Validation rules: - If EnableAutoUpgrade=true,
        /// StartHourUtc and EndHourUtc MUST both be provided. - If EnableAutoUpgrade=false, StartHourUtc
        /// and EndHourUtc are ignored. - Wrap-around is supported (e.g., StartHourUtc=22, EndHourUtc=4
        /// means 10pm-4am UTC). - Window must be ≥1 hour (StartHourUtc != EndHourUtc).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAgentUpgradeSettings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAgentUpgradeSettings service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/PutAgentUpgradeSettings">REST API Reference for PutAgentUpgradeSettings Operation</seealso>
        public virtual Task<PutAgentUpgradeSettingsResponse> PutAgentUpgradeSettingsAsync(PutAgentUpgradeSettingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAgentUpgradeSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAgentUpgradeSettingsResponseUnmarshaller.Instance;

            return InvokeAsync<PutAgentUpgradeSettingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts an agent upgrade for the specified resource provider. Returns the date and
        /// time that the upgrade started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceProviderAgentUpgrade service method.</param>
        /// <returns>The response from the StartResourceProviderAgentUpgrade service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/StartResourceProviderAgentUpgrade">REST API Reference for StartResourceProviderAgentUpgrade Operation</seealso>
        public virtual StartResourceProviderAgentUpgradeResponse StartResourceProviderAgentUpgrade(StartResourceProviderAgentUpgradeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderAgentUpgradeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderAgentUpgradeResponseUnmarshaller.Instance;

            return Invoke<StartResourceProviderAgentUpgradeResponse>(request, options);
        }
#else
        internal virtual StartResourceProviderAgentUpgradeResponse StartResourceProviderAgentUpgrade(StartResourceProviderAgentUpgradeRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderAgentUpgradeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderAgentUpgradeResponseUnmarshaller.Instance;

            return Invoke<StartResourceProviderAgentUpgradeResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts an agent upgrade for the specified resource provider. Returns the date and
        /// time that the upgrade started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceProviderAgentUpgrade service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartResourceProviderAgentUpgrade service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/StartResourceProviderAgentUpgrade">REST API Reference for StartResourceProviderAgentUpgrade Operation</seealso>
        public virtual Task<StartResourceProviderAgentUpgradeResponse> StartResourceProviderAgentUpgradeAsync(StartResourceProviderAgentUpgradeRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderAgentUpgradeRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderAgentUpgradeResponseUnmarshaller.Instance;

            return InvokeAsync<StartResourceProviderAgentUpgradeResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts migration of the specified resource provider to another appliance. Returns
        /// the date and time that migration started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceProviderMigration service method.</param>
        /// <returns>The response from the StartResourceProviderMigration service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/StartResourceProviderMigration">REST API Reference for StartResourceProviderMigration Operation</seealso>
        public virtual StartResourceProviderMigrationResponse StartResourceProviderMigration(StartResourceProviderMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderMigrationResponseUnmarshaller.Instance;

            return Invoke<StartResourceProviderMigrationResponse>(request, options);
        }
#else
        internal virtual StartResourceProviderMigrationResponse StartResourceProviderMigration(StartResourceProviderMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderMigrationResponseUnmarshaller.Instance;

            return Invoke<StartResourceProviderMigrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts migration of the specified resource provider to another appliance. Returns
        /// the date and time that migration started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceProviderMigration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartResourceProviderMigration service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/StartResourceProviderMigration">REST API Reference for StartResourceProviderMigration Operation</seealso>
        public virtual Task<StartResourceProviderMigrationResponse> StartResourceProviderMigrationAsync(StartResourceProviderMigrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderMigrationResponseUnmarshaller.Instance;

            return InvokeAsync<StartResourceProviderMigrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts synchronization of the resource targets for the specified resource provider.
        /// Returns the date and time that synchronization started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceProviderSync service method.</param>
        /// <returns>The response from the StartResourceProviderSync service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/StartResourceProviderSync">REST API Reference for StartResourceProviderSync Operation</seealso>
        public virtual StartResourceProviderSyncResponse StartResourceProviderSync(StartResourceProviderSyncRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderSyncRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderSyncResponseUnmarshaller.Instance;

            return Invoke<StartResourceProviderSyncResponse>(request, options);
        }
#else
        internal virtual StartResourceProviderSyncResponse StartResourceProviderSync(StartResourceProviderSyncRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderSyncRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderSyncResponseUnmarshaller.Instance;

            return Invoke<StartResourceProviderSyncResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts synchronization of the resource targets for the specified resource provider.
        /// Returns the date and time that synchronization started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceProviderSync service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartResourceProviderSync service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/StartResourceProviderSync">REST API Reference for StartResourceProviderSync Operation</seealso>
        public virtual Task<StartResourceProviderSyncResponse> StartResourceProviderSyncAsync(StartResourceProviderSyncRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceProviderSyncRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceProviderSyncResponseUnmarshaller.Instance;

            return InvokeAsync<StartResourceProviderSyncResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or updates tags on the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds or updates tags on the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the specified tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes the specified tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name, configuration, or operation mode of the specified appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAppliance service method.</param>
        /// <returns>The response from the UpdateAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UpdateAppliance">REST API Reference for UpdateAppliance Operation</seealso>
        public virtual UpdateApplianceResponse UpdateAppliance(UpdateApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateApplianceResponseUnmarshaller.Instance;

            return Invoke<UpdateApplianceResponse>(request, options);
        }
#else
        internal virtual UpdateApplianceResponse UpdateAppliance(UpdateApplianceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateApplianceResponseUnmarshaller.Instance;

            return Invoke<UpdateApplianceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the name, configuration, or operation mode of the specified appliance.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAppliance service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAppliance service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UpdateAppliance">REST API Reference for UpdateAppliance Operation</seealso>
        public virtual Task<UpdateApplianceResponse> UpdateApplianceAsync(UpdateApplianceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateApplianceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateApplianceResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateApplianceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the configuration of the specified resource provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateResourceProvider service method.</param>
        /// <returns>The response from the UpdateResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UpdateResourceProvider">REST API Reference for UpdateResourceProvider Operation</seealso>
        public virtual UpdateResourceProviderResponse UpdateResourceProvider(UpdateResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateResourceProviderResponseUnmarshaller.Instance;

            return Invoke<UpdateResourceProviderResponse>(request, options);
        }
#else
        internal virtual UpdateResourceProviderResponse UpdateResourceProvider(UpdateResourceProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateResourceProviderResponseUnmarshaller.Instance;

            return Invoke<UpdateResourceProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the configuration of the specified resource provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateResourceProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateResourceProvider service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UpdateResourceProvider">REST API Reference for UpdateResourceProvider Operation</seealso>
        public virtual Task<UpdateResourceProviderResponse> UpdateResourceProviderAsync(UpdateResourceProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateResourceProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateResourceProviderResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateResourceProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name or backup configuration of the specified resource target.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateResourceTarget service method.</param>
        /// <returns>The response from the UpdateResourceTarget service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UpdateResourceTarget">REST API Reference for UpdateResourceTarget Operation</seealso>
        public virtual UpdateResourceTargetResponse UpdateResourceTarget(UpdateResourceTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateResourceTargetResponseUnmarshaller.Instance;

            return Invoke<UpdateResourceTargetResponse>(request, options);
        }
#else
        internal virtual UpdateResourceTargetResponse UpdateResourceTarget(UpdateResourceTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateResourceTargetResponseUnmarshaller.Instance;

            return Invoke<UpdateResourceTargetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the name or backup configuration of the specified resource target.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateResourceTarget service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateResourceTarget service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/UpdateResourceTarget">REST API Reference for UpdateResourceTarget Operation</seealso>
        public virtual Task<UpdateResourceTargetResponse> UpdateResourceTargetAsync(UpdateResourceTargetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateResourceTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateResourceTargetResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateResourceTargetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Verifies the specified nodes, which must have a status of `PENDING_VERIFICATION`,
        /// so that they can be added to the appliance. Returns the updated management status
        /// of each node.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the VerifyNodes service method.</param>
        /// <returns>The response from the VerifyNodes service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/VerifyNodes">REST API Reference for VerifyNodes Operation</seealso>
        public virtual VerifyNodesResponse VerifyNodes(VerifyNodesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyNodesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyNodesResponseUnmarshaller.Instance;

            return Invoke<VerifyNodesResponse>(request, options);
        }
#else
        internal virtual VerifyNodesResponse VerifyNodes(VerifyNodesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyNodesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyNodesResponseUnmarshaller.Instance;

            return Invoke<VerifyNodesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Verifies the specified nodes, which must have a status of `PENDING_VERIFICATION`,
        /// so that they can be added to the appliance. Returns the updated management status
        /// of each node.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the VerifyNodes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the VerifyNodes service method, as returned by BackupExternal.</returns>
        /// <exception cref="Amazon.BackupExternal.Model.AccessDeniedException">
        /// The request was denied because you do not have permission to perform the requested
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ConflictException">
        /// The request conflicts with the current state of the specified resource.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.InternalServerException">
        /// The request failed because of an internal server error.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ResourceNotFoundException">
        /// The specified resource was not found.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ThrottlingException">
        /// The request was denied because the request rate is too high.
        /// </exception>
        /// <exception cref="Amazon.BackupExternal.Model.ValidationException">
        /// The request contains invalid parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/backup-external-2026-01-01/VerifyNodes">REST API Reference for VerifyNodes Operation</seealso>
        public virtual Task<VerifyNodesResponse> VerifyNodesAsync(VerifyNodesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyNodesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyNodesResponseUnmarshaller.Instance;

            return InvokeAsync<VerifyNodesResponse>(request, options, cancellationToken);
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
