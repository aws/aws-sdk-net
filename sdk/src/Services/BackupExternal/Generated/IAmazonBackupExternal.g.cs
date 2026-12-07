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
using Amazon.BackupExternal.Model;

#pragma warning disable CS1570

namespace Amazon.BackupExternal
{
    /// <summary>
    /// <para>Interface for accessing BackupExternal</para>
    ///
    /// Provides operations to manage appliances, resource providers, and resource targets
    /// in AWS Backup External.
    /// </summary>
    public partial interface IAmazonBackupExternal : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IBackupExternalPaginatorFactory Paginators { get; }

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
        AssociateDiskResponse AssociateDisk(AssociateDiskRequest request);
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
        Task<AssociateDiskResponse> AssociateDiskAsync(AssociateDiskRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateApplianceResponse CreateAppliance(CreateApplianceRequest request);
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
        Task<CreateApplianceResponse> CreateApplianceAsync(CreateApplianceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateResourceProviderResponse CreateResourceProvider(CreateResourceProviderRequest request);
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
        Task<CreateResourceProviderResponse> CreateResourceProviderAsync(CreateResourceProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteApplianceResponse DeleteAppliance(DeleteApplianceRequest request);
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
        Task<DeleteApplianceResponse> DeleteApplianceAsync(DeleteApplianceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteNodeResponse DeleteNode(DeleteNodeRequest request);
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
        Task<DeleteNodeResponse> DeleteNodeAsync(DeleteNodeRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteResourceProviderResponse DeleteResourceProvider(DeleteResourceProviderRequest request);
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
        Task<DeleteResourceProviderResponse> DeleteResourceProviderAsync(DeleteResourceProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteResourceTargetResponse DeleteResourceTarget(DeleteResourceTargetRequest request);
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
        Task<DeleteResourceTargetResponse> DeleteResourceTargetAsync(DeleteResourceTargetRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetActivationCredentialsResponse GetActivationCredentials(GetActivationCredentialsRequest request);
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
        Task<GetActivationCredentialsResponse> GetActivationCredentialsAsync(GetActivationCredentialsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetAgentDownloadResponse GetAgentDownload(GetAgentDownloadRequest request);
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
        Task<GetAgentDownloadResponse> GetAgentDownloadAsync(GetAgentDownloadRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetAgentUpgradeSettingsResponse GetAgentUpgradeSettings(GetAgentUpgradeSettingsRequest request);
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
        Task<GetAgentUpgradeSettingsResponse> GetAgentUpgradeSettingsAsync(GetAgentUpgradeSettingsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetApplianceResponse GetAppliance(GetApplianceRequest request);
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
        Task<GetApplianceResponse> GetApplianceAsync(GetApplianceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetApplianceSizingRecommendationResponse GetApplianceSizingRecommendation(GetApplianceSizingRecommendationRequest request);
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
        Task<GetApplianceSizingRecommendationResponse> GetApplianceSizingRecommendationAsync(GetApplianceSizingRecommendationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetNodeResponse GetNode(GetNodeRequest request);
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
        Task<GetNodeResponse> GetNodeAsync(GetNodeRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetResourceProviderResponse GetResourceProvider(GetResourceProviderRequest request);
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
        Task<GetResourceProviderResponse> GetResourceProviderAsync(GetResourceProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetResourceTargetResponse GetResourceTarget(GetResourceTargetRequest request);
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
        Task<GetResourceTargetResponse> GetResourceTargetAsync(GetResourceTargetRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListAppliancesResponse ListAppliances(ListAppliancesRequest request);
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
        Task<ListAppliancesResponse> ListAppliancesAsync(ListAppliancesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListDisksResponse ListDisks(ListDisksRequest request);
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
        Task<ListDisksResponse> ListDisksAsync(ListDisksRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListNodesResponse ListNodes(ListNodesRequest request);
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
        Task<ListNodesResponse> ListNodesAsync(ListNodesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListResourceProvidersResponse ListResourceProviders(ListResourceProvidersRequest request);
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
        Task<ListResourceProvidersResponse> ListResourceProvidersAsync(ListResourceProvidersRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListResourceTargetsResponse ListResourceTargets(ListResourceTargetsRequest request);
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
        Task<ListResourceTargetsResponse> ListResourceTargetsAsync(ListResourceTargetsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListTagsResponse ListTags(ListTagsRequest request);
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
        Task<ListTagsResponse> ListTagsAsync(ListTagsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        PutAgentUpgradeSettingsResponse PutAgentUpgradeSettings(PutAgentUpgradeSettingsRequest request);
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
        Task<PutAgentUpgradeSettingsResponse> PutAgentUpgradeSettingsAsync(PutAgentUpgradeSettingsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        StartResourceProviderAgentUpgradeResponse StartResourceProviderAgentUpgrade(StartResourceProviderAgentUpgradeRequest request);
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
        Task<StartResourceProviderAgentUpgradeResponse> StartResourceProviderAgentUpgradeAsync(StartResourceProviderAgentUpgradeRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        StartResourceProviderMigrationResponse StartResourceProviderMigration(StartResourceProviderMigrationRequest request);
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
        Task<StartResourceProviderMigrationResponse> StartResourceProviderMigrationAsync(StartResourceProviderMigrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        StartResourceProviderSyncResponse StartResourceProviderSync(StartResourceProviderSyncRequest request);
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
        Task<StartResourceProviderSyncResponse> StartResourceProviderSyncAsync(StartResourceProviderSyncRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        TagResourceResponse TagResource(TagResourceRequest request);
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
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UntagResourceResponse UntagResource(UntagResourceRequest request);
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
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateApplianceResponse UpdateAppliance(UpdateApplianceRequest request);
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
        Task<UpdateApplianceResponse> UpdateApplianceAsync(UpdateApplianceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateResourceProviderResponse UpdateResourceProvider(UpdateResourceProviderRequest request);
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
        Task<UpdateResourceProviderResponse> UpdateResourceProviderAsync(UpdateResourceProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateResourceTargetResponse UpdateResourceTarget(UpdateResourceTargetRequest request);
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
        Task<UpdateResourceTargetResponse> UpdateResourceTargetAsync(UpdateResourceTargetRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        VerifyNodesResponse VerifyNodes(VerifyNodesRequest request);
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
        Task<VerifyNodesResponse> VerifyNodesAsync(VerifyNodesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonBackupExternalConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonBackupExternalConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonBackupExternalConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonBackupExternalConfig to create AmazonBackupExternalClient");
            }

            return awsCredentials == null ?
                    new AmazonBackupExternalClient(serviceClientConfig) :
                    new AmazonBackupExternalClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
