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
using Amazon.Resiliencehubv2.Model;

#pragma warning disable CS1570

namespace Amazon.Resiliencehubv2
{
    /// <summary>
    /// <para>Interface for accessing Resiliencehubv2</para>
    ///
    /// The next generation of AWS Resilience Hub is the single location in AWS where you
    /// assess and improve the resilience of your critical applications. It helps Site Reliability
    /// Engineers (SREs) and development teams proactively reason about resilience at scale
    /// — identifying failure modes, discovering hidden dependencies, and report on progress
    /// across the enterprise.
    /// </summary>
    public partial interface IAmazonResiliencehubv2 : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IResiliencehubv2PaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a resilience assertion for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssertion service method.</param>
        /// <returns>The response from the CreateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateAssertion">REST API Reference for CreateAssertion Operation</seealso>
        CreateAssertionResponse CreateAssertion(CreateAssertionRequest request);
#endif

        /// <summary>
        /// Creates a resilience assertion for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssertion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateAssertion">REST API Reference for CreateAssertion Operation</seealso>
        Task<CreateAssertionResponse> CreateAssertionAsync(CreateAssertionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an input source for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInputSource service method.</param>
        /// <returns>The response from the CreateInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateInputSource">REST API Reference for CreateInputSource Operation</seealso>
        CreateInputSourceResponse CreateInputSource(CreateInputSourceRequest request);
#endif

        /// <summary>
        /// Creates an input source for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInputSource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateInputSource">REST API Reference for CreateInputSource Operation</seealso>
        Task<CreateInputSourceResponse> CreateInputSourceAsync(CreateInputSourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a resilience policy that defines availability and disaster recovery requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePolicy service method.</param>
        /// <returns>The response from the CreatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreatePolicy">REST API Reference for CreatePolicy Operation</seealso>
        CreatePolicyResponse CreatePolicy(CreatePolicyRequest request);
#endif

        /// <summary>
        /// Creates a resilience policy that defines availability and disaster recovery requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreatePolicy">REST API Reference for CreatePolicy Operation</seealso>
        Task<CreatePolicyResponse> CreatePolicyAsync(CreatePolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// On-demand report creation. Idempotent — duplicate requests with same clientToken return
        /// existing result.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateReport service method.</param>
        /// <returns>The response from the CreateReport service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateReport">REST API Reference for CreateReport Operation</seealso>
        CreateReportResponse CreateReport(CreateReportRequest request);
#endif

        /// <summary>
        /// On-demand report creation. Idempotent — duplicate requests with same clientToken return
        /// existing result.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateReport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateReport service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateReport">REST API Reference for CreateReport Operation</seealso>
        Task<CreateReportResponse> CreateReportAsync(CreateReportRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateService service method.</param>
        /// <returns>The response from the CreateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateService">REST API Reference for CreateService Operation</seealso>
        CreateServiceResponse CreateService(CreateServiceRequest request);
#endif

        /// <summary>
        /// Creates a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateService">REST API Reference for CreateService Operation</seealso>
        Task<CreateServiceResponse> CreateServiceAsync(CreateServiceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a service function within a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunction service method.</param>
        /// <returns>The response from the CreateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunction">REST API Reference for CreateServiceFunction Operation</seealso>
        CreateServiceFunctionResponse CreateServiceFunction(CreateServiceFunctionRequest request);
#endif

        /// <summary>
        /// Creates a service function within a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunction">REST API Reference for CreateServiceFunction Operation</seealso>
        Task<CreateServiceFunctionResponse> CreateServiceFunctionAsync(CreateServiceFunctionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Associates resources with a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunctionResources service method.</param>
        /// <returns>The response from the CreateServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunctionResources">REST API Reference for CreateServiceFunctionResources Operation</seealso>
        CreateServiceFunctionResourcesResponse CreateServiceFunctionResources(CreateServiceFunctionResourcesRequest request);
#endif

        /// <summary>
        /// Associates resources with a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunctionResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunctionResources">REST API Reference for CreateServiceFunctionResources Operation</seealso>
        Task<CreateServiceFunctionResourcesResponse> CreateServiceFunctionResourcesAsync(CreateServiceFunctionResourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a system that represents a logical grouping of services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSystem service method.</param>
        /// <returns>The response from the CreateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateSystem">REST API Reference for CreateSystem Operation</seealso>
        CreateSystemResponse CreateSystem(CreateSystemRequest request);
#endif

        /// <summary>
        /// Creates a system that represents a logical grouping of services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateSystem">REST API Reference for CreateSystem Operation</seealso>
        Task<CreateSystemResponse> CreateSystemAsync(CreateSystemRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a test for a service by configuring a test template. Each service has one
        /// test per template.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTest service method.</param>
        /// <returns>The response from the CreateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTest">REST API Reference for CreateTest Operation</seealso>
        CreateTestResponse CreateTest(CreateTestRequest request);
#endif

        /// <summary>
        /// Creates a test for a service by configuring a test template. Each service has one
        /// test per template.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTest">REST API Reference for CreateTest Operation</seealso>
        Task<CreateTestResponse> CreateTestAsync(CreateTestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// The <c>CreateTestTemplate</c> operation creates a custom test template in AWS Resilience
        /// Hub. A custom test template defines the fault actions to run, the order to run them
        /// in, the test boundary, and the evaluation criteria. You can then create tests for
        /// your services from the template. The new template starts at version 1.
        /// 
        ///  
        /// <para>
        /// You don't specify a test duration. The maximum duration of a test run is the duration
        /// of the longest chain of actions in the template, up to 720 minutes. Each account has
        /// a quota of 100 test templates. If you exceed this quota, the operation fails with
        /// a <c>ServiceQuotaExceededException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplate service method.</param>
        /// <returns>The response from the CreateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplate">REST API Reference for CreateTestTemplate Operation</seealso>
        CreateTestTemplateResponse CreateTestTemplate(CreateTestTemplateRequest request);
#endif

        /// <summary>
        /// The <c>CreateTestTemplate</c> operation creates a custom test template in AWS Resilience
        /// Hub. A custom test template defines the fault actions to run, the order to run them
        /// in, the test boundary, and the evaluation criteria. You can then create tests for
        /// your services from the template. The new template starts at version 1.
        /// 
        ///  
        /// <para>
        /// You don't specify a test duration. The maximum duration of a test run is the duration
        /// of the longest chain of actions in the template, up to 720 minutes. Each account has
        /// a quota of 100 test templates. If you exceed this quota, the operation fails with
        /// a <c>ServiceQuotaExceededException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplate">REST API Reference for CreateTestTemplate Operation</seealso>
        Task<CreateTestTemplateResponse> CreateTestTemplateAsync(CreateTestTemplateRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new version of a custom test template. You must specify at least one of
        /// <c>evaluationCriteria</c>, <c>actions</c>, or <c>versionDescription</c>. Every request
        /// creates a new version, even if it matches the previous version. The new version becomes
        /// the latest version of the template, and fields that you don't specify keep their values
        /// from the previous latest version.
        /// 
        ///  
        /// <para>
        /// Tests that you pinned to an earlier version keep using that version until you update
        /// them. You can't create versions of recommended test templates.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplateVersion service method.</param>
        /// <returns>The response from the CreateTestTemplateVersion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplateVersion">REST API Reference for CreateTestTemplateVersion Operation</seealso>
        CreateTestTemplateVersionResponse CreateTestTemplateVersion(CreateTestTemplateVersionRequest request);
#endif

        /// <summary>
        /// Creates a new version of a custom test template. You must specify at least one of
        /// <c>evaluationCriteria</c>, <c>actions</c>, or <c>versionDescription</c>. Every request
        /// creates a new version, even if it matches the previous version. The new version becomes
        /// the latest version of the template, and fields that you don't specify keep their values
        /// from the previous latest version.
        /// 
        ///  
        /// <para>
        /// Tests that you pinned to an earlier version keep using that version until you update
        /// them. You can't create versions of recommended test templates.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplateVersion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTestTemplateVersion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplateVersion">REST API Reference for CreateTestTemplateVersion Operation</seealso>
        Task<CreateTestTemplateVersionResponse> CreateTestTemplateVersionAsync(CreateTestTemplateVersionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a user journey within a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateUserJourney service method.</param>
        /// <returns>The response from the CreateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateUserJourney">REST API Reference for CreateUserJourney Operation</seealso>
        CreateUserJourneyResponse CreateUserJourney(CreateUserJourneyRequest request);
#endif

        /// <summary>
        /// Creates a user journey within a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateUserJourney">REST API Reference for CreateUserJourney Operation</seealso>
        Task<CreateUserJourneyResponse> CreateUserJourneyAsync(CreateUserJourneyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a resilience assertion from a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssertion service method.</param>
        /// <returns>The response from the DeleteAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteAssertion">REST API Reference for DeleteAssertion Operation</seealso>
        DeleteAssertionResponse DeleteAssertion(DeleteAssertionRequest request);
#endif

        /// <summary>
        /// Deletes a resilience assertion from a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssertion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteAssertion">REST API Reference for DeleteAssertion Operation</seealso>
        Task<DeleteAssertionResponse> DeleteAssertionAsync(DeleteAssertionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an input source.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInputSource service method.</param>
        /// <returns>The response from the DeleteInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteInputSource">REST API Reference for DeleteInputSource Operation</seealso>
        DeleteInputSourceResponse DeleteInputSource(DeleteInputSourceRequest request);
#endif

        /// <summary>
        /// Deletes an input source.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInputSource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteInputSource">REST API Reference for DeleteInputSource Operation</seealso>
        Task<DeleteInputSourceResponse> DeleteInputSourceAsync(DeleteInputSourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePolicy service method.</param>
        /// <returns>The response from the DeletePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeletePolicy">REST API Reference for DeletePolicy Operation</seealso>
        DeletePolicyResponse DeletePolicy(DeletePolicyRequest request);
#endif

        /// <summary>
        /// Deletes a resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeletePolicy">REST API Reference for DeletePolicy Operation</seealso>
        Task<DeletePolicyResponse> DeletePolicyAsync(DeletePolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteService service method.</param>
        /// <returns>The response from the DeleteService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteService">REST API Reference for DeleteService Operation</seealso>
        DeleteServiceResponse DeleteService(DeleteServiceRequest request);
#endif

        /// <summary>
        /// Deletes a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteService">REST API Reference for DeleteService Operation</seealso>
        Task<DeleteServiceResponse> DeleteServiceAsync(DeleteServiceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunction service method.</param>
        /// <returns>The response from the DeleteServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunction">REST API Reference for DeleteServiceFunction Operation</seealso>
        DeleteServiceFunctionResponse DeleteServiceFunction(DeleteServiceFunctionRequest request);
#endif

        /// <summary>
        /// Deletes a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunction">REST API Reference for DeleteServiceFunction Operation</seealso>
        Task<DeleteServiceFunctionResponse> DeleteServiceFunctionAsync(DeleteServiceFunctionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes resources from a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunctionResources service method.</param>
        /// <returns>The response from the DeleteServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunctionResources">REST API Reference for DeleteServiceFunctionResources Operation</seealso>
        DeleteServiceFunctionResourcesResponse DeleteServiceFunctionResources(DeleteServiceFunctionResourcesRequest request);
#endif

        /// <summary>
        /// Removes resources from a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunctionResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunctionResources">REST API Reference for DeleteServiceFunctionResources Operation</seealso>
        Task<DeleteServiceFunctionResourcesResponse> DeleteServiceFunctionResourcesAsync(DeleteServiceFunctionResourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSystem service method.</param>
        /// <returns>The response from the DeleteSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteSystem">REST API Reference for DeleteSystem Operation</seealso>
        DeleteSystemResponse DeleteSystem(DeleteSystemRequest request);
#endif

        /// <summary>
        /// Deletes a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteSystem">REST API Reference for DeleteSystem Operation</seealso>
        Task<DeleteSystemResponse> DeleteSystemAsync(DeleteSystemRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTest service method.</param>
        /// <returns>The response from the DeleteTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTest">REST API Reference for DeleteTest Operation</seealso>
        DeleteTestResponse DeleteTest(DeleteTestRequest request);
#endif

        /// <summary>
        /// Deletes a test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTest">REST API Reference for DeleteTest Operation</seealso>
        Task<DeleteTestResponse> DeleteTestAsync(DeleteTestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes monitoring sources from a test. The operation is transactional and idempotent
        /// — removing a source that is not attached is a no-op.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestSources service method.</param>
        /// <returns>The response from the DeleteTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestSources">REST API Reference for DeleteTestSources Operation</seealso>
        DeleteTestSourcesResponse DeleteTestSources(DeleteTestSourcesRequest request);
#endif

        /// <summary>
        /// Removes monitoring sources from a test. The operation is transactional and idempotent
        /// — removing a source that is not attached is a no-op.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestSources">REST API Reference for DeleteTestSources Operation</seealso>
        Task<DeleteTestSourcesResponse> DeleteTestSourcesAsync(DeleteTestSourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom test template and all of its versions. You can't delete recommended
        /// test templates.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestTemplate service method.</param>
        /// <returns>The response from the DeleteTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestTemplate">REST API Reference for DeleteTestTemplate Operation</seealso>
        DeleteTestTemplateResponse DeleteTestTemplate(DeleteTestTemplateRequest request);
#endif

        /// <summary>
        /// Deletes a custom test template and all of its versions. You can't delete recommended
        /// test templates.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestTemplate">REST API Reference for DeleteTestTemplate Operation</seealso>
        Task<DeleteTestTemplateResponse> DeleteTestTemplateAsync(DeleteTestTemplateRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteUserJourney service method.</param>
        /// <returns>The response from the DeleteUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteUserJourney">REST API Reference for DeleteUserJourney Operation</seealso>
        DeleteUserJourneyResponse DeleteUserJourney(DeleteUserJourneyRequest request);
#endif

        /// <summary>
        /// Deletes a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteUserJourney">REST API Reference for DeleteUserJourney Operation</seealso>
        Task<DeleteUserJourneyResponse> DeleteUserJourneyAsync(DeleteUserJourneyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the dependency insights generated for a service. The response reports the
        /// current generation status; insights are populated once generation has completed. If
        /// generation failed, the response includes an error code, whose possible values are
        /// listed under the response's errorCode field, and a message describing the cause. To
        /// use this operation, you must have the <c>resiliencehub:GetDependencyInsights</c> permission
        /// on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDependencyInsights service method.</param>
        /// <returns>The response from the GetDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetDependencyInsights">REST API Reference for GetDependencyInsights Operation</seealso>
        GetDependencyInsightsResponse GetDependencyInsights(GetDependencyInsightsRequest request);
#endif

        /// <summary>
        /// Retrieves the dependency insights generated for a service. The response reports the
        /// current generation status; insights are populated once generation has completed. If
        /// generation failed, the response includes an error code, whose possible values are
        /// listed under the response's errorCode field, and a message describing the cause. To
        /// use this operation, you must have the <c>resiliencehub:GetDependencyInsights</c> permission
        /// on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDependencyInsights service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetDependencyInsights">REST API Reference for GetDependencyInsights Operation</seealso>
        Task<GetDependencyInsightsResponse> GetDependencyInsightsAsync(GetDependencyInsightsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a finding by findingId.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFailureModeFinding service method.</param>
        /// <returns>The response from the GetFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetFailureModeFinding">REST API Reference for GetFailureModeFinding Operation</seealso>
        GetFailureModeFindingResponse GetFailureModeFinding(GetFailureModeFindingRequest request);
#endif

        /// <summary>
        /// Retrieves a finding by findingId.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFailureModeFinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetFailureModeFinding">REST API Reference for GetFailureModeFinding Operation</seealso>
        Task<GetFailureModeFindingResponse> GetFailureModeFindingAsync(GetFailureModeFindingRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a resilience policy by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPolicy service method.</param>
        /// <returns>The response from the GetPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetPolicy">REST API Reference for GetPolicy Operation</seealso>
        GetPolicyResponse GetPolicy(GetPolicyRequest request);
#endif

        /// <summary>
        /// Retrieves a resilience policy by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetPolicy">REST API Reference for GetPolicy Operation</seealso>
        Task<GetPolicyResponse> GetPolicyAsync(GetPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the resilience score of a service, or previews it under a proposed scoring
        /// configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResilienceScore service method.</param>
        /// <returns>The response from the GetResilienceScore service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetResilienceScore">REST API Reference for GetResilienceScore Operation</seealso>
        GetResilienceScoreResponse GetResilienceScore(GetResilienceScoreRequest request);
#endif

        /// <summary>
        /// Retrieves the resilience score of a service, or previews it under a proposed scoring
        /// configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResilienceScore service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResilienceScore service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetResilienceScore">REST API Reference for GetResilienceScore Operation</seealso>
        Task<GetResilienceScoreResponse> GetResilienceScoreAsync(GetResilienceScoreRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the active resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetScoringConfiguration service method.</param>
        /// <returns>The response from the GetScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetScoringConfiguration">REST API Reference for GetScoringConfiguration Operation</seealso>
        GetScoringConfigurationResponse GetScoringConfiguration(GetScoringConfigurationRequest request);
#endif

        /// <summary>
        /// Retrieves the active resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetScoringConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetScoringConfiguration">REST API Reference for GetScoringConfiguration Operation</seealso>
        Task<GetScoringConfigurationResponse> GetScoringConfigurationAsync(GetScoringConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a service by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetService service method.</param>
        /// <returns>The response from the GetService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetService">REST API Reference for GetService Operation</seealso>
        GetServiceResponse GetService(GetServiceRequest request);
#endif

        /// <summary>
        /// Retrieves a service by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetService">REST API Reference for GetService Operation</seealso>
        Task<GetServiceResponse> GetServiceAsync(GetServiceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a system by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSystem service method.</param>
        /// <returns>The response from the GetSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetSystem">REST API Reference for GetSystem Operation</seealso>
        GetSystemResponse GetSystem(GetSystemRequest request);
#endif

        /// <summary>
        /// Retrieves a system by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetSystem">REST API Reference for GetSystem Operation</seealso>
        Task<GetSystemResponse> GetSystemAsync(GetSystemRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a test by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTest service method.</param>
        /// <returns>The response from the GetTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTest">REST API Reference for GetTest Operation</seealso>
        GetTestResponse GetTest(GetTestRequest request);
#endif

        /// <summary>
        /// Retrieves a test by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTest">REST API Reference for GetTest Operation</seealso>
        Task<GetTestResponse> GetTestAsync(GetTestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a test run by ID, including its status, results, and the configuration snapshotted
        /// when the run started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestRun service method.</param>
        /// <returns>The response from the GetTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestRun">REST API Reference for GetTestRun Operation</seealso>
        GetTestRunResponse GetTestRun(GetTestRunRequest request);
#endif

        /// <summary>
        /// Retrieves a test run by ID, including its status, results, and the configuration snapshotted
        /// when the run started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestRun">REST API Reference for GetTestRun Operation</seealso>
        Task<GetTestRunResponse> GetTestRunAsync(GetTestRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a resilience test template by ARN, including the parameters it accepts and
        /// the fault actions it runs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestTemplate service method.</param>
        /// <returns>The response from the GetTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestTemplate">REST API Reference for GetTestTemplate Operation</seealso>
        GetTestTemplateResponse GetTestTemplate(GetTestTemplateRequest request);
#endif

        /// <summary>
        /// Retrieves a resilience test template by ARN, including the parameters it accepts and
        /// the fault actions it runs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestTemplate">REST API Reference for GetTestTemplate Operation</seealso>
        Task<GetTestTemplateResponse> GetTestTemplateAsync(GetTestTemplateRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetUserJourney service method.</param>
        /// <returns>The response from the GetUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetUserJourney">REST API Reference for GetUserJourney Operation</seealso>
        GetUserJourneyResponse GetUserJourney(GetUserJourneyRequest request);
#endif

        /// <summary>
        /// Retrieves a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetUserJourney">REST API Reference for GetUserJourney Operation</seealso>
        Task<GetUserJourneyResponse> GetUserJourneyAsync(GetUserJourneyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Imports a V1 app into the V2 resource model, creating a service with the same name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportApp service method.</param>
        /// <returns>The response from the ImportApp service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportApp">REST API Reference for ImportApp Operation</seealso>
        ImportAppResponse ImportApp(ImportAppRequest request);
#endif

        /// <summary>
        /// Imports a V1 app into the V2 resource model, creating a service with the same name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ImportApp service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportApp">REST API Reference for ImportApp Operation</seealso>
        Task<ImportAppResponse> ImportAppAsync(ImportAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Imports a V1 policy into V2, mapping RTO/RPO values from V1 scenarios.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportPolicy service method.</param>
        /// <returns>The response from the ImportPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportPolicy">REST API Reference for ImportPolicy Operation</seealso>
        ImportPolicyResponse ImportPolicy(ImportPolicyRequest request);
#endif

        /// <summary>
        /// Imports a V1 policy into V2, mapping RTO/RPO values from V1 scenarios.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ImportPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportPolicy">REST API Reference for ImportPolicy Operation</seealso>
        Task<ImportPolicyResponse> ImportPolicyAsync(ImportPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists resilience assertions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssertions service method.</param>
        /// <returns>The response from the ListAssertions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListAssertions">REST API Reference for ListAssertions Operation</seealso>
        ListAssertionsResponse ListAssertions(ListAssertionsRequest request);
#endif

        /// <summary>
        /// Lists resilience assertions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssertions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssertions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListAssertions">REST API Reference for ListAssertions Operation</seealso>
        Task<ListAssertionsResponse> ListAssertionsAsync(ListAssertionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists dependencies discovered for services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDependencies service method.</param>
        /// <returns>The response from the ListDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListDependencies">REST API Reference for ListDependencies Operation</seealso>
        ListDependenciesResponse ListDependencies(ListDependenciesRequest request);
#endif

        /// <summary>
        /// Lists dependencies discovered for services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDependencies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListDependencies">REST API Reference for ListDependencies Operation</seealso>
        Task<ListDependenciesResponse> ListDependenciesAsync(ListDependenciesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists failure mode assessments.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeAssessments service method.</param>
        /// <returns>The response from the ListFailureModeAssessments service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeAssessments">REST API Reference for ListFailureModeAssessments Operation</seealso>
        ListFailureModeAssessmentsResponse ListFailureModeAssessments(ListFailureModeAssessmentsRequest request);
#endif

        /// <summary>
        /// Lists failure mode assessments.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeAssessments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFailureModeAssessments service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeAssessments">REST API Reference for ListFailureModeAssessments Operation</seealso>
        Task<ListFailureModeAssessmentsResponse> ListFailureModeAssessmentsAsync(ListFailureModeAssessmentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// List findings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeFindings service method.</param>
        /// <returns>The response from the ListFailureModeFindings service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeFindings">REST API Reference for ListFailureModeFindings Operation</seealso>
        ListFailureModeFindingsResponse ListFailureModeFindings(ListFailureModeFindingsRequest request);
#endif

        /// <summary>
        /// List findings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFailureModeFindings service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeFindings">REST API Reference for ListFailureModeFindings Operation</seealso>
        Task<ListFailureModeFindingsResponse> ListFailureModeFindingsAsync(ListFailureModeFindingsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists input sources for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInputSources service method.</param>
        /// <returns>The response from the ListInputSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListInputSources">REST API Reference for ListInputSources Operation</seealso>
        ListInputSourcesResponse ListInputSources(ListInputSourcesRequest request);
#endif

        /// <summary>
        /// Lists input sources for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInputSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInputSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListInputSources">REST API Reference for ListInputSources Operation</seealso>
        Task<ListInputSourcesResponse> ListInputSourcesAsync(ListInputSourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists resilience policies.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicies service method.</param>
        /// <returns>The response from the ListPolicies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicies">REST API Reference for ListPolicies Operation</seealso>
        ListPoliciesResponse ListPolicies(ListPoliciesRequest request);
#endif

        /// <summary>
        /// Lists resilience policies.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPolicies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicies">REST API Reference for ListPolicies Operation</seealso>
        Task<ListPoliciesResponse> ListPoliciesAsync(ListPoliciesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists events for a resilience policy, including services that started or stopped using
        /// it, changes to cross-account sharing, and deletion of the policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicyEvents service method.</param>
        /// <returns>The response from the ListPolicyEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicyEvents">REST API Reference for ListPolicyEvents Operation</seealso>
        ListPolicyEventsResponse ListPolicyEvents(ListPolicyEventsRequest request);
#endif

        /// <summary>
        /// Lists events for a resilience policy, including services that started or stopped using
        /// it, changes to cross-account sharing, and deletion of the policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicyEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPolicyEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicyEvents">REST API Reference for ListPolicyEvents Operation</seealso>
        Task<ListPolicyEventsResponse> ListPolicyEventsAsync(ListPolicyEventsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// List reports for a service, or all reports owned by the account if serviceArn is not
        /// provided.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListReports service method.</param>
        /// <returns>The response from the ListReports service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListReports">REST API Reference for ListReports Operation</seealso>
        ListReportsResponse ListReports(ListReportsRequest request);
#endif

        /// <summary>
        /// List reports for a service, or all reports owned by the account if serviceArn is not
        /// provided.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListReports service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListReports service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListReports">REST API Reference for ListReports Operation</seealso>
        Task<ListReportsResponse> ListReportsAsync(ListReportsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the AWS resources that AWS Fault Injection Service (AWS FIS) resolved as targets
        /// for a test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResolvedTestRunTargetResources service method.</param>
        /// <returns>The response from the ListResolvedTestRunTargetResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResolvedTestRunTargetResources">REST API Reference for ListResolvedTestRunTargetResources Operation</seealso>
        ListResolvedTestRunTargetResourcesResponse ListResolvedTestRunTargetResources(ListResolvedTestRunTargetResourcesRequest request);
#endif

        /// <summary>
        /// Lists the AWS resources that AWS Fault Injection Service (AWS FIS) resolved as targets
        /// for a test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResolvedTestRunTargetResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListResolvedTestRunTargetResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResolvedTestRunTargetResources">REST API Reference for ListResolvedTestRunTargetResources Operation</seealso>
        Task<ListResolvedTestRunTargetResourcesResponse> ListResolvedTestRunTargetResourcesAsync(ListResolvedTestRunTargetResourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// List resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResources service method.</param>
        /// <returns>The response from the ListResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResources">REST API Reference for ListResources Operation</seealso>
        ListResourcesResponse ListResources(ListResourcesRequest request);
#endif

        /// <summary>
        /// List resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResources">REST API Reference for ListResources Operation</seealso>
        Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceEvents service method.</param>
        /// <returns>The response from the ListServiceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceEvents">REST API Reference for ListServiceEvents Operation</seealso>
        ListServiceEventsResponse ListServiceEvents(ListServiceEventsRequest request);
#endif

        /// <summary>
        /// Lists events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceEvents">REST API Reference for ListServiceEvents Operation</seealso>
        Task<ListServiceEventsResponse> ListServiceEventsAsync(ListServiceEventsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists service functions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceFunctions service method.</param>
        /// <returns>The response from the ListServiceFunctions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceFunctions">REST API Reference for ListServiceFunctions Operation</seealso>
        ListServiceFunctionsResponse ListServiceFunctions(ListServiceFunctionsRequest request);
#endif

        /// <summary>
        /// Lists service functions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceFunctions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceFunctions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceFunctions">REST API Reference for ListServiceFunctions Operation</seealso>
        Task<ListServiceFunctionsResponse> ListServiceFunctionsAsync(ListServiceFunctionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists score events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceScoreEvents service method.</param>
        /// <returns>The response from the ListServiceScoreEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceScoreEvents">REST API Reference for ListServiceScoreEvents Operation</seealso>
        ListServiceScoreEventsResponse ListServiceScoreEvents(ListServiceScoreEventsRequest request);
#endif

        /// <summary>
        /// Lists score events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceScoreEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceScoreEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceScoreEvents">REST API Reference for ListServiceScoreEvents Operation</seealso>
        Task<ListServiceScoreEventsResponse> ListServiceScoreEventsAsync(ListServiceScoreEventsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists topology edges for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceTopologyEdges service method.</param>
        /// <returns>The response from the ListServiceTopologyEdges service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceTopologyEdges">REST API Reference for ListServiceTopologyEdges Operation</seealso>
        ListServiceTopologyEdgesResponse ListServiceTopologyEdges(ListServiceTopologyEdgesRequest request);
#endif

        /// <summary>
        /// Lists topology edges for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceTopologyEdges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceTopologyEdges service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceTopologyEdges">REST API Reference for ListServiceTopologyEdges Operation</seealso>
        Task<ListServiceTopologyEdgesResponse> ListServiceTopologyEdgesAsync(ListServiceTopologyEdgesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServices service method.</param>
        /// <returns>The response from the ListServices service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServices">REST API Reference for ListServices Operation</seealso>
        ListServicesResponse ListServices(ListServicesRequest request);
#endif

        /// <summary>
        /// Lists services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServices service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServices service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServices">REST API Reference for ListServices Operation</seealso>
        Task<ListServicesResponse> ListServicesAsync(ListServicesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists events for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystemEvents service method.</param>
        /// <returns>The response from the ListSystemEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystemEvents">REST API Reference for ListSystemEvents Operation</seealso>
        ListSystemEventsResponse ListSystemEvents(ListSystemEventsRequest request);
#endif

        /// <summary>
        /// Lists events for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystemEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSystemEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystemEvents">REST API Reference for ListSystemEvents Operation</seealso>
        Task<ListSystemEventsResponse> ListSystemEventsAsync(ListSystemEventsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists systems.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystems service method.</param>
        /// <returns>The response from the ListSystems service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystems">REST API Reference for ListSystems Operation</seealso>
        ListSystemsResponse ListSystems(ListSystemsRequest request);
#endif

        /// <summary>
        /// Lists systems.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystems service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSystems service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystems">REST API Reference for ListSystems Operation</seealso>
        Task<ListSystemsResponse> ListSystemsAsync(ListSystemsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the dependencies that a test run blocked. Each dependency reflects the discovered
        /// classification captured when the run started, so results do not change if a dependency
        /// is reclassified after the run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunDependencies service method.</param>
        /// <returns>The response from the ListTestRunDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunDependencies">REST API Reference for ListTestRunDependencies Operation</seealso>
        ListTestRunDependenciesResponse ListTestRunDependencies(ListTestRunDependenciesRequest request);
#endif

        /// <summary>
        /// Lists the dependencies that a test run blocked. Each dependency reflects the discovered
        /// classification captured when the run started, so results do not change if a dependency
        /// is reclassified after the run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunDependencies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunDependencies">REST API Reference for ListTestRunDependencies Operation</seealso>
        Task<ListTestRunDependenciesResponse> ListTestRunDependenciesAsync(ListTestRunDependenciesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the events in a test run's timeline.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunEvents service method.</param>
        /// <returns>The response from the ListTestRunEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunEvents">REST API Reference for ListTestRunEvents Operation</seealso>
        ListTestRunEventsResponse ListTestRunEvents(ListTestRunEventsRequest request);
#endif

        /// <summary>
        /// Lists the events in a test run's timeline.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunEvents">REST API Reference for ListTestRunEvents Operation</seealso>
        Task<ListTestRunEventsResponse> ListTestRunEventsAsync(ListTestRunEventsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the state-change events observed for a test run monitoring source. Events are
        /// returned for one source per call, in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSourceEvents service method.</param>
        /// <returns>The response from the ListTestRunSourceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSourceEvents">REST API Reference for ListTestRunSourceEvents Operation</seealso>
        ListTestRunSourceEventsResponse ListTestRunSourceEvents(ListTestRunSourceEventsRequest request);
#endif

        /// <summary>
        /// Lists the state-change events observed for a test run monitoring source. Events are
        /// returned for one source per call, in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSourceEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunSourceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSourceEvents">REST API Reference for ListTestRunSourceEvents Operation</seealso>
        Task<ListTestRunSourceEventsResponse> ListTestRunSourceEventsAsync(ListTestRunSourceEventsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the monitoring source snapshots captured for a test run, optionally filtered
        /// by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSources service method.</param>
        /// <returns>The response from the ListTestRunSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSources">REST API Reference for ListTestRunSources Operation</seealso>
        ListTestRunSourcesResponse ListTestRunSources(ListTestRunSourcesRequest request);
#endif

        /// <summary>
        /// Lists the monitoring source snapshots captured for a test run, optionally filtered
        /// by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSources">REST API Reference for ListTestRunSources Operation</seealso>
        Task<ListTestRunSourcesResponse> ListTestRunSourcesAsync(ListTestRunSourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the runs of a test, or all test runs for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRuns service method.</param>
        /// <returns>The response from the ListTestRuns service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRuns">REST API Reference for ListTestRuns Operation</seealso>
        ListTestRunsResponse ListTestRuns(ListTestRunsRequest request);
#endif

        /// <summary>
        /// Lists the runs of a test, or all test runs for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRuns service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRuns service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRuns">REST API Reference for ListTestRuns Operation</seealso>
        Task<ListTestRunsResponse> ListTestRunsAsync(ListTestRunsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the monitoring sources attached to a test, optionally filtered by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestSources service method.</param>
        /// <returns>The response from the ListTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestSources">REST API Reference for ListTestSources Operation</seealso>
        ListTestSourcesResponse ListTestSources(ListTestSourcesRequest request);
#endif

        /// <summary>
        /// Lists the monitoring sources attached to a test, optionally filtered by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestSources">REST API Reference for ListTestSources Operation</seealso>
        Task<ListTestSourcesResponse> ListTestSourcesAsync(ListTestSourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the versions of a test template. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplateVersions service method.</param>
        /// <returns>The response from the ListTestTemplateVersions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplateVersions">REST API Reference for ListTestTemplateVersions Operation</seealso>
        ListTestTemplateVersionsResponse ListTestTemplateVersions(ListTestTemplateVersionsRequest request);
#endif

        /// <summary>
        /// Lists the versions of a test template. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplateVersions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestTemplateVersions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplateVersions">REST API Reference for ListTestTemplateVersions Operation</seealso>
        Task<ListTestTemplateVersionsResponse> ListTestTemplateVersionsAsync(ListTestTemplateVersionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the available resilience test templates. A test template is a pre-configured,
        /// AWS recommended test that defines which resilience capability to validate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplates service method.</param>
        /// <returns>The response from the ListTestTemplates service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplates">REST API Reference for ListTestTemplates Operation</seealso>
        ListTestTemplatesResponse ListTestTemplates(ListTestTemplatesRequest request);
#endif

        /// <summary>
        /// Lists the available resilience test templates. A test template is a pre-configured,
        /// AWS recommended test that defines which resilience capability to validate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplates service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestTemplates service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplates">REST API Reference for ListTestTemplates Operation</seealso>
        Task<ListTestTemplatesResponse> ListTestTemplatesAsync(ListTestTemplatesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tests configured for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTests service method.</param>
        /// <returns>The response from the ListTests service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTests">REST API Reference for ListTests Operation</seealso>
        ListTestsResponse ListTests(ListTestsRequest request);
#endif

        /// <summary>
        /// Lists the tests configured for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTests service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTests">REST API Reference for ListTests Operation</seealso>
        Task<ListTestsResponse> ListTestsAsync(ListTestsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists user journeys for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUserJourneys service method.</param>
        /// <returns>The response from the ListUserJourneys service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListUserJourneys">REST API Reference for ListUserJourneys Operation</seealso>
        ListUserJourneysResponse ListUserJourneys(ListUserJourneysRequest request);
#endif

        /// <summary>
        /// Lists user journeys for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUserJourneys service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListUserJourneys service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListUserJourneys">REST API Reference for ListUserJourneys Operation</seealso>
        Task<ListUserJourneysResponse> ListUserJourneysAsync(ListUserJourneysRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Sets the resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutScoringConfiguration service method.</param>
        /// <returns>The response from the PutScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutScoringConfiguration">REST API Reference for PutScoringConfiguration Operation</seealso>
        PutScoringConfigurationResponse PutScoringConfiguration(PutScoringConfigurationRequest request);
#endif

        /// <summary>
        /// Sets the resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutScoringConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutScoringConfiguration">REST API Reference for PutScoringConfiguration Operation</seealso>
        Task<PutScoringConfigurationResponse> PutScoringConfigurationAsync(PutScoringConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or updates the monitoring sources on a test. The operation is transactional —
        /// either every source is written or the call fails and nothing is written.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTestSources service method.</param>
        /// <returns>The response from the PutTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutTestSources">REST API Reference for PutTestSources Operation</seealso>
        PutTestSourcesResponse PutTestSources(PutTestSourcesRequest request);
#endif

        /// <summary>
        /// Adds or updates the monitoring sources on a test. The operation is transactional —
        /// either every source is written or the call fails and nothing is written.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTestSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutTestSources">REST API Reference for PutTestSources Operation</seealso>
        Task<PutTestSourcesResponse> PutTestSourcesAsync(PutTestSourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts generating dependency insights for a service. Generation runs asynchronously;
        /// the response returns the initial status, and you retrieve the results with GetDependencyInsights.
        /// To use this operation, you must have the <c>resiliencehub:StartDependencyInsights</c>
        /// permission on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartDependencyInsights service method.</param>
        /// <returns>The response from the StartDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartDependencyInsights">REST API Reference for StartDependencyInsights Operation</seealso>
        StartDependencyInsightsResponse StartDependencyInsights(StartDependencyInsightsRequest request);
#endif

        /// <summary>
        /// Starts generating dependency insights for a service. Generation runs asynchronously;
        /// the response returns the initial status, and you retrieve the results with GetDependencyInsights.
        /// To use this operation, you must have the <c>resiliencehub:StartDependencyInsights</c>
        /// permission on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartDependencyInsights service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartDependencyInsights">REST API Reference for StartDependencyInsights Operation</seealso>
        Task<StartDependencyInsightsResponse> StartDependencyInsightsAsync(StartDependencyInsightsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a failure mode assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartFailureModeAssessment service method.</param>
        /// <returns>The response from the StartFailureModeAssessment service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartFailureModeAssessment">REST API Reference for StartFailureModeAssessment Operation</seealso>
        StartFailureModeAssessmentResponse StartFailureModeAssessment(StartFailureModeAssessmentRequest request);
#endif

        /// <summary>
        /// Starts a failure mode assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartFailureModeAssessment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartFailureModeAssessment service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartFailureModeAssessment">REST API Reference for StartFailureModeAssessment Operation</seealso>
        Task<StartFailureModeAssessmentResponse> StartFailureModeAssessmentAsync(StartFailureModeAssessmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a run of a test. Each run scopes to the current resources in the service and
        /// produces a pass or fail outcome.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTestRun service method.</param>
        /// <returns>The response from the StartTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartTestRun">REST API Reference for StartTestRun Operation</seealso>
        StartTestRunResponse StartTestRun(StartTestRunRequest request);
#endif

        /// <summary>
        /// Starts a run of a test. Each run scopes to the current resources in the service and
        /// produces a pass or fail outcome.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTestRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartTestRun">REST API Reference for StartTestRun Operation</seealso>
        Task<StartTestRunResponse> StartTestRunAsync(StartTestRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Stops an in-progress test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTestRun service method.</param>
        /// <returns>The response from the StopTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StopTestRun">REST API Reference for StopTestRun Operation</seealso>
        StopTestRunResponse StopTestRun(StopTestRunRequest request);
#endif

        /// <summary>
        /// Stops an in-progress test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTestRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StopTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StopTestRun">REST API Reference for StopTestRun Operation</seealso>
        Task<StopTestRunResponse> StopTestRunAsync(StopTestRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds tags to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a resilience assertion.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssertion service method.</param>
        /// <returns>The response from the UpdateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateAssertion">REST API Reference for UpdateAssertion Operation</seealso>
        UpdateAssertionResponse UpdateAssertion(UpdateAssertionRequest request);
#endif

        /// <summary>
        /// Updates a resilience assertion.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssertion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateAssertion">REST API Reference for UpdateAssertion Operation</seealso>
        Task<UpdateAssertionResponse> UpdateAssertionAsync(UpdateAssertionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a dependency classification.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDependency service method.</param>
        /// <returns>The response from the UpdateDependency service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateDependency">REST API Reference for UpdateDependency Operation</seealso>
        UpdateDependencyResponse UpdateDependency(UpdateDependencyRequest request);
#endif

        /// <summary>
        /// Updates a dependency classification.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDependency service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateDependency service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateDependency">REST API Reference for UpdateDependency Operation</seealso>
        Task<UpdateDependencyResponse> UpdateDependencyAsync(UpdateDependencyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing finding.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFailureModeFinding service method.</param>
        /// <returns>The response from the UpdateFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateFailureModeFinding">REST API Reference for UpdateFailureModeFinding Operation</seealso>
        UpdateFailureModeFindingResponse UpdateFailureModeFinding(UpdateFailureModeFindingRequest request);
#endif

        /// <summary>
        /// Updates an existing finding.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFailureModeFinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateFailureModeFinding">REST API Reference for UpdateFailureModeFinding Operation</seealso>
        Task<UpdateFailureModeFindingResponse> UpdateFailureModeFindingAsync(UpdateFailureModeFindingRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePolicy service method.</param>
        /// <returns>The response from the UpdatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdatePolicy">REST API Reference for UpdatePolicy Operation</seealso>
        UpdatePolicyResponse UpdatePolicy(UpdatePolicyRequest request);
#endif

        /// <summary>
        /// Updates an existing resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdatePolicy">REST API Reference for UpdatePolicy Operation</seealso>
        Task<UpdatePolicyResponse> UpdatePolicyAsync(UpdatePolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateService service method.</param>
        /// <returns>The response from the UpdateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateService">REST API Reference for UpdateService Operation</seealso>
        UpdateServiceResponse UpdateService(UpdateServiceRequest request);
#endif

        /// <summary>
        /// Updates an existing service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateService">REST API Reference for UpdateService Operation</seealso>
        Task<UpdateServiceResponse> UpdateServiceAsync(UpdateServiceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateServiceFunction service method.</param>
        /// <returns>The response from the UpdateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateServiceFunction">REST API Reference for UpdateServiceFunction Operation</seealso>
        UpdateServiceFunctionResponse UpdateServiceFunction(UpdateServiceFunctionRequest request);
#endif

        /// <summary>
        /// Updates a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateServiceFunction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateServiceFunction">REST API Reference for UpdateServiceFunction Operation</seealso>
        Task<UpdateServiceFunctionResponse> UpdateServiceFunctionAsync(UpdateServiceFunctionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSystem service method.</param>
        /// <returns>The response from the UpdateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateSystem">REST API Reference for UpdateSystem Operation</seealso>
        UpdateSystemResponse UpdateSystem(UpdateSystemRequest request);
#endif

        /// <summary>
        /// Updates an existing system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateSystem">REST API Reference for UpdateSystem Operation</seealso>
        Task<UpdateSystemResponse> UpdateSystemAsync(UpdateSystemRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the configuration of an existing test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTest service method.</param>
        /// <returns>The response from the UpdateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTest">REST API Reference for UpdateTest Operation</seealso>
        UpdateTestResponse UpdateTest(UpdateTestRequest request);
#endif

        /// <summary>
        /// Updates the configuration of an existing test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTest">REST API Reference for UpdateTest Operation</seealso>
        Task<UpdateTestResponse> UpdateTestAsync(UpdateTestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the description and organization sharing of a custom test template. These
        /// settings apply to the template as a whole and don't create a new version. To change
        /// the actions or evaluation criteria, use <c>CreateTestTemplateVersion</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTestTemplate service method.</param>
        /// <returns>The response from the UpdateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTestTemplate">REST API Reference for UpdateTestTemplate Operation</seealso>
        UpdateTestTemplateResponse UpdateTestTemplate(UpdateTestTemplateRequest request);
#endif

        /// <summary>
        /// Updates the description and organization sharing of a custom test template. These
        /// settings apply to the template as a whole and don't create a new version. To change
        /// the actions or evaluation criteria, use <c>CreateTestTemplateVersion</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTestTemplate">REST API Reference for UpdateTestTemplate Operation</seealso>
        Task<UpdateTestTemplateResponse> UpdateTestTemplateAsync(UpdateTestTemplateRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateUserJourney service method.</param>
        /// <returns>The response from the UpdateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateUserJourney">REST API Reference for UpdateUserJourney Operation</seealso>
        UpdateUserJourneyResponse UpdateUserJourney(UpdateUserJourneyRequest request);
#endif

        /// <summary>
        /// Updates an existing user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateUserJourney">REST API Reference for UpdateUserJourney Operation</seealso>
        Task<UpdateUserJourneyResponse> UpdateUserJourneyAsync(UpdateUserJourneyRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonResiliencehubv2Config))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonResiliencehubv2Config();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonResiliencehubv2Config;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonResiliencehubv2Config to create AmazonResiliencehubv2Client");
            }

            return awsCredentials == null ?
                    new AmazonResiliencehubv2Client(serviceClientConfig) :
                    new AmazonResiliencehubv2Client(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
