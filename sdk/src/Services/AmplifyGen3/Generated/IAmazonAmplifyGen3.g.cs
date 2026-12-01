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
using Amazon.AmplifyGen3.Model;

#pragma warning disable CS1570

namespace Amazon.AmplifyGen3
{
    /// <summary>
    /// <para>Interface for accessing AmplifyGen3</para>
    ///
    /// Provides API operations to create and manage Amplify Gen 3 apps, environments, deployments,
    /// custom domains, integrations, and related resources.
    /// </summary>
    public partial interface IAmazonAmplifyGen3 : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IAmplifyGen3PaginatorFactory Paginators { get; }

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
        AcceptForkPullRequestDeploymentResponse AcceptForkPullRequestDeployment(AcceptForkPullRequestDeploymentRequest request);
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
        Task<AcceptForkPullRequestDeploymentResponse> AcceptForkPullRequestDeploymentAsync(AcceptForkPullRequestDeploymentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CancelGradualRolloutResponse CancelGradualRollout(CancelGradualRolloutRequest request);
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
        Task<CancelGradualRolloutResponse> CancelGradualRolloutAsync(CancelGradualRolloutRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateAppResponse CreateApp(CreateAppRequest request);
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
        Task<CreateAppResponse> CreateAppAsync(CreateAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateDeploymentResponse CreateDeployment(CreateDeploymentRequest request);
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
        Task<CreateDeploymentResponse> CreateDeploymentAsync(CreateDeploymentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateDomainAssociationResponse CreateDomainAssociation(CreateDomainAssociationRequest request);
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
        Task<CreateDomainAssociationResponse> CreateDomainAssociationAsync(CreateDomainAssociationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateEnvironmentResponse CreateEnvironment(CreateEnvironmentRequest request);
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
        Task<CreateEnvironmentResponse> CreateEnvironmentAsync(CreateEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateIntegrationConfigurationResponse CreateIntegrationConfiguration(CreateIntegrationConfigurationRequest request);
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
        Task<CreateIntegrationConfigurationResponse> CreateIntegrationConfigurationAsync(CreateIntegrationConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateIntegrationConnectionResponse CreateIntegrationConnection(CreateIntegrationConnectionRequest request);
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
        Task<CreateIntegrationConnectionResponse> CreateIntegrationConnectionAsync(CreateIntegrationConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateNetworkConnectorResponse CreateNetworkConnector(CreateNetworkConnectorRequest request);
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
        Task<CreateNetworkConnectorResponse> CreateNetworkConnectorAsync(CreateNetworkConnectorRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        CreateSourceUploadResponse CreateSourceUpload(CreateSourceUploadRequest request);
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
        Task<CreateSourceUploadResponse> CreateSourceUploadAsync(CreateSourceUploadRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteAliasResponse DeleteAlias(DeleteAliasRequest request);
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
        Task<DeleteAliasResponse> DeleteAliasAsync(DeleteAliasRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteAppResponse DeleteApp(DeleteAppRequest request);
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
        Task<DeleteAppResponse> DeleteAppAsync(DeleteAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteBackendFromAppResponse DeleteBackendFromApp(DeleteBackendFromAppRequest request);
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
        Task<DeleteBackendFromAppResponse> DeleteBackendFromAppAsync(DeleteBackendFromAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteBranchResponse DeleteBranch(DeleteBranchRequest request);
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
        Task<DeleteBranchResponse> DeleteBranchAsync(DeleteBranchRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteDeploymentResponse DeleteDeployment(DeleteDeploymentRequest request);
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
        Task<DeleteDeploymentResponse> DeleteDeploymentAsync(DeleteDeploymentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteDomainAssociationResponse DeleteDomainAssociation(DeleteDomainAssociationRequest request);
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
        Task<DeleteDomainAssociationResponse> DeleteDomainAssociationAsync(DeleteDomainAssociationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteEnvironmentResponse DeleteEnvironment(DeleteEnvironmentRequest request);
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
        Task<DeleteEnvironmentResponse> DeleteEnvironmentAsync(DeleteEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteEnvironmentVariablesResponse DeleteEnvironmentVariables(DeleteEnvironmentVariablesRequest request);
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
        Task<DeleteEnvironmentVariablesResponse> DeleteEnvironmentVariablesAsync(DeleteEnvironmentVariablesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteGitConnectionResponse DeleteGitConnection(DeleteGitConnectionRequest request);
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
        Task<DeleteGitConnectionResponse> DeleteGitConnectionAsync(DeleteGitConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteIdentityProviderConfigResponse DeleteIdentityProviderConfig(DeleteIdentityProviderConfigRequest request);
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
        Task<DeleteIdentityProviderConfigResponse> DeleteIdentityProviderConfigAsync(DeleteIdentityProviderConfigRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteIntegrationConfigurationResponse DeleteIntegrationConfiguration(DeleteIntegrationConfigurationRequest request);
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
        Task<DeleteIntegrationConfigurationResponse> DeleteIntegrationConfigurationAsync(DeleteIntegrationConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteIntegrationConnectionResponse DeleteIntegrationConnection(DeleteIntegrationConnectionRequest request);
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
        Task<DeleteIntegrationConnectionResponse> DeleteIntegrationConnectionAsync(DeleteIntegrationConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteNetworkConnectorResponse DeleteNetworkConnector(DeleteNetworkConnectorRequest request);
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
        Task<DeleteNetworkConnectorResponse> DeleteNetworkConnectorAsync(DeleteNetworkConnectorRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DeleteSourceUploadResponse DeleteSourceUpload(DeleteSourceUploadRequest request);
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
        Task<DeleteSourceUploadResponse> DeleteSourceUploadAsync(DeleteSourceUploadRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        DisableAccessControlResponse DisableAccessControl(DisableAccessControlRequest request);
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
        Task<DisableAccessControlResponse> DisableAccessControlAsync(DisableAccessControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        EnableAccessControlResponse EnableAccessControl(EnableAccessControlRequest request);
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
        Task<EnableAccessControlResponse> EnableAccessControlAsync(EnableAccessControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetAccessControlResponse GetAccessControl(GetAccessControlRequest request);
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
        Task<GetAccessControlResponse> GetAccessControlAsync(GetAccessControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetAliasResponse GetAlias(GetAliasRequest request);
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
        Task<GetAliasResponse> GetAliasAsync(GetAliasRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetApiKeyResponse GetApiKey(GetApiKeyRequest request);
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
        Task<GetApiKeyResponse> GetApiKeyAsync(GetApiKeyRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetAppResponse GetApp(GetAppRequest request);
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
        Task<GetAppResponse> GetAppAsync(GetAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetBranchResponse GetBranch(GetBranchRequest request);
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
        Task<GetBranchResponse> GetBranchAsync(GetBranchRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetDeploymentResponse GetDeployment(GetDeploymentRequest request);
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
        Task<GetDeploymentResponse> GetDeploymentAsync(GetDeploymentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetDomainAssociationResponse GetDomainAssociation(GetDomainAssociationRequest request);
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
        Task<GetDomainAssociationResponse> GetDomainAssociationAsync(GetDomainAssociationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetDomainConnectUrlResponse GetDomainConnectUrl(GetDomainConnectUrlRequest request);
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
        Task<GetDomainConnectUrlResponse> GetDomainConnectUrlAsync(GetDomainConnectUrlRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetEnvironmentResponse GetEnvironment(GetEnvironmentRequest request);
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
        Task<GetEnvironmentResponse> GetEnvironmentAsync(GetEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetEnvironmentsForNetworkConnectorResponse GetEnvironmentsForNetworkConnector(GetEnvironmentsForNetworkConnectorRequest request);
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
        Task<GetEnvironmentsForNetworkConnectorResponse> GetEnvironmentsForNetworkConnectorAsync(GetEnvironmentsForNetworkConnectorRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetFileResponse GetFile(GetFileRequest request);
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
        Task<GetFileResponse> GetFileAsync(GetFileRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetFolderResponse GetFolder(GetFolderRequest request);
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
        Task<GetFolderResponse> GetFolderAsync(GetFolderRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetIdentityProviderConfigResponse GetIdentityProviderConfig(GetIdentityProviderConfigRequest request);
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
        Task<GetIdentityProviderConfigResponse> GetIdentityProviderConfigAsync(GetIdentityProviderConfigRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetIntegrationConfigurationResponse GetIntegrationConfiguration(GetIntegrationConfigurationRequest request);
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
        Task<GetIntegrationConfigurationResponse> GetIntegrationConfigurationAsync(GetIntegrationConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetIntegrationConnectionResponse GetIntegrationConnection(GetIntegrationConnectionRequest request);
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
        Task<GetIntegrationConnectionResponse> GetIntegrationConnectionAsync(GetIntegrationConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetNetworkConnectorResponse GetNetworkConnector(GetNetworkConnectorRequest request);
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
        Task<GetNetworkConnectorResponse> GetNetworkConnectorAsync(GetNetworkConnectorRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetRestoreWindowResponse GetRestoreWindow(GetRestoreWindowRequest request);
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
        Task<GetRestoreWindowResponse> GetRestoreWindowAsync(GetRestoreWindowRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        GetSourceUploadResponse GetSourceUpload(GetSourceUploadRequest request);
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
        Task<GetSourceUploadResponse> GetSourceUploadAsync(GetSourceUploadRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListAccessControlsResponse ListAccessControls(ListAccessControlsRequest request);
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
        Task<ListAccessControlsResponse> ListAccessControlsAsync(ListAccessControlsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListAliasesResponse ListAliases(ListAliasesRequest request);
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
        Task<ListAliasesResponse> ListAliasesAsync(ListAliasesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListApiKeysResponse ListApiKeys(ListApiKeysRequest request);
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
        Task<ListApiKeysResponse> ListApiKeysAsync(ListApiKeysRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListAppsResponse ListApps(ListAppsRequest request);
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
        Task<ListAppsResponse> ListAppsAsync(ListAppsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListBranchesResponse ListBranches(ListBranchesRequest request);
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
        Task<ListBranchesResponse> ListBranchesAsync(ListBranchesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListDeploymentsForAppResponse ListDeploymentsForApp(ListDeploymentsForAppRequest request);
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
        Task<ListDeploymentsForAppResponse> ListDeploymentsForAppAsync(ListDeploymentsForAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListDeploymentsForEnvironmentResponse ListDeploymentsForEnvironment(ListDeploymentsForEnvironmentRequest request);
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
        Task<ListDeploymentsForEnvironmentResponse> ListDeploymentsForEnvironmentAsync(ListDeploymentsForEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListDomainAssociationsForAccountResponse ListDomainAssociationsForAccount(ListDomainAssociationsForAccountRequest request);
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
        Task<ListDomainAssociationsForAccountResponse> ListDomainAssociationsForAccountAsync(ListDomainAssociationsForAccountRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListDomainAssociationsForAppResponse ListDomainAssociationsForApp(ListDomainAssociationsForAppRequest request);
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
        Task<ListDomainAssociationsForAppResponse> ListDomainAssociationsForAppAsync(ListDomainAssociationsForAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListEnvironmentVariablesResponse ListEnvironmentVariables(ListEnvironmentVariablesRequest request);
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
        Task<ListEnvironmentVariablesResponse> ListEnvironmentVariablesAsync(ListEnvironmentVariablesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListEnvironmentsResponse ListEnvironments(ListEnvironmentsRequest request);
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
        Task<ListEnvironmentsResponse> ListEnvironmentsAsync(ListEnvironmentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListGitBranchesResponse ListGitBranches(ListGitBranchesRequest request);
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
        Task<ListGitBranchesResponse> ListGitBranchesAsync(ListGitBranchesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListGitConnectionsResponse ListGitConnections(ListGitConnectionsRequest request);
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
        Task<ListGitConnectionsResponse> ListGitConnectionsAsync(ListGitConnectionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListIntegrationConfigurationsResponse ListIntegrationConfigurations(ListIntegrationConfigurationsRequest request);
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
        Task<ListIntegrationConfigurationsResponse> ListIntegrationConfigurationsAsync(ListIntegrationConfigurationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListIntegrationConnectionsResponse ListIntegrationConnections(ListIntegrationConnectionsRequest request);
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
        Task<ListIntegrationConnectionsResponse> ListIntegrationConnectionsAsync(ListIntegrationConnectionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListIntegrationTypesResponse ListIntegrationTypes(ListIntegrationTypesRequest request);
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
        Task<ListIntegrationTypesResponse> ListIntegrationTypesAsync(ListIntegrationTypesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListNetworkConnectorsResponse ListNetworkConnectors(ListNetworkConnectorsRequest request);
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
        Task<ListNetworkConnectorsResponse> ListNetworkConnectorsAsync(ListNetworkConnectorsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListPlanViolationsResponse ListPlanViolations(ListPlanViolationsRequest request);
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
        Task<ListPlanViolationsResponse> ListPlanViolationsAsync(ListPlanViolationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListRepositoriesResponse ListRepositories(ListRepositoriesRequest request);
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
        Task<ListRepositoriesResponse> ListRepositoriesAsync(ListRepositoriesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListSourceUploadsResponse ListSourceUploads(ListSourceUploadsRequest request);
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
        Task<ListSourceUploadsResponse> ListSourceUploadsAsync(ListSourceUploadsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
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
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        PutEnvironmentVariablesResponse PutEnvironmentVariables(PutEnvironmentVariablesRequest request);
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
        Task<PutEnvironmentVariablesResponse> PutEnvironmentVariablesAsync(PutEnvironmentVariablesRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        PutIdentityProviderConfigResponse PutIdentityProviderConfig(PutIdentityProviderConfigRequest request);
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
        Task<PutIdentityProviderConfigResponse> PutIdentityProviderConfigAsync(PutIdentityProviderConfigRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ResetCacheResponse ResetCache(ResetCacheRequest request);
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
        Task<ResetCacheResponse> ResetCacheAsync(ResetCacheRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        RestoreBranchResponse RestoreBranch(RestoreBranchRequest request);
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
        Task<RestoreBranchResponse> RestoreBranchAsync(RestoreBranchRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        ResumeBackendResponse ResumeBackend(ResumeBackendRequest request);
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
        Task<ResumeBackendResponse> ResumeBackendAsync(ResumeBackendRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        RevokeApiKeyResponse RevokeApiKey(RevokeApiKeyRequest request);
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
        Task<RevokeApiKeyResponse> RevokeApiKeyAsync(RevokeApiKeyRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        RotateIdentityProviderSecretResponse RotateIdentityProviderSecret(RotateIdentityProviderSecretRequest request);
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
        Task<RotateIdentityProviderSecretResponse> RotateIdentityProviderSecretAsync(RotateIdentityProviderSecretRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        StartAuthorizationFlowResponse StartAuthorizationFlow(StartAuthorizationFlowRequest request);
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
        Task<StartAuthorizationFlowResponse> StartAuthorizationFlowAsync(StartAuthorizationFlowRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        StartCacheRevalidationResponse StartCacheRevalidation(StartCacheRevalidationRequest request);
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
        Task<StartCacheRevalidationResponse> StartCacheRevalidationAsync(StartCacheRevalidationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        TagResourceResponse TagResource(TagResourceRequest request);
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
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UntagResourceResponse UntagResource(UntagResourceRequest request);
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
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateAccessControlResponse UpdateAccessControl(UpdateAccessControlRequest request);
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
        Task<UpdateAccessControlResponse> UpdateAccessControlAsync(UpdateAccessControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateAliasRoutingResponse UpdateAliasRouting(UpdateAliasRoutingRequest request);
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
        Task<UpdateAliasRoutingResponse> UpdateAliasRoutingAsync(UpdateAliasRoutingRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateAppResponse UpdateApp(UpdateAppRequest request);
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
        Task<UpdateAppResponse> UpdateAppAsync(UpdateAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateDomainAssociationResponse UpdateDomainAssociation(UpdateDomainAssociationRequest request);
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
        Task<UpdateDomainAssociationResponse> UpdateDomainAssociationAsync(UpdateDomainAssociationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateEnvironmentResponse UpdateEnvironment(UpdateEnvironmentRequest request);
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
        Task<UpdateEnvironmentResponse> UpdateEnvironmentAsync(UpdateEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateIntegrationConfigurationResponse UpdateIntegrationConfiguration(UpdateIntegrationConfigurationRequest request);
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
        Task<UpdateIntegrationConfigurationResponse> UpdateIntegrationConfigurationAsync(UpdateIntegrationConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        UpdateNetworkConnectorResponse UpdateNetworkConnector(UpdateNetworkConnectorRequest request);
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
        Task<UpdateNetworkConnectorResponse> UpdateNetworkConnectorAsync(UpdateNetworkConnectorRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonAmplifyGen3Config))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonAmplifyGen3Config();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonAmplifyGen3Config;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonAmplifyGen3Config to create AmazonAmplifyGen3Client");
            }

            return awsCredentials == null ?
                    new AmazonAmplifyGen3Client(serviceClientConfig) :
                    new AmazonAmplifyGen3Client(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
