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
using Amazon.CloudWatchOmni.Model;

#pragma warning disable CS1570

namespace Amazon.CloudWatchOmni
{
    /// <summary>
    /// <para>Interface for accessing CloudWatchOmni</para>
    ///
    /// CloudWatch Omni is a unified observability experience built on Amazon CloudWatch.
    /// You work in a space, an isolated environment that holds your telemetry and controls
    /// who can access it, and your data is stored in the CloudWatch Dataset for correlated
    /// analysis of logs, metrics, and traces.
    /// </summary>
    public partial interface IAmazonCloudWatchOmni : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        ICloudWatchOmniPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the current measurements of up to 50 SLOs in one space: state, attainment,
        /// error budget consumed, burn rate over one recent window, and the estimated time the
        /// budget runs out. GetOmniSlo and ListOmniSlos report the measurement taken when the
        /// state last changed; this operation reports it as of now. Each requested SLO appears
        /// exactly once, in reports or in errors. An SLO that does not exist in the space is
        /// a NOT_FOUND entry in errors, not a failure of the call.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetOmniSloReport service method.</param>
        /// <returns>The response from the BatchGetOmniSloReport service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/BatchGetOmniSloReport">REST API Reference for BatchGetOmniSloReport Operation</seealso>
        BatchGetOmniSloReportResponse BatchGetOmniSloReport(BatchGetOmniSloReportRequest request);
#endif

        /// <summary>
        /// Returns the current measurements of up to 50 SLOs in one space: state, attainment,
        /// error budget consumed, burn rate over one recent window, and the estimated time the
        /// budget runs out. GetOmniSlo and ListOmniSlos report the measurement taken when the
        /// state last changed; this operation reports it as of now. Each requested SLO appears
        /// exactly once, in reports or in errors. An SLO that does not exist in the space is
        /// a NOT_FOUND entry in errors, not a failure of the call.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetOmniSloReport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetOmniSloReport service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/BatchGetOmniSloReport">REST API Reference for BatchGetOmniSloReport Operation</seealso>
        Task<BatchGetOmniSloReportResponse> BatchGetOmniSloReportAsync(BatchGetOmniSloReportRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Completes a run that is reported from the caller's code. Call this after reporting
        /// the run's cases with PutExperimentRunResults. The run's status becomes COMPLETED,
        /// and the service computes its summary and, when it has a rule, its verdict. Cases that
        /// were never reported count as not run. The run record is written to the run's log stream
        /// in the experiment's results log group. After the run ends, PutExperimentRunResults
        /// calls for it fail with a ConflictException (RUN_TERMINAL).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CompleteExperimentRun service method.</param>
        /// <returns>The response from the CompleteExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CompleteExperimentRun">REST API Reference for CompleteExperimentRun Operation</seealso>
        CompleteExperimentRunResponse CompleteExperimentRun(CompleteExperimentRunRequest request);
#endif

        /// <summary>
        /// Completes a run that is reported from the caller's code. Call this after reporting
        /// the run's cases with PutExperimentRunResults. The run's status becomes COMPLETED,
        /// and the service computes its summary and, when it has a rule, its verdict. Cases that
        /// were never reported count as not run. The run record is written to the run's log stream
        /// in the experiment's results log group. After the run ends, PutExperimentRunResults
        /// calls for it fail with a ConflictException (RUN_TERMINAL).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CompleteExperimentRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CompleteExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CompleteExperimentRun">REST API Reference for CompleteExperimentRun Operation</seealso>
        Task<CompleteExperimentRunResponse> CompleteExperimentRunAsync(CompleteExperimentRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an AccessGrant that authorizes a principal to perform a set of actions on
        /// resources in a space. Optionally narrow the grant with scoped actions that limit it
        /// to specific resources and fields. Use ListAccessGrants and GetAccessGrant to retrieve
        /// grants, and DeleteAccessGrant to remove them.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessGrant service method.</param>
        /// <returns>The response from the CreateAccessGrant service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateAccessGrant">REST API Reference for CreateAccessGrant Operation</seealso>
        CreateAccessGrantResponse CreateAccessGrant(CreateAccessGrantRequest request);
#endif

        /// <summary>
        /// Creates an AccessGrant that authorizes a principal to perform a set of actions on
        /// resources in a space. Optionally narrow the grant with scoped actions that limit it
        /// to specific resources and fields. Use ListAccessGrants and GetAccessGrant to retrieve
        /// grants, and DeleteAccessGrant to remove them.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAccessGrant service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateAccessGrant">REST API Reference for CreateAccessGrant Operation</seealso>
        Task<CreateAccessGrantResponse> CreateAccessGrantAsync(CreateAccessGrantRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an access profile in a space. Use GetAccessProfile and ListAccessProfiles
        /// to retrieve profiles, and UpdateAccessProfile to modify one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessProfile service method.</param>
        /// <returns>The response from the CreateAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateAccessProfile">REST API Reference for CreateAccessProfile Operation</seealso>
        CreateAccessProfileResponse CreateAccessProfile(CreateAccessProfileRequest request);
#endif

        /// <summary>
        /// Creates an access profile in a space. Use GetAccessProfile and ListAccessProfiles
        /// to retrieve profiles, and UpdateAccessProfile to modify one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateAccessProfile">REST API Reference for CreateAccessProfile Operation</seealso>
        Task<CreateAccessProfileResponse> CreateAccessProfileAsync(CreateAccessProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new alert within a space. Use GetAlert and ListAlerts to retrieve alerts,
        /// UpdateAlert to modify one, and DeleteAlert to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAlert service method.</param>
        /// <returns>The response from the CreateAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateAlert">REST API Reference for CreateAlert Operation</seealso>
        CreateAlertResponse CreateAlert(CreateAlertRequest request);
#endif

        /// <summary>
        /// Creates a new alert within a space. Use GetAlert and ListAlerts to retrieve alerts,
        /// UpdateAlert to modify one, and DeleteAlert to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAlert service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateAlert">REST API Reference for CreateAlert Operation</seealso>
        Task<CreateAlertResponse> CreateAlertAsync(CreateAlertRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a domain with identity provider configuration. Use GetDomain to retrieve the
        /// domain, UpdateDomain to change its configuration, and CreateSpace to add spaces within
        /// it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomain service method.</param>
        /// <returns>The response from the CreateDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateDomain">REST API Reference for CreateDomain Operation</seealso>
        CreateDomainResponse CreateDomain(CreateDomainRequest request);
#endif

        /// <summary>
        /// Creates a domain with identity provider configuration. Use GetDomain to retrieve the
        /// domain, UpdateDomain to change its configuration, and CreateSpace to add spaces within
        /// it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomain service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateDomain">REST API Reference for CreateDomain Operation</seealso>
        Task<CreateDomainResponse> CreateDomainAsync(CreateDomainRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an AccessGrant that authorizes a principal to administer an organization domain.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomainAccessGrantForOrganization service method.</param>
        /// <returns>The response from the CreateDomainAccessGrantForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateDomainAccessGrantForOrganization">REST API Reference for CreateDomainAccessGrantForOrganization Operation</seealso>
        CreateDomainAccessGrantForOrganizationResponse CreateDomainAccessGrantForOrganization(CreateDomainAccessGrantForOrganizationRequest request);
#endif

        /// <summary>
        /// Creates an AccessGrant that authorizes a principal to administer an organization domain.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomainAccessGrantForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDomainAccessGrantForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateDomainAccessGrantForOrganization">REST API Reference for CreateDomainAccessGrantForOrganization Operation</seealso>
        Task<CreateDomainAccessGrantForOrganizationResponse> CreateDomainAccessGrantForOrganizationAsync(CreateDomainAccessGrantForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an organization-scoped domain for the caller's AWS Organization. Only the
        /// organization's management account can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomainForOrganization service method.</param>
        /// <returns>The response from the CreateDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateDomainForOrganization">REST API Reference for CreateDomainForOrganization Operation</seealso>
        CreateDomainForOrganizationResponse CreateDomainForOrganization(CreateDomainForOrganizationRequest request);
#endif

        /// <summary>
        /// Creates an organization-scoped domain for the caller's AWS Organization. Only the
        /// organization's management account can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDomainForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateDomainForOrganization">REST API Reference for CreateDomainForOrganization Operation</seealso>
        Task<CreateDomainForOrganizationResponse> CreateDomainForOrganizationAsync(CreateDomainForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an experiment. An experiment defines the target its runs are tested against
        /// and the configuration for its type; each run specifies the dataset it tests and the
        /// evaluators it is scored with. The name, description, and configuration can be changed
        /// later, but the target and type cannot. Use GetExperiment to retrieve the experiment,
        /// ListExperiments to enumerate experiments, UpdateExperiment to modify it, and DeleteExperiment
        /// to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateExperiment service method.</param>
        /// <returns>The response from the CreateExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateExperiment">REST API Reference for CreateExperiment Operation</seealso>
        CreateExperimentResponse CreateExperiment(CreateExperimentRequest request);
#endif

        /// <summary>
        /// Creates an experiment. An experiment defines the target its runs are tested against
        /// and the configuration for its type; each run specifies the dataset it tests and the
        /// evaluators it is scored with. The name, description, and configuration can be changed
        /// later, but the target and type cannot. Use GetExperiment to retrieve the experiment,
        /// ListExperiments to enumerate experiments, UpdateExperiment to modify it, and DeleteExperiment
        /// to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateExperiment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateExperiment">REST API Reference for CreateExperiment Operation</seealso>
        Task<CreateExperimentResponse> CreateExperimentAsync(CreateExperimentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an integration with a third-party provider. Returns the integration identifier
        /// and its initial status; when the provider requires interactive consent, an authorization
        /// URL is returned for the user to complete setup.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegration service method.</param>
        /// <returns>The response from the CreateIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateIntegration">REST API Reference for CreateIntegration Operation</seealso>
        CreateIntegrationResponse CreateIntegration(CreateIntegrationRequest request);
#endif

        /// <summary>
        /// Creates an integration with a third-party provider. Returns the integration identifier
        /// and its initial status; when the provider requires interactive consent, an authorization
        /// URL is returned for the user to complete setup.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateIntegration">REST API Reference for CreateIntegration Operation</seealso>
        Task<CreateIntegrationResponse> CreateIntegrationAsync(CreateIntegrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a lookup table from CSV content. A lookup table is a named set of rows that
        /// telemetry queries can join against. Every column is stored as a string. Lookup table
        /// names must be unique within the account and Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateLookup service method.</param>
        /// <returns>The response from the CreateLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateLookup">REST API Reference for CreateLookup Operation</seealso>
        CreateLookupResponse CreateLookup(CreateLookupRequest request);
#endif

        /// <summary>
        /// Creates a lookup table from CSV content. A lookup table is a named set of rows that
        /// telemetry queries can join against. Every column is stored as a string. Lookup table
        /// names must be unique within the account and Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateLookup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateLookup">REST API Reference for CreateLookup Operation</seealso>
        Task<CreateLookupResponse> CreateLookupAsync(CreateLookupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new dashboard within a space. Use GetOmniDashboard and ListOmniDashboards
        /// to retrieve dashboards, UpdateOmniDashboard to modify one, and DeleteOmniDashboard
        /// to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOmniDashboard service method.</param>
        /// <returns>The response from the CreateOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateOmniDashboard">REST API Reference for CreateOmniDashboard Operation</seealso>
        CreateOmniDashboardResponse CreateOmniDashboard(CreateOmniDashboardRequest request);
#endif

        /// <summary>
        /// Creates a new dashboard within a space. Use GetOmniDashboard and ListOmniDashboards
        /// to retrieve dashboards, UpdateOmniDashboard to modify one, and DeleteOmniDashboard
        /// to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOmniDashboard service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateOmniDashboard">REST API Reference for CreateOmniDashboard Operation</seealso>
        Task<CreateOmniDashboardResponse> CreateOmniDashboardAsync(CreateOmniDashboardRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a service level objective (SLO) within a space. The SLO measures a service
        /// against a reliability target over a time window.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOmniSlo service method.</param>
        /// <returns>The response from the CreateOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateOmniSlo">REST API Reference for CreateOmniSlo Operation</seealso>
        CreateOmniSloResponse CreateOmniSlo(CreateOmniSloRequest request);
#endif

        /// <summary>
        /// Creates a service level objective (SLO) within a space. The SLO measures a service
        /// against a reliability target over a time window.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOmniSlo service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateOmniSlo">REST API Reference for CreateOmniSlo Operation</seealso>
        Task<CreateOmniSloResponse> CreateOmniSloAsync(CreateOmniSloRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Generates a one-time code for deep-link authentication. Direct the user's browser
        /// to the returned deepLinkUrl before it expires. The code is exchanged for an authenticated,
        /// domain-scoped session and can be used only once.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimeDeepLinkCode service method.</param>
        /// <returns>The response from the CreateOneTimeDeepLinkCode service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateOneTimeDeepLinkCode">REST API Reference for CreateOneTimeDeepLinkCode Operation</seealso>
        CreateOneTimeDeepLinkCodeResponse CreateOneTimeDeepLinkCode(CreateOneTimeDeepLinkCodeRequest request);
#endif

        /// <summary>
        /// Generates a one-time code for deep-link authentication. Direct the user's browser
        /// to the returned deepLinkUrl before it expires. The code is exchanged for an authenticated,
        /// domain-scoped session and can be used only once.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimeDeepLinkCode service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOneTimeDeepLinkCode service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateOneTimeDeepLinkCode">REST API Reference for CreateOneTimeDeepLinkCode Operation</seealso>
        Task<CreateOneTimeDeepLinkCodeResponse> CreateOneTimeDeepLinkCodeAsync(CreateOneTimeDeepLinkCodeRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates the IAM roles that an organization member account needs before a space can
        /// be set up in it: the provisioning role, the space data access role, and the dataset
        /// integration role. It also creates an AgentCore evaluation role when `agentCoreEvaluationRoleConfiguration`
        /// is set. The provisioning role is reused when it already exists in the target account.
        /// The other roles are created once per `clientToken`: retrying with the same token and
        /// input returns the same roles. The caller must be the organization's management account
        /// or a delegated administrator with an access grant on the organization domain. The
        /// target account must be an active member of the same organization as the domain, and
        /// must not be the management account. Fails with ServiceQuotaExceededException when
        /// the target member account already has the maximum number of roles of a type the call
        /// creates, or has reached an IAM quota.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProvisioningRolesForOrganization service method.</param>
        /// <returns>The response from the CreateProvisioningRolesForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateProvisioningRolesForOrganization">REST API Reference for CreateProvisioningRolesForOrganization Operation</seealso>
        CreateProvisioningRolesForOrganizationResponse CreateProvisioningRolesForOrganization(CreateProvisioningRolesForOrganizationRequest request);
#endif

        /// <summary>
        /// Creates the IAM roles that an organization member account needs before a space can
        /// be set up in it: the provisioning role, the space data access role, and the dataset
        /// integration role. It also creates an AgentCore evaluation role when `agentCoreEvaluationRoleConfiguration`
        /// is set. The provisioning role is reused when it already exists in the target account.
        /// The other roles are created once per `clientToken`: retrying with the same token and
        /// input returns the same roles. The caller must be the organization's management account
        /// or a delegated administrator with an access grant on the organization domain. The
        /// target account must be an active member of the same organization as the domain, and
        /// must not be the management account. Fails with ServiceQuotaExceededException when
        /// the target member account already has the maximum number of roles of a type the call
        /// creates, or has reached an IAM quota.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProvisioningRolesForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProvisioningRolesForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateProvisioningRolesForOrganization">REST API Reference for CreateProvisioningRolesForOrganization Operation</seealso>
        Task<CreateProvisioningRolesForOrganizationResponse> CreateProvisioningRolesForOrganizationAsync(CreateProvisioningRolesForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a space in a domain. Use GetSpace to retrieve the space, ListSpaces to enumerate
        /// spaces, UpdateSpace to modify it, and DeleteSpace to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSpace service method.</param>
        /// <returns>The response from the CreateSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateSpace">REST API Reference for CreateSpace Operation</seealso>
        CreateSpaceResponse CreateSpace(CreateSpaceRequest request);
#endif

        /// <summary>
        /// Creates a space in a domain. Use GetSpace to retrieve the space, ListSpaces to enumerate
        /// spaces, UpdateSpace to modify it, and DeleteSpace to remove it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSpace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateSpace">REST API Reference for CreateSpace Operation</seealso>
        Task<CreateSpaceResponse> CreateSpaceAsync(CreateSpaceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new SQL view. A view is a named, reusable SQL query that can be referenced
        /// from telemetry queries. View names must be unique within the account and region. Only
        /// USER views can be created — MANAGED views are provisioned by AWS.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateView service method.</param>
        /// <returns>The response from the CreateView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateView">REST API Reference for CreateView Operation</seealso>
        CreateViewResponse CreateView(CreateViewRequest request);
#endif

        /// <summary>
        /// Creates a new SQL view. A view is a named, reusable SQL query that can be referenced
        /// from telemetry queries. View names must be unique within the account and region. Only
        /// USER views can be created — MANAGED views are provisioned by AWS.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/CreateView">REST API Reference for CreateView Operation</seealso>
        Task<CreateViewResponse> CreateViewAsync(CreateViewRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes an existing AccessGrant, revoking the access it granted. A service-managed
        /// grant cannot be deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessGrant service method.</param>
        /// <returns>The response from the DeleteAccessGrant service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteAccessGrant">REST API Reference for DeleteAccessGrant Operation</seealso>
        DeleteAccessGrantResponse DeleteAccessGrant(DeleteAccessGrantRequest request);
#endif

        /// <summary>
        /// Removes an existing AccessGrant, revoking the access it granted. A service-managed
        /// grant cannot be deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAccessGrant service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteAccessGrant">REST API Reference for DeleteAccessGrant Operation</seealso>
        Task<DeleteAccessGrantResponse> DeleteAccessGrantAsync(DeleteAccessGrantRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes an access profile. An access profile cannot be deleted while access grants
        /// reference it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessProfile service method.</param>
        /// <returns>The response from the DeleteAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteAccessProfile">REST API Reference for DeleteAccessProfile Operation</seealso>
        DeleteAccessProfileResponse DeleteAccessProfile(DeleteAccessProfileRequest request);
#endif

        /// <summary>
        /// Removes an access profile. An access profile cannot be deleted while access grants
        /// reference it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteAccessProfile">REST API Reference for DeleteAccessProfile Operation</seealso>
        Task<DeleteAccessProfileResponse> DeleteAccessProfileAsync(DeleteAccessProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an alert by its identifier. Idempotent: deleting an alert that has already
        /// been removed succeeds without error.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAlert service method.</param>
        /// <returns>The response from the DeleteAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteAlert">REST API Reference for DeleteAlert Operation</seealso>
        DeleteAlertResponse DeleteAlert(DeleteAlertRequest request);
#endif

        /// <summary>
        /// Deletes an alert by its identifier. Idempotent: deleting an alert that has already
        /// been removed succeeds without error.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAlert service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteAlert">REST API Reference for DeleteAlert Operation</seealso>
        Task<DeleteAlertResponse> DeleteAlertAsync(DeleteAlertRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes a domain and all of its resources. Call this operation in the Region where
        /// the domain was created. A domain cannot be deleted while it contains spaces.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomain service method.</param>
        /// <returns>The response from the DeleteDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteDomain">REST API Reference for DeleteDomain Operation</seealso>
        DeleteDomainResponse DeleteDomain(DeleteDomainRequest request);
#endif

        /// <summary>
        /// Removes a domain and all of its resources. Call this operation in the Region where
        /// the domain was created. A domain cannot be deleted while it contains spaces.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomain service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteDomain">REST API Reference for DeleteDomain Operation</seealso>
        Task<DeleteDomainResponse> DeleteDomainAsync(DeleteDomainRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes an existing organization access grant, revoking the access it granted. A service-managed
        /// grant cannot be deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomainAccessGrantForOrganization service method.</param>
        /// <returns>The response from the DeleteDomainAccessGrantForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteDomainAccessGrantForOrganization">REST API Reference for DeleteDomainAccessGrantForOrganization Operation</seealso>
        DeleteDomainAccessGrantForOrganizationResponse DeleteDomainAccessGrantForOrganization(DeleteDomainAccessGrantForOrganizationRequest request);
#endif

        /// <summary>
        /// Removes an existing organization access grant, revoking the access it granted. A service-managed
        /// grant cannot be deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomainAccessGrantForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteDomainAccessGrantForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteDomainAccessGrantForOrganization">REST API Reference for DeleteDomainAccessGrantForOrganization Operation</seealso>
        Task<DeleteDomainAccessGrantForOrganizationResponse> DeleteDomainAccessGrantForOrganizationAsync(DeleteDomainAccessGrantForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes an organization domain and all of its resources. Call this operation in the
        /// Region where the domain was created. A domain cannot be deleted while it contains
        /// spaces.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomainForOrganization service method.</param>
        /// <returns>The response from the DeleteDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteDomainForOrganization">REST API Reference for DeleteDomainForOrganization Operation</seealso>
        DeleteDomainForOrganizationResponse DeleteDomainForOrganization(DeleteDomainForOrganizationRequest request);
#endif

        /// <summary>
        /// Removes an organization domain and all of its resources. Call this operation in the
        /// Region where the domain was created. A domain cannot be deleted while it contains
        /// spaces.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteDomainForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteDomainForOrganization">REST API Reference for DeleteDomainForOrganization Operation</seealso>
        Task<DeleteDomainForOrganizationResponse> DeleteDomainForOrganizationAsync(DeleteDomainForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an experiment and its runs. The runs' stored results and cases are also deleted;
        /// records in the caller's log group are kept. Fails with a ConflictException while a
        /// run is RUNNING or STOPPING; stop the runs first. Deleting an experiment that does
        /// not exist or was already deleted succeeds. A large experiment can take more than one
        /// call: while the delete is still in progress, the call fails with a ConflictException
        /// (DELETE_IN_PROGRESS), and repeating the call continues it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteExperiment service method.</param>
        /// <returns>The response from the DeleteExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteExperiment">REST API Reference for DeleteExperiment Operation</seealso>
        DeleteExperimentResponse DeleteExperiment(DeleteExperimentRequest request);
#endif

        /// <summary>
        /// Deletes an experiment and its runs. The runs' stored results and cases are also deleted;
        /// records in the caller's log group are kept. Fails with a ConflictException while a
        /// run is RUNNING or STOPPING; stop the runs first. Deleting an experiment that does
        /// not exist or was already deleted succeeds. A large experiment can take more than one
        /// call: while the delete is still in progress, the call fails with a ConflictException
        /// (DELETE_IN_PROGRESS), and repeating the call continues it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteExperiment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteExperiment">REST API Reference for DeleteExperiment Operation</seealso>
        Task<DeleteExperimentResponse> DeleteExperimentAsync(DeleteExperimentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a run that has ended. Also deletes the run's stored results and cases, and
        /// the live control run of a target run. Records in the experiment's results log group,
        /// in the log stream {experimentId}/{runId}, are kept, so a deleted run's ID cannot be
        /// reused: PutExperimentRunResults fails with a ConflictException (RUN_ID_DELETED). Deleting
        /// a run that does not exist or was already deleted succeeds, but the experiment must
        /// exist. Fails with a ConflictException (RUN_ACTIVE) while the run is RUNNING or STOPPING;
        /// stop or complete it first. Also fails with RUN_REFERENCED for a live control run while
        /// its target run exists, and for the control of a RUNNING or STOPPING run. A run with
        /// many cases can need more than one call: DELETE_IN_PROGRESS means the delete is still
        /// in progress, and repeating the call continues it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteExperimentRun service method.</param>
        /// <returns>The response from the DeleteExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteExperimentRun">REST API Reference for DeleteExperimentRun Operation</seealso>
        DeleteExperimentRunResponse DeleteExperimentRun(DeleteExperimentRunRequest request);
#endif

        /// <summary>
        /// Deletes a run that has ended. Also deletes the run's stored results and cases, and
        /// the live control run of a target run. Records in the experiment's results log group,
        /// in the log stream {experimentId}/{runId}, are kept, so a deleted run's ID cannot be
        /// reused: PutExperimentRunResults fails with a ConflictException (RUN_ID_DELETED). Deleting
        /// a run that does not exist or was already deleted succeeds, but the experiment must
        /// exist. Fails with a ConflictException (RUN_ACTIVE) while the run is RUNNING or STOPPING;
        /// stop or complete it first. Also fails with RUN_REFERENCED for a live control run while
        /// its target run exists, and for the control of a RUNNING or STOPPING run. A run with
        /// many cases can need more than one call: DELETE_IN_PROGRESS means the delete is still
        /// in progress, and repeating the call continues it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteExperimentRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteExperimentRun">REST API Reference for DeleteExperimentRun Operation</seealso>
        Task<DeleteExperimentRunResponse> DeleteExperimentRunAsync(DeleteExperimentRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an integration. Returns the resulting status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegration service method.</param>
        /// <returns>The response from the DeleteIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteIntegration">REST API Reference for DeleteIntegration Operation</seealso>
        DeleteIntegrationResponse DeleteIntegration(DeleteIntegrationRequest request);
#endif

        /// <summary>
        /// Deletes an integration. Returns the resulting status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteIntegration">REST API Reference for DeleteIntegration Operation</seealso>
        Task<DeleteIntegrationResponse> DeleteIntegrationAsync(DeleteIntegrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified lookup table. Queries that join against the lookup table fail
        /// after it is deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteLookup service method.</param>
        /// <returns>The response from the DeleteLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteLookup">REST API Reference for DeleteLookup Operation</seealso>
        DeleteLookupResponse DeleteLookup(DeleteLookupRequest request);
#endif

        /// <summary>
        /// Deletes the specified lookup table. Queries that join against the lookup table fail
        /// after it is deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteLookup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteLookup">REST API Reference for DeleteLookup Operation</seealso>
        Task<DeleteLookupResponse> DeleteLookupAsync(DeleteLookupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes a dashboard from a space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOmniDashboard service method.</param>
        /// <returns>The response from the DeleteOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteOmniDashboard">REST API Reference for DeleteOmniDashboard Operation</seealso>
        DeleteOmniDashboardResponse DeleteOmniDashboard(DeleteOmniDashboardRequest request);
#endif

        /// <summary>
        /// Removes a dashboard from a space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOmniDashboard service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteOmniDashboard">REST API Reference for DeleteOmniDashboard Operation</seealso>
        Task<DeleteOmniDashboardResponse> DeleteOmniDashboardAsync(DeleteOmniDashboardRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an SLO by its identifier and stops its evaluation. Idempotent: deleting an
        /// SLO that has already been removed succeeds without error. An SLO that alerts reference
        /// is refused with a ConflictException (conflictType RESOURCE_IN_USE) unless force is
        /// true. The error does not name the alerts; ListAlerts with filterCriteria.sloIds lists
        /// them. With force, the alerts are not changed: the SLO's metrics stop being published,
        /// so they report their noData state (NODATA by default) until they are deleted or pointed
        /// at another SLO.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOmniSlo service method.</param>
        /// <returns>The response from the DeleteOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteOmniSlo">REST API Reference for DeleteOmniSlo Operation</seealso>
        DeleteOmniSloResponse DeleteOmniSlo(DeleteOmniSloRequest request);
#endif

        /// <summary>
        /// Deletes an SLO by its identifier and stops its evaluation. Idempotent: deleting an
        /// SLO that has already been removed succeeds without error. An SLO that alerts reference
        /// is refused with a ConflictException (conflictType RESOURCE_IN_USE) unless force is
        /// true. The error does not name the alerts; ListAlerts with filterCriteria.sloIds lists
        /// them. With force, the alerts are not changed: the SLO's metrics stop being published,
        /// so they report their noData state (NODATA by default) until they are deleted or pointed
        /// at another SLO.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOmniSlo service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteOmniSlo">REST API Reference for DeleteOmniSlo Operation</seealso>
        Task<DeleteOmniSloResponse> DeleteOmniSloAsync(DeleteOmniSloRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes a space and all of its resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSpace service method.</param>
        /// <returns>The response from the DeleteSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteSpace">REST API Reference for DeleteSpace Operation</seealso>
        DeleteSpaceResponse DeleteSpace(DeleteSpaceRequest request);
#endif

        /// <summary>
        /// Removes a space and all of its resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSpace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteSpace">REST API Reference for DeleteSpace Operation</seealso>
        Task<DeleteSpaceResponse> DeleteSpaceAsync(DeleteSpaceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified view. Queries that reference the view fail after it is deleted.
        /// Managed views cannot be deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteView service method.</param>
        /// <returns>The response from the DeleteView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteView">REST API Reference for DeleteView Operation</seealso>
        DeleteViewResponse DeleteView(DeleteViewRequest request);
#endif

        /// <summary>
        /// Deletes the specified view. Queries that reference the view fail after it is deleted.
        /// Managed views cannot be deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/DeleteView">REST API Reference for DeleteView Operation</seealso>
        Task<DeleteViewResponse> DeleteViewAsync(DeleteViewRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the full detail of a single AccessGrant by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGrant service method.</param>
        /// <returns>The response from the GetAccessGrant service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetAccessGrant">REST API Reference for GetAccessGrant Operation</seealso>
        GetAccessGrantResponse GetAccessGrant(GetAccessGrantRequest request);
#endif

        /// <summary>
        /// Retrieves the full detail of a single AccessGrant by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessGrant service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetAccessGrant">REST API Reference for GetAccessGrant Operation</seealso>
        Task<GetAccessGrantResponse> GetAccessGrantAsync(GetAccessGrantRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves an access profile by ID. The response indicates whether the calling principal
        /// is currently allowed to assume the profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessProfile service method.</param>
        /// <returns>The response from the GetAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetAccessProfile">REST API Reference for GetAccessProfile Operation</seealso>
        GetAccessProfileResponse GetAccessProfile(GetAccessProfileRequest request);
#endif

        /// <summary>
        /// Retrieves an access profile by ID. The response indicates whether the calling principal
        /// is currently allowed to assume the profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetAccessProfile">REST API Reference for GetAccessProfile Operation</seealso>
        Task<GetAccessProfileResponse> GetAccessProfileAsync(GetAccessProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single alert by its identifier. Use ListAlerts to enumerate alerts in
        /// the space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAlert service method.</param>
        /// <returns>The response from the GetAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetAlert">REST API Reference for GetAlert Operation</seealso>
        GetAlertResponse GetAlert(GetAlertRequest request);
#endif

        /// <summary>
        /// Retrieves a single alert by its identifier. Use ListAlerts to enumerate alerts in
        /// the space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAlert service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetAlert">REST API Reference for GetAlert Operation</seealso>
        Task<GetAlertResponse> GetAlertAsync(GetAlertRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Queries the context graph with filtering, traversal, and pagination support. Pagination
        /// note: nodes and edges are returned together as a coherent subgraph. Pagination cursors
        /// advance over nodes (the primary collection); each page includes all edges connecting
        /// nodes within that page. Callers should treat nodes as the paginated collection and
        /// edges as supplementary relationship data attached to those nodes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetContextGraph service method.</param>
        /// <returns>The response from the GetContextGraph service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetContextGraph">REST API Reference for GetContextGraph Operation</seealso>
        GetContextGraphResponse GetContextGraph(GetContextGraphRequest request);
#endif

        /// <summary>
        /// Queries the context graph with filtering, traversal, and pagination support. Pagination
        /// note: nodes and edges are returned together as a coherent subgraph. Pagination cursors
        /// advance over nodes (the primary collection); each page includes all edges connecting
        /// nodes within that page. Callers should treat nodes as the paginated collection and
        /// edges as supplementary relationship data attached to those nodes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetContextGraph service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetContextGraph service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetContextGraph">REST API Reference for GetContextGraph Operation</seealso>
        Task<GetContextGraphResponse> GetContextGraphAsync(GetContextGraphRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the details of a domain by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomain service method.</param>
        /// <returns>The response from the GetDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetDomain">REST API Reference for GetDomain Operation</seealso>
        GetDomainResponse GetDomain(GetDomainRequest request);
#endif

        /// <summary>
        /// Retrieves the details of a domain by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomain service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetDomain">REST API Reference for GetDomain Operation</seealso>
        Task<GetDomainResponse> GetDomainAsync(GetDomainRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the full detail of a single organization access grant by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainAccessGrantForOrganization service method.</param>
        /// <returns>The response from the GetDomainAccessGrantForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetDomainAccessGrantForOrganization">REST API Reference for GetDomainAccessGrantForOrganization Operation</seealso>
        GetDomainAccessGrantForOrganizationResponse GetDomainAccessGrantForOrganization(GetDomainAccessGrantForOrganizationRequest request);
#endif

        /// <summary>
        /// Retrieves the full detail of a single organization access grant by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainAccessGrantForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDomainAccessGrantForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetDomainAccessGrantForOrganization">REST API Reference for GetDomainAccessGrantForOrganization Operation</seealso>
        Task<GetDomainAccessGrantForOrganizationResponse> GetDomainAccessGrantForOrganizationAsync(GetDomainAccessGrantForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the details of an organization domain by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainForOrganization service method.</param>
        /// <returns>The response from the GetDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetDomainForOrganization">REST API Reference for GetDomainForOrganization Operation</seealso>
        GetDomainForOrganizationResponse GetDomainForOrganization(GetDomainForOrganizationRequest request);
#endif

        /// <summary>
        /// Retrieves the details of an organization domain by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDomainForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetDomainForOrganization">REST API Reference for GetDomainForOrganization Operation</seealso>
        Task<GetDomainForOrganizationResponse> GetDomainForOrganizationAsync(GetDomainForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the details of an experiment by ID. The response includes the experiment's
        /// target, type, configuration, run count, latest run, and baseline run. To read the
        /// experiment's tags, call ListTagsForResource with its ARN. Use ListExperiments to enumerate
        /// experiments.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExperiment service method.</param>
        /// <returns>The response from the GetExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetExperiment">REST API Reference for GetExperiment Operation</seealso>
        GetExperimentResponse GetExperiment(GetExperimentRequest request);
#endif

        /// <summary>
        /// Retrieves the details of an experiment by ID. The response includes the experiment's
        /// target, type, configuration, run count, latest run, and baseline run. To read the
        /// experiment's tags, call ListTagsForResource with its ARN. Use ListExperiments to enumerate
        /// experiments.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExperiment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetExperiment">REST API Reference for GetExperiment Operation</seealso>
        Task<GetExperimentResponse> GetExperimentAsync(GetExperimentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the details of a run. The response includes the run's status, progress,
        /// case summary, evaluator metrics and, when it has a rule, its verdict and the checks
        /// behind it. For a hosted run, it also includes the batch evaluation's progress.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExperimentRun service method.</param>
        /// <returns>The response from the GetExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetExperimentRun">REST API Reference for GetExperimentRun Operation</seealso>
        GetExperimentRunResponse GetExperimentRun(GetExperimentRunRequest request);
#endif

        /// <summary>
        /// Retrieves the details of a run. The response includes the run's status, progress,
        /// case summary, evaluator metrics and, when it has a rule, its verdict and the checks
        /// behind it. For a hosted run, it also includes the batch evaluation's progress.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExperimentRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetExperimentRun">REST API Reference for GetExperimentRun Operation</seealso>
        Task<GetExperimentRunResponse> GetExperimentRunAsync(GetExperimentRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a single integration, identified by its identifier, Amazon
        /// Resource Name, or name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegration service method.</param>
        /// <returns>The response from the GetIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetIntegration">REST API Reference for GetIntegration Operation</seealso>
        GetIntegrationResponse GetIntegration(GetIntegrationRequest request);
#endif

        /// <summary>
        /// Returns the details of a single integration, identified by its identifier, Amazon
        /// Resource Name, or name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetIntegration">REST API Reference for GetIntegration Operation</seealso>
        Task<GetIntegrationResponse> GetIntegrationAsync(GetIntegrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the intelligence configuration for the calling account in the current Region.
        /// The account is the account of the caller's credentials; the request does not name
        /// it. If the account has no configuration yet, the response is the default configuration,
        /// with intelligenceEnabled set to false.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntelligenceConfiguration service method.</param>
        /// <returns>The response from the GetIntelligenceConfiguration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetIntelligenceConfiguration">REST API Reference for GetIntelligenceConfiguration Operation</seealso>
        GetIntelligenceConfigurationResponse GetIntelligenceConfiguration(GetIntelligenceConfigurationRequest request);
#endif

        /// <summary>
        /// Retrieves the intelligence configuration for the calling account in the current Region.
        /// The account is the account of the caller's credentials; the request does not name
        /// it. If the account has no configuration yet, the response is the default configuration,
        /// with intelligenceEnabled set to false.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetIntelligenceConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetIntelligenceConfiguration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetIntelligenceConfiguration">REST API Reference for GetIntelligenceConfiguration Operation</seealso>
        Task<GetIntelligenceConfigurationResponse> GetIntelligenceConfigurationAsync(GetIntelligenceConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the metadata of the specified lookup table.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLookup service method.</param>
        /// <returns>The response from the GetLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetLookup">REST API Reference for GetLookup Operation</seealso>
        GetLookupResponse GetLookup(GetLookupRequest request);
#endif

        /// <summary>
        /// Returns the metadata of the specified lookup table.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLookup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetLookup">REST API Reference for GetLookup Operation</seealso>
        Task<GetLookupResponse> GetLookupAsync(GetLookupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the content of the specified lookup table as CSV.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLookupData service method.</param>
        /// <returns>The response from the GetLookupData service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetLookupData">REST API Reference for GetLookupData Operation</seealso>
        GetLookupDataResponse GetLookupData(GetLookupDataRequest request);
#endif

        /// <summary>
        /// Returns the content of the specified lookup table as CSV.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLookupData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetLookupData service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetLookupData">REST API Reference for GetLookupData Operation</seealso>
        Task<GetLookupDataResponse> GetLookupDataAsync(GetLookupDataRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a dashboard by ID within a space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOmniDashboard service method.</param>
        /// <returns>The response from the GetOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetOmniDashboard">REST API Reference for GetOmniDashboard Operation</seealso>
        GetOmniDashboardResponse GetOmniDashboard(GetOmniDashboardRequest request);
#endif

        /// <summary>
        /// Retrieves a dashboard by ID within a space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOmniDashboard service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetOmniDashboard">REST API Reference for GetOmniDashboard Operation</seealso>
        Task<GetOmniDashboardResponse> GetOmniDashboardAsync(GetOmniDashboardRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single service level objective (SLO) by its identifier, including its
        /// definition and its current state. The state reports the measurement taken when the
        /// state last changed, not a live figure. Use ListOmniSlos to enumerate the SLOs in a
        /// space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOmniSlo service method.</param>
        /// <returns>The response from the GetOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetOmniSlo">REST API Reference for GetOmniSlo Operation</seealso>
        GetOmniSloResponse GetOmniSlo(GetOmniSloRequest request);
#endif

        /// <summary>
        /// Retrieves a single service level objective (SLO) by its identifier, including its
        /// definition and its current state. The state reports the measurement taken when the
        /// state last changed, not a live figure. Use ListOmniSlos to enumerate the SLOs in a
        /// space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOmniSlo service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetOmniSlo">REST API Reference for GetOmniSlo Operation</seealso>
        Task<GetOmniSloResponse> GetOmniSloAsync(GetOmniSloRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the details of a space by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpace service method.</param>
        /// <returns>The response from the GetSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetSpace">REST API Reference for GetSpace Operation</seealso>
        GetSpaceResponse GetSpace(GetSpaceRequest request);
#endif

        /// <summary>
        /// Retrieves the details of a space by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetSpace">REST API Reference for GetSpace Operation</seealso>
        Task<GetSpaceResponse> GetSpaceAsync(GetSpaceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns temporary credentials for a space in an organization member account. The credentials
        /// are valid for one hour. The caller must be the organization's management account or
        /// a delegated administrator with access to the target space. The target account must
        /// be an active member of the same organization as the domain, and the space must already
        /// exist.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpaceCredentialsForOrganization service method.</param>
        /// <returns>The response from the GetSpaceCredentialsForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetSpaceCredentialsForOrganization">REST API Reference for GetSpaceCredentialsForOrganization Operation</seealso>
        GetSpaceCredentialsForOrganizationResponse GetSpaceCredentialsForOrganization(GetSpaceCredentialsForOrganizationRequest request);
#endif

        /// <summary>
        /// Returns temporary credentials for a space in an organization member account. The credentials
        /// are valid for one hour. The caller must be the organization's management account or
        /// a delegated administrator with access to the target space. The target account must
        /// be an active member of the same organization as the domain, and the space must already
        /// exist.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpaceCredentialsForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSpaceCredentialsForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetSpaceCredentialsForOrganization">REST API Reference for GetSpaceCredentialsForOrganization Operation</seealso>
        Task<GetSpaceCredentialsForOrganizationResponse> GetSpaceCredentialsForOrganizationAsync(GetSpaceCredentialsForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns temporary credentials for working with data in a space, limited to the actions
        /// you request. The credentials allow only the requested actions that can be granted
        /// in the space and that your access grants allow. Requested actions that cannot be conferred
        /// are ignored rather than rejected.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpaceDataAccess service method.</param>
        /// <returns>The response from the GetSpaceDataAccess service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.PolicyTooLargeException">
        /// The requested actions produce a credential that exceeds the maximum size. Request
        /// fewer actions.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetSpaceDataAccess">REST API Reference for GetSpaceDataAccess Operation</seealso>
        GetSpaceDataAccessResponse GetSpaceDataAccess(GetSpaceDataAccessRequest request);
#endif

        /// <summary>
        /// Returns temporary credentials for working with data in a space, limited to the actions
        /// you request. The credentials allow only the requested actions that can be granted
        /// in the space and that your access grants allow. Requested actions that cannot be conferred
        /// are ignored rather than rejected.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpaceDataAccess service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSpaceDataAccess service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.PolicyTooLargeException">
        /// The requested actions produce a credential that exceeds the maximum size. Request
        /// fewer actions.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetSpaceDataAccess">REST API Reference for GetSpaceDataAccess Operation</seealso>
        Task<GetSpaceDataAccessResponse> GetSpaceDataAccessAsync(GetSpaceDataAccessRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the results for the specified query.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTelemetryQueryResults service method.</param>
        /// <returns>The response from the GetTelemetryQueryResults service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetTelemetryQueryResults">REST API Reference for GetTelemetryQueryResults Operation</seealso>
        GetTelemetryQueryResultsResponse GetTelemetryQueryResults(GetTelemetryQueryResultsRequest request);
#endif

        /// <summary>
        /// Returns the results for the specified query.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTelemetryQueryResults service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTelemetryQueryResults service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetTelemetryQueryResults">REST API Reference for GetTelemetryQueryResults Operation</seealso>
        Task<GetTelemetryQueryResultsResponse> GetTelemetryQueryResultsAsync(GetTelemetryQueryResultsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the definition and metadata of the specified view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetView service method.</param>
        /// <returns>The response from the GetView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetView">REST API Reference for GetView Operation</seealso>
        GetViewResponse GetView(GetViewRequest request);
#endif

        /// <summary>
        /// Returns the definition and metadata of the specified view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/GetView">REST API Reference for GetView Operation</seealso>
        Task<GetViewResponse> GetViewAsync(GetViewRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns AccessGrants, with optional filtering by domain, space, principal, or permission.
        /// A grant is returned only when it matches every filter supplied. With no filters, returns
        /// the grants for the current account and Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessGrants service method.</param>
        /// <returns>The response from the ListAccessGrants service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAccessGrants">REST API Reference for ListAccessGrants Operation</seealso>
        ListAccessGrantsResponse ListAccessGrants(ListAccessGrantsRequest request);
#endif

        /// <summary>
        /// Returns AccessGrants, with optional filtering by domain, space, principal, or permission.
        /// A grant is returned only when it matches every filter supplied. With no filters, returns
        /// the grants for the current account and Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessGrants service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAccessGrants service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAccessGrants">REST API Reference for ListAccessGrants Operation</seealso>
        Task<ListAccessGrantsResponse> ListAccessGrantsAsync(ListAccessGrantsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the access profiles in a space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessProfiles service method.</param>
        /// <returns>The response from the ListAccessProfiles service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAccessProfiles">REST API Reference for ListAccessProfiles Operation</seealso>
        ListAccessProfilesResponse ListAccessProfiles(ListAccessProfilesRequest request);
#endif

        /// <summary>
        /// Returns the access profiles in a space.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessProfiles service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAccessProfiles service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAccessProfiles">REST API Reference for ListAccessProfiles Operation</seealso>
        Task<ListAccessProfilesResponse> ListAccessProfilesAsync(ListAccessProfilesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists alerts within a space, optionally filtered by exact name(s), a single name prefix,
        /// or exact alertId(s), with pagination. Use GetAlert to retrieve a single alert's full
        /// detail.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAlerts service method.</param>
        /// <returns>The response from the ListAlerts service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAlerts">REST API Reference for ListAlerts Operation</seealso>
        ListAlertsResponse ListAlerts(ListAlertsRequest request);
#endif

        /// <summary>
        /// Lists alerts within a space, optionally filtered by exact name(s), a single name prefix,
        /// or exact alertId(s), with pagination. Use GetAlert to retrieve a single alert's full
        /// detail.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAlerts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAlerts service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAlerts">REST API Reference for ListAlerts Operation</seealso>
        Task<ListAlertsResponse> ListAlertsAsync(ListAlertsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This operation is part of Observations, which is in preview release for Amazon CloudWatch
        /// Omni and is subject to change. Retrieves the anomalies matching the given filters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAnomalies service method.</param>
        /// <returns>The response from the ListAnomalies service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAnomalies">REST API Reference for ListAnomalies Operation</seealso>
        ListAnomaliesResponse ListAnomalies(ListAnomaliesRequest request);
#endif

        /// <summary>
        /// This operation is part of Observations, which is in preview release for Amazon CloudWatch
        /// Omni and is subject to change. Retrieves the anomalies matching the given filters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAnomalies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAnomalies service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListAnomalies">REST API Reference for ListAnomalies Operation</seealso>
        Task<ListAnomaliesResponse> ListAnomaliesAsync(ListAnomaliesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns organization-level domain access grants, with optional filtering by domain,
        /// principal, or permission. A grant is returned only when it matches every filter supplied.
        /// With no filters, returns the grants for the caller's organization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomainAccessGrantsForOrganization service method.</param>
        /// <returns>The response from the ListDomainAccessGrantsForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListDomainAccessGrantsForOrganization">REST API Reference for ListDomainAccessGrantsForOrganization Operation</seealso>
        ListDomainAccessGrantsForOrganizationResponse ListDomainAccessGrantsForOrganization(ListDomainAccessGrantsForOrganizationRequest request);
#endif

        /// <summary>
        /// Returns organization-level domain access grants, with optional filtering by domain,
        /// principal, or permission. A grant is returned only when it matches every filter supplied.
        /// With no filters, returns the grants for the caller's organization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomainAccessGrantsForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDomainAccessGrantsForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListDomainAccessGrantsForOrganization">REST API Reference for ListDomainAccessGrantsForOrganization Operation</seealso>
        Task<ListDomainAccessGrantsForOrganizationResponse> ListDomainAccessGrantsForOrganizationAsync(ListDomainAccessGrantsForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the caller's domains: the account-scoped domain and the organization-scoped
        /// domain, if either exists. At most two domains are returned.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomains service method.</param>
        /// <returns>The response from the ListDomains service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListDomains">REST API Reference for ListDomains Operation</seealso>
        ListDomainsResponse ListDomains(ListDomainsRequest request);
#endif

        /// <summary>
        /// Returns the caller's domains: the account-scoped domain and the organization-scoped
        /// domain, if either exists. At most two domains are returned.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDomains service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDomains service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListDomains">REST API Reference for ListDomains Operation</seealso>
        Task<ListDomainsResponse> ListDomainsAsync(ListDomainsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the runs of an experiment. Returns a summary for each run, newest first. Use
        /// GetExperimentRun to retrieve a single run's full details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExperimentRuns service method.</param>
        /// <returns>The response from the ListExperimentRuns service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListExperimentRuns">REST API Reference for ListExperimentRuns Operation</seealso>
        ListExperimentRunsResponse ListExperimentRuns(ListExperimentRunsRequest request);
#endif

        /// <summary>
        /// Lists the runs of an experiment. Returns a summary for each run, newest first. Use
        /// GetExperimentRun to retrieve a single run's full details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExperimentRuns service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListExperimentRuns service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListExperimentRuns">REST API Reference for ListExperimentRuns Operation</seealso>
        Task<ListExperimentRunsResponse> ListExperimentRunsAsync(ListExperimentRunsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the experiments in the caller's account. Returns a summary for each experiment,
        /// newest first. Results can be filtered by experiment type, target service name, and
        /// creation time. An experiment is returned only when it matches every specified filter.
        /// Use GetExperiment to retrieve a single experiment's full detail. To find experiments
        /// by tag, use the Resource Groups Tagging API.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExperiments service method.</param>
        /// <returns>The response from the ListExperiments service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListExperiments">REST API Reference for ListExperiments Operation</seealso>
        ListExperimentsResponse ListExperiments(ListExperimentsRequest request);
#endif

        /// <summary>
        /// Lists the experiments in the caller's account. Returns a summary for each experiment,
        /// newest first. Results can be filtered by experiment type, target service name, and
        /// creation time. An experiment is returned only when it matches every specified filter.
        /// Use GetExperiment to retrieve a single experiment's full detail. To find experiments
        /// by tag, use the Resource Groups Tagging API.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExperiments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListExperiments service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListExperiments">REST API Reference for ListExperiments Operation</seealso>
        Task<ListExperimentsResponse> ListExperimentsAsync(ListExperimentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the integrations in the account, optionally filtered by type, status, or name.
        /// Results are paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrations service method.</param>
        /// <returns>The response from the ListIntegrations service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListIntegrations">REST API Reference for ListIntegrations Operation</seealso>
        ListIntegrationsResponse ListIntegrations(ListIntegrationsRequest request);
#endif

        /// <summary>
        /// Lists the integrations in the account, optionally filtered by type, status, or name.
        /// Results are paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListIntegrations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListIntegrations service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListIntegrations">REST API Reference for ListIntegrations Operation</seealso>
        Task<ListIntegrationsResponse> ListIntegrationsAsync(ListIntegrationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the lookup tables in the caller's account and Region. Returns a summary for
        /// each table. Content is not included.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListLookups service method.</param>
        /// <returns>The response from the ListLookups service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListLookups">REST API Reference for ListLookups Operation</seealso>
        ListLookupsResponse ListLookups(ListLookupsRequest request);
#endif

        /// <summary>
        /// Lists the lookup tables in the caller's account and Region. Returns a summary for
        /// each table. Content is not included.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListLookups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListLookups service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListLookups">REST API Reference for ListLookups Operation</seealso>
        Task<ListLookupsResponse> ListLookupsAsync(ListLookupsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This operation is part of Observations, which is in preview release for Amazon CloudWatch
        /// Omni and is subject to change. Lists observations matching the given filters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListObservations service method.</param>
        /// <returns>The response from the ListObservations service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListObservations">REST API Reference for ListObservations Operation</seealso>
        ListObservationsResponse ListObservations(ListObservationsRequest request);
#endif

        /// <summary>
        /// This operation is part of Observations, which is in preview release for Amazon CloudWatch
        /// Omni and is subject to change. Lists observations matching the given filters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListObservations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListObservations service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListObservations">REST API Reference for ListObservations Operation</seealso>
        Task<ListObservationsResponse> ListObservationsAsync(ListObservationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the dashboards in a space, optionally filtered by name prefix.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOmniDashboards service method.</param>
        /// <returns>The response from the ListOmniDashboards service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListOmniDashboards">REST API Reference for ListOmniDashboards Operation</seealso>
        ListOmniDashboardsResponse ListOmniDashboards(ListOmniDashboardsRequest request);
#endif

        /// <summary>
        /// Returns the dashboards in a space, optionally filtered by name prefix.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOmniDashboards service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOmniDashboards service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListOmniDashboards">REST API Reference for ListOmniDashboards Operation</seealso>
        Task<ListOmniDashboardsResponse> ListOmniDashboardsAsync(ListOmniDashboardsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the SLOs in a space, with their current state, optionally filtered and sorted,
        /// with pagination. Each item reports the measurement taken when its state last changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOmniSlos service method.</param>
        /// <returns>The response from the ListOmniSlos service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListOmniSlos">REST API Reference for ListOmniSlos Operation</seealso>
        ListOmniSlosResponse ListOmniSlos(ListOmniSlosRequest request);
#endif

        /// <summary>
        /// Lists the SLOs in a space, with their current state, optionally filtered and sorted,
        /// with pagination. Each item reports the measurement taken when its state last changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOmniSlos service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOmniSlos service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListOmniSlos">REST API Reference for ListOmniSlos Operation</seealso>
        Task<ListOmniSlosResponse> ListOmniSlosAsync(ListOmniSlosRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the spaces in the account, optionally filtered by domain.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSpaces service method.</param>
        /// <returns>The response from the ListSpaces service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListSpaces">REST API Reference for ListSpaces Operation</seealso>
        ListSpacesResponse ListSpaces(ListSpacesRequest request);
#endif

        /// <summary>
        /// Returns the spaces in the account, optionally filtered by domain.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSpaces service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSpaces service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListSpaces">REST API Reference for ListSpaces Operation</seealso>
        Task<ListSpacesResponse> ListSpacesAsync(ListSpacesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the spaces across all member accounts in the organization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSpacesForOrganization service method.</param>
        /// <returns>The response from the ListSpacesForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListSpacesForOrganization">REST API Reference for ListSpacesForOrganization Operation</seealso>
        ListSpacesForOrganizationResponse ListSpacesForOrganization(ListSpacesForOrganizationRequest request);
#endif

        /// <summary>
        /// Returns the spaces across all member accounts in the organization.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSpacesForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSpacesForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListSpacesForOrganization">REST API Reference for ListSpacesForOrganization Operation</seealso>
        Task<ListSpacesForOrganizationResponse> ListSpacesForOrganizationAsync(ListSpacesForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists fields available for telemetry queries. Returns a list of fields included in
        /// the specified dataset, granular to telemetry type. Returned field names reflect the
        /// exact stored casing and are case-sensitive when referenced in query expressions; the
        /// query engine does not normalize identifier case.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTelemetryFields service method.</param>
        /// <returns>The response from the ListTelemetryFields service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListTelemetryFields">REST API Reference for ListTelemetryFields Operation</seealso>
        ListTelemetryFieldsResponse ListTelemetryFields(ListTelemetryFieldsRequest request);
#endif

        /// <summary>
        /// Lists fields available for telemetry queries. Returns a list of fields included in
        /// the specified dataset, granular to telemetry type. Returned field names reflect the
        /// exact stored casing and are case-sensitive when referenced in query expressions; the
        /// query engine does not normalize identifier case.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTelemetryFields service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTelemetryFields service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListTelemetryFields">REST API Reference for ListTelemetryFields Operation</seealso>
        Task<ListTelemetryFieldsResponse> ListTelemetryFieldsAsync(ListTelemetryFieldsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists telemetry query sessions. Returns a list of telemetry query sessions owned by
        /// the caller.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTelemetryQuerySessions service method.</param>
        /// <returns>The response from the ListTelemetryQuerySessions service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListTelemetryQuerySessions">REST API Reference for ListTelemetryQuerySessions Operation</seealso>
        ListTelemetryQuerySessionsResponse ListTelemetryQuerySessions(ListTelemetryQuerySessionsRequest request);
#endif

        /// <summary>
        /// Lists telemetry query sessions. Returns a list of telemetry query sessions owned by
        /// the caller.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTelemetryQuerySessions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTelemetryQuerySessions service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListTelemetryQuerySessions">REST API Reference for ListTelemetryQuerySessions Operation</seealso>
        Task<ListTelemetryQuerySessionsResponse> ListTelemetryQuerySessionsAsync(ListTelemetryQuerySessionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the views in the caller's account and region. Returns a summary for each view,
        /// optionally filtered by view type. View definitions are not included — use GetView
        /// to retrieve them.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListViews service method.</param>
        /// <returns>The response from the ListViews service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListViews">REST API Reference for ListViews Operation</seealso>
        ListViewsResponse ListViews(ListViewsRequest request);
#endif

        /// <summary>
        /// Lists the views in the caller's account and region. Returns a summary for each view,
        /// optionally filtered by view type. View definitions are not included — use GetView
        /// to retrieve them.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListViews service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListViews service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/ListViews">REST API Reference for ListViews Operation</seealso>
        Task<ListViewsResponse> ListViewsAsync(ListViewsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Reports a batch of scored cases for a run. Applies to runs reported from the caller's
        /// code (REPORTED runs). Each call reports up to 25 cases. The first call with a new
        /// runId creates the run and must include the run block. Repeat the call to report more
        /// cases, then call CompleteExperimentRun to end the run. Fails with a ConflictException
        /// (RUN_TERMINAL) for a run that has ended, and (RUN_ID_DELETED) for the runId of a deleted
        /// run. The batch is atomic: an invalid item fails the whole request with a ValidationException
        /// that names the item and field (for example, results[3].caseId), and nothing is written.
        /// A request is at most 1 MB, and each results item at most 256 KB as canonical JSON.
        /// A larger item fails with a ValidationException, and a larger request is rejected before
        /// it reaches the API.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutExperimentRunResults service method.</param>
        /// <returns>The response from the PutExperimentRunResults service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/PutExperimentRunResults">REST API Reference for PutExperimentRunResults Operation</seealso>
        PutExperimentRunResultsResponse PutExperimentRunResults(PutExperimentRunResultsRequest request);
#endif

        /// <summary>
        /// Reports a batch of scored cases for a run. Applies to runs reported from the caller's
        /// code (REPORTED runs). Each call reports up to 25 cases. The first call with a new
        /// runId creates the run and must include the run block. Repeat the call to report more
        /// cases, then call CompleteExperimentRun to end the run. Fails with a ConflictException
        /// (RUN_TERMINAL) for a run that has ended, and (RUN_ID_DELETED) for the runId of a deleted
        /// run. The batch is atomic: an invalid item fails the whole request with a ValidationException
        /// that names the item and field (for example, results[3].caseId), and nothing is written.
        /// A request is at most 1 MB, and each results item at most 256 KB as canonical JSON.
        /// A larger item fails with a ValidationException, and a larger request is rejected before
        /// it reaches the API.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutExperimentRunResults service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutExperimentRunResults service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/PutExperimentRunResults">REST API Reference for PutExperimentRunResults Operation</seealso>
        Task<PutExperimentRunResultsResponse> PutExperimentRunResultsAsync(PutExperimentRunResultsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates or updates the intelligence configuration for the calling account in the current
        /// Region. The account is the account of the caller's credentials; the request does not
        /// name it. Set intelligenceEnabled to true to enable Observations, or to false to disable
        /// it. A request that sets no setting fails with ValidationException. Each setting that
        /// the request sends replaces the stored value, and each setting that it omits stays
        /// unchanged. An automatic-investigation entry for the stored integration sent without
        /// minimumSeverity keeps the stored minimumSeverity. The service does not check whether
        /// the configuration changed after the caller last read it. The request carries no version,
        /// so a request based on an earlier GetIntelligenceConfiguration response replaces any
        /// change saved after that read, and no error is returned. One exception is a notification
        /// target sent with a targetId that is no longer stored, for example because another
        /// save removed it, which fails with ValidationException. ConflictException means only
        /// that another update was saved while this request was being processed, after the service
        /// read the configuration for this request and before it saved the result. The service
        /// checks for such a change to the notification targets when the request carries notificationTargets,
        /// to the automatic-investigation entries when it carries autoInvestigations, and to
        /// the KMS key when it sets a new key or removes the key. A request that adds a notification
        /// target or changes its filter also fails with ConflictException if Observations is
        /// turned off while the request is being processed. Other updates saved while the request
        /// is being processed can also cause ConflictException. When the request fails with ConflictException,
        /// nothing is saved. To lower the chance of replacing another caller's change, call GetIntelligenceConfiguration
        /// right before saving, and omit each setting that you do not mean to change. The service
        /// does not use clientToken to recognize a retry, so a retried request is processed again
        /// like a new one (see clientToken).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutIntelligenceConfiguration service method.</param>
        /// <returns>The response from the PutIntelligenceConfiguration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/PutIntelligenceConfiguration">REST API Reference for PutIntelligenceConfiguration Operation</seealso>
        PutIntelligenceConfigurationResponse PutIntelligenceConfiguration(PutIntelligenceConfigurationRequest request);
#endif

        /// <summary>
        /// Creates or updates the intelligence configuration for the calling account in the current
        /// Region. The account is the account of the caller's credentials; the request does not
        /// name it. Set intelligenceEnabled to true to enable Observations, or to false to disable
        /// it. A request that sets no setting fails with ValidationException. Each setting that
        /// the request sends replaces the stored value, and each setting that it omits stays
        /// unchanged. An automatic-investigation entry for the stored integration sent without
        /// minimumSeverity keeps the stored minimumSeverity. The service does not check whether
        /// the configuration changed after the caller last read it. The request carries no version,
        /// so a request based on an earlier GetIntelligenceConfiguration response replaces any
        /// change saved after that read, and no error is returned. One exception is a notification
        /// target sent with a targetId that is no longer stored, for example because another
        /// save removed it, which fails with ValidationException. ConflictException means only
        /// that another update was saved while this request was being processed, after the service
        /// read the configuration for this request and before it saved the result. The service
        /// checks for such a change to the notification targets when the request carries notificationTargets,
        /// to the automatic-investigation entries when it carries autoInvestigations, and to
        /// the KMS key when it sets a new key or removes the key. A request that adds a notification
        /// target or changes its filter also fails with ConflictException if Observations is
        /// turned off while the request is being processed. Other updates saved while the request
        /// is being processed can also cause ConflictException. When the request fails with ConflictException,
        /// nothing is saved. To lower the chance of replacing another caller's change, call GetIntelligenceConfiguration
        /// right before saving, and omit each setting that you do not mean to change. The service
        /// does not use clientToken to recognize a retry, so a retried request is processed again
        /// like a new one (see clientToken).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutIntelligenceConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutIntelligenceConfiguration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/PutIntelligenceConfiguration">REST API Reference for PutIntelligenceConfiguration Operation</seealso>
        Task<PutIntelligenceConfigurationResponse> PutIntelligenceConfigurationAsync(PutIntelligenceConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Searches Identity Center for users and groups in a domain. The domain must be configured
        /// with Identity Center. To grant access to a result, pass its principalId to CreateAccessGrant
        /// with a principalType of IDC_USER for a user or IDC_GROUP for a group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchPrincipals service method.</param>
        /// <returns>The response from the SearchPrincipals service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/SearchPrincipals">REST API Reference for SearchPrincipals Operation</seealso>
        SearchPrincipalsResponse SearchPrincipals(SearchPrincipalsRequest request);
#endif

        /// <summary>
        /// Searches Identity Center for users and groups in a domain. The domain must be configured
        /// with Identity Center. To grant access to a result, pass its principalId to CreateAccessGrant
        /// with a principalType of IDC_USER for a user or IDC_GROUP for a group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchPrincipals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchPrincipals service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/SearchPrincipals">REST API Reference for SearchPrincipals Operation</seealso>
        Task<SearchPrincipalsResponse> SearchPrincipalsAsync(SearchPrincipalsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a hosted run of an experiment. The service runs the dataset's cases against
        /// the given version of the experiment's target with an Amazon Bedrock AgentCore batch
        /// evaluation and scores them with the given evaluators. The run starts as RUNNING and
        /// ends as COMPLETED, or as DID_NOT_FINISH when it is stopped or fails. Use GetExperimentRun
        /// to check the run's progress. When the run has a rule, it gets a verdict when it ends.
        /// A target control starts a second, live control run alongside this one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartExperimentRun service method.</param>
        /// <returns>The response from the StartExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StartExperimentRun">REST API Reference for StartExperimentRun Operation</seealso>
        StartExperimentRunResponse StartExperimentRun(StartExperimentRunRequest request);
#endif

        /// <summary>
        /// Starts a hosted run of an experiment. The service runs the dataset's cases against
        /// the given version of the experiment's target with an Amazon Bedrock AgentCore batch
        /// evaluation and scores them with the given evaluators. The run starts as RUNNING and
        /// ends as COMPLETED, or as DID_NOT_FINISH when it is stopped or fails. Use GetExperimentRun
        /// to check the run's progress. When the run has a rule, it gets a verdict when it ends.
        /// A target control starts a second, live control run alongside this one.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartExperimentRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StartExperimentRun">REST API Reference for StartExperimentRun Operation</seealso>
        Task<StartExperimentRunResponse> StartExperimentRunAsync(StartExperimentRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a telemetry query within a session. Submits the provided query string for execution
        /// in the specified session. Use GetTelemetryQueryResults to poll for results and check
        /// query status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTelemetryQuery service method.</param>
        /// <returns>The response from the StartTelemetryQuery service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StartTelemetryQuery">REST API Reference for StartTelemetryQuery Operation</seealso>
        StartTelemetryQueryResponse StartTelemetryQuery(StartTelemetryQueryRequest request);
#endif

        /// <summary>
        /// Starts a telemetry query within a session. Submits the provided query string for execution
        /// in the specified session. Use GetTelemetryQueryResults to poll for results and check
        /// query status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTelemetryQuery service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTelemetryQuery service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StartTelemetryQuery">REST API Reference for StartTelemetryQuery Operation</seealso>
        Task<StartTelemetryQueryResponse> StartTelemetryQueryAsync(StartTelemetryQueryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a new telemetry query session. A session provides a logical grouping for one
        /// or more telemetry queries. The returned session ID is required when starting queries
        /// via StartTelemetryQuery.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTelemetryQuerySession service method.</param>
        /// <returns>The response from the StartTelemetryQuerySession service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StartTelemetryQuerySession">REST API Reference for StartTelemetryQuerySession Operation</seealso>
        StartTelemetryQuerySessionResponse StartTelemetryQuerySession(StartTelemetryQuerySessionRequest request);
#endif

        /// <summary>
        /// Starts a new telemetry query session. A session provides a logical grouping for one
        /// or more telemetry queries. The returned session ID is required when starting queries
        /// via StartTelemetryQuery.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTelemetryQuerySession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTelemetryQuerySession service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StartTelemetryQuerySession">REST API Reference for StartTelemetryQuerySession Operation</seealso>
        Task<StartTelemetryQuerySessionResponse> StartTelemetryQuerySessionAsync(StartTelemetryQuerySessionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Stops a run. Applies to runs reported from the caller's code and to hosted runs. The
        /// run ends as DID_NOT_FINISH with statusReason STOPPED; a hosted run is STOPPING until
        /// its batch evaluation has stopped. Stopping a run that is STOPPING or has ended returns
        /// its current state. Fails with a ConflictException (RUN_TERMINAL) while a CompleteExperimentRun
        /// call is finishing the run; retry CompleteExperimentRun instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopExperimentRun service method.</param>
        /// <returns>The response from the StopExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StopExperimentRun">REST API Reference for StopExperimentRun Operation</seealso>
        StopExperimentRunResponse StopExperimentRun(StopExperimentRunRequest request);
#endif

        /// <summary>
        /// Stops a run. Applies to runs reported from the caller's code and to hosted runs. The
        /// run ends as DID_NOT_FINISH with statusReason STOPPED; a hosted run is STOPPING until
        /// its batch evaluation has stopped. Stopping a run that is STOPPING or has ended returns
        /// its current state. Fails with a ConflictException (RUN_TERMINAL) while a CompleteExperimentRun
        /// call is finishing the run; retry CompleteExperimentRun instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopExperimentRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StopExperimentRun service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StopExperimentRun">REST API Reference for StopExperimentRun Operation</seealso>
        Task<StopExperimentRunResponse> StopExperimentRunAsync(StopExperimentRunRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Stops a running telemetry query.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTelemetryQuery service method.</param>
        /// <returns>The response from the StopTelemetryQuery service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StopTelemetryQuery">REST API Reference for StopTelemetryQuery Operation</seealso>
        StopTelemetryQueryResponse StopTelemetryQuery(StopTelemetryQueryRequest request);
#endif

        /// <summary>
        /// Stops a running telemetry query.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTelemetryQuery service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StopTelemetryQuery service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StopTelemetryQuery">REST API Reference for StopTelemetryQuery Operation</seealso>
        Task<StopTelemetryQueryResponse> StopTelemetryQueryAsync(StopTelemetryQueryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Stops a telemetry query session. Terminates the specified session. After a session
        /// is stopped it cannot be reused.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTelemetryQuerySession service method.</param>
        /// <returns>The response from the StopTelemetryQuerySession service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StopTelemetryQuerySession">REST API Reference for StopTelemetryQuerySession Operation</seealso>
        StopTelemetryQuerySessionResponse StopTelemetryQuerySession(StopTelemetryQuerySessionRequest request);
#endif

        /// <summary>
        /// Stops a telemetry query session. Terminates the specified session. After a session
        /// is stopped it cannot be reused.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTelemetryQuerySession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StopTelemetryQuerySession service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/StopTelemetryQuerySession">REST API Reference for StopTelemetryQuerySession Operation</seealso>
        Task<StopTelemetryQuerySessionResponse> StopTelemetryQuerySessionAsync(StopTelemetryQuerySessionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// This operation is in preview release for Amazon CloudWatch Omni and is subject to
        /// change. Sends feedback about the CloudWatch Omni observability experience. Describe
        /// what was helpful, wrong, or missing in the `text` member. The feedback is recorded
        /// against the calling account, which is taken from the caller's identity rather than
        /// from the request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SubmitFeedback service method.</param>
        /// <returns>The response from the SubmitFeedback service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/SubmitFeedback">REST API Reference for SubmitFeedback Operation</seealso>
        SubmitFeedbackResponse SubmitFeedback(SubmitFeedbackRequest request);
#endif

        /// <summary>
        /// This operation is in preview release for Amazon CloudWatch Omni and is subject to
        /// change. Sends feedback about the CloudWatch Omni observability experience. Describe
        /// what was helpful, wrong, or missing in the `text` member. The feedback is recorded
        /// against the calling account, which is taken from the caller's identity rather than
        /// from the request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SubmitFeedback service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SubmitFeedback service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/SubmitFeedback">REST API Reference for SubmitFeedback Operation</seealso>
        Task<SubmitFeedbackResponse> SubmitFeedbackAsync(SubmitFeedbackRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name or description of an access profile. Only the provided fields are
        /// changed; omitted fields are left unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessProfile service method.</param>
        /// <returns>The response from the UpdateAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateAccessProfile">REST API Reference for UpdateAccessProfile Operation</seealso>
        UpdateAccessProfileResponse UpdateAccessProfile(UpdateAccessProfileRequest request);
#endif

        /// <summary>
        /// Updates the name or description of an access profile. Only the provided fields are
        /// changed; omitted fields are left unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAccessProfile service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateAccessProfile">REST API Reference for UpdateAccessProfile Operation</seealso>
        Task<UpdateAccessProfileResponse> UpdateAccessProfileAsync(UpdateAccessProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing alert. Only non-null fields overwrite existing values.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAlert service method.</param>
        /// <returns>The response from the UpdateAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateAlert">REST API Reference for UpdateAlert Operation</seealso>
        UpdateAlertResponse UpdateAlert(UpdateAlertRequest request);
#endif

        /// <summary>
        /// Updates an existing alert. Only non-null fields overwrite existing values.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAlert service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAlert service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateAlert">REST API Reference for UpdateAlert Operation</seealso>
        Task<UpdateAlertResponse> UpdateAlertAsync(UpdateAlertRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a domain's name or identity provider configuration. Only the provided fields
        /// are changed; omitted fields are left unchanged. Renaming a domain also changes the
        /// endpoint URLs derived from its name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDomain service method.</param>
        /// <returns>The response from the UpdateDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateDomain">REST API Reference for UpdateDomain Operation</seealso>
        UpdateDomainResponse UpdateDomain(UpdateDomainRequest request);
#endif

        /// <summary>
        /// Updates a domain's name or identity provider configuration. Only the provided fields
        /// are changed; omitted fields are left unchanged. Renaming a domain also changes the
        /// endpoint URLs derived from its name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDomain service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateDomain service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateDomain">REST API Reference for UpdateDomain Operation</seealso>
        Task<UpdateDomainResponse> UpdateDomainAsync(UpdateDomainRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an organization domain's name or identity provider configuration. Call this
        /// operation in the Region where the domain was created. Only the provided fields are
        /// changed; omitted fields are left unchanged. Renaming a domain also changes the endpoint
        /// URLs derived from its name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDomainForOrganization service method.</param>
        /// <returns>The response from the UpdateDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateDomainForOrganization">REST API Reference for UpdateDomainForOrganization Operation</seealso>
        UpdateDomainForOrganizationResponse UpdateDomainForOrganization(UpdateDomainForOrganizationRequest request);
#endif

        /// <summary>
        /// Updates an organization domain's name or identity provider configuration. Call this
        /// operation in the Region where the domain was created. Only the provided fields are
        /// changed; omitted fields are left unchanged. Renaming a domain also changes the endpoint
        /// URLs derived from its name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDomainForOrganization service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateDomainForOrganization service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateDomainForOrganization">REST API Reference for UpdateDomainForOrganization Operation</seealso>
        Task<UpdateDomainForOrganizationResponse> UpdateDomainForOrganizationAsync(UpdateDomainForOrganizationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an experiment. Only the provided fields are changed; omitted fields are left
        /// unchanged. A request must set at least one of name, description, experimentConfig,
        /// or baselineRunId, and the target and type cannot be changed. Fails with a ConflictException
        /// if experimentConfig is changed while a run is RUNNING or STOPPING. Changes to the
        /// name, description, or baseline run are always allowed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateExperiment service method.</param>
        /// <returns>The response from the UpdateExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateExperiment">REST API Reference for UpdateExperiment Operation</seealso>
        UpdateExperimentResponse UpdateExperiment(UpdateExperimentRequest request);
#endif

        /// <summary>
        /// Updates an experiment. Only the provided fields are changed; omitted fields are left
        /// unchanged. A request must set at least one of name, description, experimentConfig,
        /// or baselineRunId, and the target and type cannot be changed. Fails with a ConflictException
        /// if experimentConfig is changed while a run is RUNNING or STOPPING. Changes to the
        /// name, description, or baseline run are always allowed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateExperiment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateExperiment service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateExperiment">REST API Reference for UpdateExperiment Operation</seealso>
        Task<UpdateExperimentResponse> UpdateExperimentAsync(UpdateExperimentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing integration, identified by its id, ARN, or name. Only the fields
        /// you provide are changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateIntegration service method.</param>
        /// <returns>The response from the UpdateIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateIntegration">REST API Reference for UpdateIntegration Operation</seealso>
        UpdateIntegrationResponse UpdateIntegration(UpdateIntegrationRequest request);
#endif

        /// <summary>
        /// Updates an existing integration, identified by its id, ARN, or name. Only the fields
        /// you provide are changed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateIntegration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateIntegration service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateIntegration">REST API Reference for UpdateIntegration Operation</seealso>
        Task<UpdateIntegrationResponse> UpdateIntegrationAsync(UpdateIntegrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Replaces a lookup table's content, its description, or both. Only the fields you provide
        /// are changed. Replacing the content replaces every row: there is no partial row update.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateLookup service method.</param>
        /// <returns>The response from the UpdateLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateLookup">REST API Reference for UpdateLookup Operation</seealso>
        UpdateLookupResponse UpdateLookup(UpdateLookupRequest request);
#endif

        /// <summary>
        /// Replaces a lookup table's content, its description, or both. Only the fields you provide
        /// are changed. Replacing the content replaces every row: there is no partial row update.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateLookup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateLookup service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateLookup">REST API Reference for UpdateLookup Operation</seealso>
        Task<UpdateLookupResponse> UpdateLookupAsync(UpdateLookupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing dashboard within a space. Only the provided fields are changed;
        /// omitted fields are left unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOmniDashboard service method.</param>
        /// <returns>The response from the UpdateOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateOmniDashboard">REST API Reference for UpdateOmniDashboard Operation</seealso>
        UpdateOmniDashboardResponse UpdateOmniDashboard(UpdateOmniDashboardRequest request);
#endif

        /// <summary>
        /// Updates an existing dashboard within a space. Only the provided fields are changed;
        /// omitted fields are left unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOmniDashboard service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateOmniDashboard service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateOmniDashboard">REST API Reference for UpdateOmniDashboard Operation</seealso>
        Task<UpdateOmniDashboardResponse> UpdateOmniDashboardAsync(UpdateOmniDashboardRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing SLO. Omitted members are left unchanged, and a member that is
        /// present replaces that block whole, so read the SLO, change it, and write it back.
        /// Changing the SLI starts a new revision, which restarts the window totals.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOmniSlo service method.</param>
        /// <returns>The response from the UpdateOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateOmniSlo">REST API Reference for UpdateOmniSlo Operation</seealso>
        UpdateOmniSloResponse UpdateOmniSlo(UpdateOmniSloRequest request);
#endif

        /// <summary>
        /// Updates an existing SLO. Omitted members are left unchanged, and a member that is
        /// present replaces that block whole, so read the SLO, change it, and write it back.
        /// Changing the SLI starts a new revision, which restarts the window totals.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOmniSlo service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateOmniSlo service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateOmniSlo">REST API Reference for UpdateOmniSlo Operation</seealso>
        Task<UpdateOmniSloResponse> UpdateOmniSloAsync(UpdateOmniSloRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a space. Only the provided fields are changed; omitted fields are left unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSpace service method.</param>
        /// <returns>The response from the UpdateSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateSpace">REST API Reference for UpdateSpace Operation</seealso>
        UpdateSpaceResponse UpdateSpace(UpdateSpaceRequest request);
#endif

        /// <summary>
        /// Updates a space. Only the provided fields are changed; omitted fields are left unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSpace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSpace service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ServiceQuotaExceededException">
        /// A service quota was exceeded.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateSpace">REST API Reference for UpdateSpace Operation</seealso>
        Task<UpdateSpaceResponse> UpdateSpaceAsync(UpdateSpaceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing view's definition and/or description. Only the fields you provide
        /// are changed. Managed views cannot be updated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateView service method.</param>
        /// <returns>The response from the UpdateView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateView">REST API Reference for UpdateView Operation</seealso>
        UpdateViewResponse UpdateView(UpdateViewRequest request);
#endif

        /// <summary>
        /// Updates an existing view's definition and/or description. Only the fields you provide
        /// are changed. Managed views cannot be updated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateView service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateView service method, as returned by CloudWatchOmni.</returns>
        /// <exception cref="Amazon.CloudWatchOmni.Model.AccessDeniedException">
        /// The caller is not authorized to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ConflictException">
        /// The operation could not be completed because of a conflict with the current state
        /// of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ResourceNotFoundException">
        /// The specified resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ThrottlingException">
        /// The request was throttled due to exceeding the allowed request rate.
        /// </exception>
        /// <exception cref="Amazon.CloudWatchOmni.Model.ValidationException">
        /// A parameter is specified incorrectly.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudwatchomni-2025-01-01/UpdateView">REST API Reference for UpdateView Operation</seealso>
        Task<UpdateViewResponse> UpdateViewAsync(UpdateViewRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonCloudWatchOmniConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonCloudWatchOmniConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonCloudWatchOmniConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonCloudWatchOmniConfig to create AmazonCloudWatchOmniClient");
            }

            return awsCredentials == null ?
                    new AmazonCloudWatchOmniClient(serviceClientConfig) :
                    new AmazonCloudWatchOmniClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
