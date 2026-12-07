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
using Amazon.AppMonetization.Model;

#pragma warning disable CS1570

namespace Amazon.AppMonetization
{
    /// <summary>
    /// <para>Interface for accessing AppMonetization</para>
    ///
    /// AWS App Monetization is a billing and entitlement service for applications that you
    /// build on AWS. You define pricing plans and usage metrics for an app, record usage
    /// as it occurs, and check whether a user is entitled to a feature. Your users subscribe,
    /// pay, and manage their billing through hosted pages that AWS App Monetization provides.
    /// The service also reports subscription, usage, revenue, and AWS infrastructure cost
    /// analytics for each app.
    /// </summary>
    public partial interface IAmazonAppMonetization : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IAppMonetizationPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Archives a metric, removing its definition from the app's draft configuration. The
        /// removal takes effect on the next call to PublishDraft. Already-recorded usage events
        /// and usage history are retained; archiving only stops the metric from aggregating further
        /// usage. Any plan quota or usage pack keyed to the metric is removed with it. If the
        /// metric was published, its metric ID and display name are permanently retired and cannot
        /// be reused.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchiveMetric service method.</param>
        /// <returns>The response from the ArchiveMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchiveMetric">REST API Reference for ArchiveMetric Operation</seealso>
        ArchiveMetricResponse ArchiveMetric(ArchiveMetricRequest request);
#endif

        /// <summary>
        /// Archives a metric, removing its definition from the app's draft configuration. The
        /// removal takes effect on the next call to PublishDraft. Already-recorded usage events
        /// and usage history are retained; archiving only stops the metric from aggregating further
        /// usage. Any plan quota or usage pack keyed to the metric is removed with it. If the
        /// metric was published, its metric ID and display name are permanently retired and cannot
        /// be reused.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchiveMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ArchiveMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchiveMetric">REST API Reference for ArchiveMetric Operation</seealso>
        Task<ArchiveMetricResponse> ArchiveMetricAsync(ArchiveMetricRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Archives a plan, removing it from the app's draft configuration so that it can no
        /// longer be subscribed to. The removal takes effect on the next call to PublishDraft.
        /// Existing subscriptions to the plan are unaffected, and the plan's display name is
        /// freed for reuse. The plan's included quotas are removed with it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchivePlan service method.</param>
        /// <returns>The response from the ArchivePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchivePlan">REST API Reference for ArchivePlan Operation</seealso>
        ArchivePlanResponse ArchivePlan(ArchivePlanRequest request);
#endif

        /// <summary>
        /// Archives a plan, removing it from the app's draft configuration so that it can no
        /// longer be subscribed to. The removal takes effect on the next call to PublishDraft.
        /// Existing subscriptions to the plan are unaffected, and the plan's display name is
        /// freed for reuse. The plan's included quotas are removed with it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchivePlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ArchivePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchivePlan">REST API Reference for ArchivePlan Operation</seealso>
        Task<ArchivePlanResponse> ArchivePlanAsync(ArchivePlanRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a user's subscription at the end of the current billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelSubscription service method.</param>
        /// <returns>The response from the CancelSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CancelSubscription">REST API Reference for CancelSubscription Operation</seealso>
        CancelSubscriptionResponse CancelSubscription(CancelSubscriptionRequest request);
#endif

        /// <summary>
        /// Cancels a user's subscription at the end of the current billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CancelSubscription">REST API Reference for CancelSubscription Operation</seealso>
        Task<CancelSubscriptionResponse> CancelSubscriptionAsync(CancelSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an app. AWS App Monetization assigns a unique app identifier. This operation
        /// is idempotent: a repeated request with the same clientToken returns the app created
        /// by the original request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateApp service method.</param>
        /// <returns>The response from the CreateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateApp">REST API Reference for CreateApp Operation</seealso>
        CreateAppResponse CreateApp(CreateAppRequest request);
#endif

        /// <summary>
        /// Creates an app. AWS App Monetization assigns a unique app identifier. This operation
        /// is idempotent: a repeated request with the same clientToken returns the app created
        /// by the original request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateApp">REST API Reference for CreateApp Operation</seealso>
        Task<CreateAppResponse> CreateAppAsync(CreateAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a hosted URL that an app owner uses to register payment and tax details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAppPaymentRegistration service method.</param>
        /// <returns>The response from the CreateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateAppPaymentRegistration">REST API Reference for CreateAppPaymentRegistration Operation</seealso>
        CreateAppPaymentRegistrationResponse CreateAppPaymentRegistration(CreateAppPaymentRegistrationRequest request);
#endif

        /// <summary>
        /// Creates a hosted URL that an app owner uses to register payment and tax details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAppPaymentRegistration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateAppPaymentRegistration">REST API Reference for CreateAppPaymentRegistration Operation</seealso>
        Task<CreateAppPaymentRegistrationResponse> CreateAppPaymentRegistrationAsync(CreateAppPaymentRegistrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Opens the AWS App Monetization hosted customer billing portal for a user. This operation
        /// returns the billing portal URL that your application redirects the user's browser
        /// to. No state is persisted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateBillingPortalSession service method.</param>
        /// <returns>The response from the CreateBillingPortalSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateBillingPortalSession">REST API Reference for CreateBillingPortalSession Operation</seealso>
        CreateBillingPortalSessionResponse CreateBillingPortalSession(CreateBillingPortalSessionRequest request);
#endif

        /// <summary>
        /// Opens the AWS App Monetization hosted customer billing portal for a user. This operation
        /// returns the billing portal URL that your application redirects the user's browser
        /// to. No state is persisted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateBillingPortalSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateBillingPortalSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateBillingPortalSession">REST API Reference for CreateBillingPortalSession Operation</seealso>
        Task<CreateBillingPortalSessionResponse> CreateBillingPortalSessionAsync(CreateBillingPortalSessionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a usage metric definition for an app. A metric beyond the Metrics per app
        /// quota is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateMetric service method.</param>
        /// <returns>The response from the CreateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateMetric">REST API Reference for CreateMetric Operation</seealso>
        CreateMetricResponse CreateMetric(CreateMetricRequest request);
#endif

        /// <summary>
        /// Creates a usage metric definition for an app. A metric beyond the Metrics per app
        /// quota is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateMetric">REST API Reference for CreateMetric Operation</seealso>
        Task<CreateMetricResponse> CreateMetricAsync(CreateMetricRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a checkout session for a one-time purchase of usage packs or add-ons against
        /// the user's current subscription, or against the app when the user has no subscription.
        /// A one-time purchase always requires payment, so the response returns a checkout URL
        /// and a checkout session identifier. To subscribe a user to a plan or change the user's
        /// plan, use CreateSubscriptionCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimeCheckoutSession service method.</param>
        /// <returns>The response from the CreateOneTimeCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimeCheckoutSession">REST API Reference for CreateOneTimeCheckoutSession Operation</seealso>
        CreateOneTimeCheckoutSessionResponse CreateOneTimeCheckoutSession(CreateOneTimeCheckoutSessionRequest request);
#endif

        /// <summary>
        /// Creates a checkout session for a one-time purchase of usage packs or add-ons against
        /// the user's current subscription, or against the app when the user has no subscription.
        /// A one-time purchase always requires payment, so the response returns a checkout URL
        /// and a checkout session identifier. To subscribe a user to a plan or change the user's
        /// plan, use CreateSubscriptionCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimeCheckoutSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOneTimeCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimeCheckoutSession">REST API Reference for CreateOneTimeCheckoutSession Operation</seealso>
        Task<CreateOneTimeCheckoutSessionResponse> CreateOneTimeCheckoutSessionAsync(CreateOneTimeCheckoutSessionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a one-time price for an app. The one-time price exists on the draft (DRAFT)
        /// offering until published.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimePrice service method.</param>
        /// <returns>The response from the CreateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimePrice">REST API Reference for CreateOneTimePrice Operation</seealso>
        CreateOneTimePriceResponse CreateOneTimePrice(CreateOneTimePriceRequest request);
#endif

        /// <summary>
        /// Creates a one-time price for an app. The one-time price exists on the draft (DRAFT)
        /// offering until published.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimePrice">REST API Reference for CreateOneTimePrice Operation</seealso>
        Task<CreateOneTimePriceResponse> CreateOneTimePriceAsync(CreateOneTimePriceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a pricing plan for an app. The plan's identifier is not supplied in the request;
        /// AWS App Monetization mints a server-generated planId and returns it on the created
        /// plan. The new plan exists on the draft (DRAFT) offering until it is published with
        /// PublishDraft.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePlan service method.</param>
        /// <returns>The response from the CreatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreatePlan">REST API Reference for CreatePlan Operation</seealso>
        CreatePlanResponse CreatePlan(CreatePlanRequest request);
#endif

        /// <summary>
        /// Creates a pricing plan for an app. The plan's identifier is not supplied in the request;
        /// AWS App Monetization mints a server-generated planId and returns it on the created
        /// plan. The new plan exists on the draft (DRAFT) offering until it is published with
        /// PublishDraft.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreatePlan">REST API Reference for CreatePlan Operation</seealso>
        Task<CreatePlanResponse> CreatePlanAsync(CreatePlanRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Subscribes a user to a plan or changes the user's current plan. The response returns
        /// exactly one outcome: payment is required (a checkout URL is returned), payment is
        /// not required (an effective date is returned), or, when no plan identifier is provided,
        /// plan selection is required (the hosted pricing page URL is returned). To make a one-time
        /// purchase of usage packs or add-ons, use CreateOneTimeCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSubscriptionCheckoutSession service method.</param>
        /// <returns>The response from the CreateSubscriptionCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateSubscriptionCheckoutSession">REST API Reference for CreateSubscriptionCheckoutSession Operation</seealso>
        CreateSubscriptionCheckoutSessionResponse CreateSubscriptionCheckoutSession(CreateSubscriptionCheckoutSessionRequest request);
#endif

        /// <summary>
        /// Subscribes a user to a plan or changes the user's current plan. The response returns
        /// exactly one outcome: payment is required (a checkout URL is returned), payment is
        /// not required (an effective date is returned), or, when no plan identifier is provided,
        /// plan selection is required (the hosted pricing page URL is returned). To make a one-time
        /// purchase of usage packs or add-ons, use CreateOneTimeCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSubscriptionCheckoutSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSubscriptionCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateSubscriptionCheckoutSession">REST API Reference for CreateSubscriptionCheckoutSession Operation</seealso>
        Task<CreateSubscriptionCheckoutSessionResponse> CreateSubscriptionCheckoutSessionAsync(CreateSubscriptionCheckoutSessionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an app. If the app's published offering still has plans or metrics, the request
        /// fails with a `ConflictException`. Deleting an app that no longer exists returns a
        /// `ResourceNotFoundException`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteApp service method.</param>
        /// <returns>The response from the DeleteApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteApp">REST API Reference for DeleteApp Operation</seealso>
        DeleteAppResponse DeleteApp(DeleteAppRequest request);
#endif

        /// <summary>
        /// Deletes an app. If the app's published offering still has plans or metrics, the request
        /// fails with a `ConflictException`. Deleting an app that no longer exists returns a
        /// `ResourceNotFoundException`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteApp">REST API Reference for DeleteApp Operation</seealso>
        Task<DeleteAppResponse> DeleteAppAsync(DeleteAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a one-time price from an app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOneTimePrice service method.</param>
        /// <returns>The response from the DeleteOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteOneTimePrice">REST API Reference for DeleteOneTimePrice Operation</seealso>
        DeleteOneTimePriceResponse DeleteOneTimePrice(DeleteOneTimePriceRequest request);
#endif

        /// <summary>
        /// Deletes a one-time price from an app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteOneTimePrice">REST API Reference for DeleteOneTimePrice Operation</seealso>
        Task<DeleteOneTimePriceResponse> DeleteOneTimePriceAsync(DeleteOneTimePriceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes a third-party cost. This operation is idempotent: removing a cost that is
        /// already absent still succeeds. A missing or unauthorized parent app returns a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteThirdPartyCost service method.</param>
        /// <returns>The response from the DeleteThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteThirdPartyCost">REST API Reference for DeleteThirdPartyCost Operation</seealso>
        DeleteThirdPartyCostResponse DeleteThirdPartyCost(DeleteThirdPartyCostRequest request);
#endif

        /// <summary>
        /// Removes a third-party cost. This operation is idempotent: removing a cost that is
        /// already absent still succeeds. A missing or unauthorized parent app returns a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteThirdPartyCost service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteThirdPartyCost">REST API Reference for DeleteThirdPartyCost Operation</seealso>
        Task<DeleteThirdPartyCostResponse> DeleteThirdPartyCostAsync(DeleteThirdPartyCostRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApp service method.</param>
        /// <returns>The response from the GetApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetApp">REST API Reference for GetApp Operation</seealso>
        GetAppResponse GetApp(GetAppRequest request);
#endif

        /// <summary>
        /// Returns the details of an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetApp">REST API Reference for GetApp Operation</seealso>
        Task<GetAppResponse> GetAppAsync(GetAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns infrastructure cost for an app, grouped by service (the default), user, or
        /// time. To use this operation, you must also have permission for ce:GetCostAndUsage
        /// on your primary billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppInfraCostSummary service method.</param>
        /// <returns>The response from the GetAppInfraCostSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppInfraCostSummary">REST API Reference for GetAppInfraCostSummary Operation</seealso>
        GetAppInfraCostSummaryResponse GetAppInfraCostSummary(GetAppInfraCostSummaryRequest request);
#endif

        /// <summary>
        /// Returns infrastructure cost for an app, grouped by service (the default), user, or
        /// time. To use this operation, you must also have permission for ce:GetCostAndUsage
        /// on your primary billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppInfraCostSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppInfraCostSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppInfraCostSummary">REST API Reference for GetAppInfraCostSummary Operation</seealso>
        Task<GetAppInfraCostSummaryResponse> GetAppInfraCostSummaryAsync(GetAppInfraCostSummaryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the current payment registration status and seller profile for an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppPaymentRegistration service method.</param>
        /// <returns>The response from the GetAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppPaymentRegistration">REST API Reference for GetAppPaymentRegistration Operation</seealso>
        GetAppPaymentRegistrationResponse GetAppPaymentRegistration(GetAppPaymentRegistrationRequest request);
#endif

        /// <summary>
        /// Returns the current payment registration status and seller profile for an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppPaymentRegistration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppPaymentRegistration">REST API Reference for GetAppPaymentRegistration Operation</seealso>
        Task<GetAppPaymentRegistrationResponse> GetAppPaymentRegistrationAsync(GetAppPaymentRegistrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns billed revenue for an app for a billing period, grouped by plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppRevenueSummary service method.</param>
        /// <returns>The response from the GetAppRevenueSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppRevenueSummary">REST API Reference for GetAppRevenueSummary Operation</seealso>
        GetAppRevenueSummaryResponse GetAppRevenueSummary(GetAppRevenueSummaryRequest request);
#endif

        /// <summary>
        /// Returns billed revenue for an app for a billing period, grouped by plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppRevenueSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppRevenueSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppRevenueSummary">REST API Reference for GetAppRevenueSummary Operation</seealso>
        Task<GetAppRevenueSummaryResponse> GetAppRevenueSummaryAsync(GetAppRevenueSummaryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns subscription counts for an app, grouped by status (the default) or by plan.
        /// The summary contains no subscriber personally identifiable information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppSubscriptionSummary service method.</param>
        /// <returns>The response from the GetAppSubscriptionSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppSubscriptionSummary">REST API Reference for GetAppSubscriptionSummary Operation</seealso>
        GetAppSubscriptionSummaryResponse GetAppSubscriptionSummary(GetAppSubscriptionSummaryRequest request);
#endif

        /// <summary>
        /// Returns subscription counts for an app, grouped by status (the default) or by plan.
        /// The summary contains no subscriber personally identifiable information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppSubscriptionSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppSubscriptionSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppSubscriptionSummary">REST API Reference for GetAppSubscriptionSummary Operation</seealso>
        Task<GetAppSubscriptionSummaryResponse> GetAppSubscriptionSummaryAsync(GetAppSubscriptionSummaryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns usage for an app, grouped by metric (the default), user, or time.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppUsageSummary service method.</param>
        /// <returns>The response from the GetAppUsageSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppUsageSummary">REST API Reference for GetAppUsageSummary Operation</seealso>
        GetAppUsageSummaryResponse GetAppUsageSummary(GetAppUsageSummaryRequest request);
#endif

        /// <summary>
        /// Returns usage for an app, grouped by metric (the default), user, or time.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppUsageSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppUsageSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppUsageSummary">REST API Reference for GetAppUsageSummary Operation</seealso>
        Task<GetAppUsageSummaryResponse> GetAppUsageSummaryAsync(GetAppUsageSummaryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns an entitlement decision for a user action, indicating whether the action is
        /// allowed and why. It takes the pending event's quantity and properties so the check
        /// sizes the decision per metric the way PutEvent counts the event: it applies each metric's
        /// filter to the properties, counts 1 for a COUNT metric, and reads the summed or maxed
        /// field value for a SUM or MAX metric. The decision is DENY when usage already reached
        /// the limit, or when folding this event in would push it past (a SUM or COUNT metric
        /// adds the increment to current usage, a MAX metric takes the larger of the two). Send
        /// the same eventType, quantity and properties you will send on the event: the check
        /// applies the rules PutEvent applies to that event. A SUM or MAX metric that reads a
        /// property rejects the check with a ValidationException when the property is missing
        /// or not a plain decimal, including when properties are omitted or sent as {}; a metric
        /// filter matches only properties that are present, so a filtered metric is skipped for
        /// an event with no properties, as PutEvent skips it. It is idempotent, and it may create
        /// the user's default-plan subscription on first use.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEntitlementDecision service method.</param>
        /// <returns>The response from the GetEntitlementDecision service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetEntitlementDecision">REST API Reference for GetEntitlementDecision Operation</seealso>
        GetEntitlementDecisionResponse GetEntitlementDecision(GetEntitlementDecisionRequest request);
#endif

        /// <summary>
        /// Returns an entitlement decision for a user action, indicating whether the action is
        /// allowed and why. It takes the pending event's quantity and properties so the check
        /// sizes the decision per metric the way PutEvent counts the event: it applies each metric's
        /// filter to the properties, counts 1 for a COUNT metric, and reads the summed or maxed
        /// field value for a SUM or MAX metric. The decision is DENY when usage already reached
        /// the limit, or when folding this event in would push it past (a SUM or COUNT metric
        /// adds the increment to current usage, a MAX metric takes the larger of the two). Send
        /// the same eventType, quantity and properties you will send on the event: the check
        /// applies the rules PutEvent applies to that event. A SUM or MAX metric that reads a
        /// property rejects the check with a ValidationException when the property is missing
        /// or not a plain decimal, including when properties are omitted or sent as {}; a metric
        /// filter matches only properties that are present, so a filtered metric is skipped for
        /// an event with no properties, as PutEvent skips it. It is idempotent, and it may create
        /// the user's default-plan subscription on first use.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEntitlementDecision service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEntitlementDecision service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetEntitlementDecision">REST API Reference for GetEntitlementDecision Operation</seealso>
        Task<GetEntitlementDecisionResponse> GetEntitlementDecisionAsync(GetEntitlementDecisionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetric service method.</param>
        /// <returns>The response from the GetMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetric">REST API Reference for GetMetric Operation</seealso>
        GetMetricResponse GetMetric(GetMetricRequest request);
#endif

        /// <summary>
        /// Returns the details of a metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetric">REST API Reference for GetMetric Operation</seealso>
        Task<GetMetricResponse> GetMetricAsync(GetMetricRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a user's raw per-metric usage over a caller-supplied window. Usage is aggregated
        /// by event time with each metric's aggregation function: summed or counted, or the largest
        /// value for a MAX metric, in the environment the scope selects (the live app or its
        /// sandbox). It returns usage only: it does not resolve the user's plan, apply quota,
        /// or attribute usage to a plan. Combine it with GetSubscriptionHistory to compute charges
        /// for each plan the user was on, or compare it against a plan's allowance to make an
        /// entitlement decision. Usage is read at hour resolution: startedAt is floored to its
        /// hour and endedAt is rounded up to the next hour boundary, so the window read can be
        /// wider than the requested one. Paginated over the app's metric set: one page of per-metric
        /// usage per call, continued with nextToken. The window is fixed across a pagination
        /// sequence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricUsage service method.</param>
        /// <returns>The response from the GetMetricUsage service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetricUsage">REST API Reference for GetMetricUsage Operation</seealso>
        GetMetricUsageResponse GetMetricUsage(GetMetricUsageRequest request);
#endif

        /// <summary>
        /// Returns a user's raw per-metric usage over a caller-supplied window. Usage is aggregated
        /// by event time with each metric's aggregation function: summed or counted, or the largest
        /// value for a MAX metric, in the environment the scope selects (the live app or its
        /// sandbox). It returns usage only: it does not resolve the user's plan, apply quota,
        /// or attribute usage to a plan. Combine it with GetSubscriptionHistory to compute charges
        /// for each plan the user was on, or compare it against a plan's allowance to make an
        /// entitlement decision. Usage is read at hour resolution: startedAt is floored to its
        /// hour and endedAt is rounded up to the next hour boundary, so the window read can be
        /// wider than the requested one. Paginated over the app's metric set: one page of per-metric
        /// usage per call, continued with nextToken. The window is fixed across a pagination
        /// sequence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricUsage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetricUsage service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetricUsage">REST API Reference for GetMetricUsage Operation</seealso>
        Task<GetMetricUsageResponse> GetMetricUsageAsync(GetMetricUsageRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOneTimePrice service method.</param>
        /// <returns>The response from the GetOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetOneTimePrice">REST API Reference for GetOneTimePrice Operation</seealso>
        GetOneTimePriceResponse GetOneTimePrice(GetOneTimePriceRequest request);
#endif

        /// <summary>
        /// Returns the details of a one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetOneTimePrice">REST API Reference for GetOneTimePrice Operation</seealso>
        Task<GetOneTimePriceResponse> GetOneTimePriceAsync(GetOneTimePriceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlan service method.</param>
        /// <returns>The response from the GetPlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlan">REST API Reference for GetPlan Operation</seealso>
        GetPlanResponse GetPlan(GetPlanRequest request);
#endif

        /// <summary>
        /// Returns the details of a plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlan">REST API Reference for GetPlan Operation</seealso>
        Task<GetPlanResponse> GetPlanAsync(GetPlanRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a recommended pricing model and plan set for an app, calculated from the billable
        /// actions, costs, customer types, alternatives and preferences in the request. Built
        /// to be called by an agent working with the developer: most inputs are estimates the
        /// agent gathers from the app's code and from the developer (who the users are, what
        /// an action saves them, what it costs to serve), and each optional member's documentation
        /// says what its absence means, so send only the inputs you have a basis for. Stateless:
        /// nothing is stored, no app is required, and repeating a request returns the same recommendation
        /// unless the service has been updated in between. Every response carries the rendered
        /// texts summary and details. Smallest call (MEDIUM confidence): {"segment":"CONSUMER","appType":"DAILY_WORKFLOW","actions":[{"unitCost":0.02,"typicalMonthlyUsage":30,"valuePerUse":0.40}]}.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlanRecommendation service method.</param>
        /// <returns>The response from the GetPlanRecommendation service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlanRecommendation">REST API Reference for GetPlanRecommendation Operation</seealso>
        GetPlanRecommendationResponse GetPlanRecommendation(GetPlanRecommendationRequest request);
#endif

        /// <summary>
        /// Returns a recommended pricing model and plan set for an app, calculated from the billable
        /// actions, costs, customer types, alternatives and preferences in the request. Built
        /// to be called by an agent working with the developer: most inputs are estimates the
        /// agent gathers from the app's code and from the developer (who the users are, what
        /// an action saves them, what it costs to serve), and each optional member's documentation
        /// says what its absence means, so send only the inputs you have a basis for. Stateless:
        /// nothing is stored, no app is required, and repeating a request returns the same recommendation
        /// unless the service has been updated in between. Every response carries the rendered
        /// texts summary and details. Smallest call (MEDIUM confidence): {"segment":"CONSUMER","appType":"DAILY_WORKFLOW","actions":[{"unitCost":0.02,"typicalMonthlyUsage":30,"valuePerUse":0.40}]}.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlanRecommendation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPlanRecommendation service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlanRecommendation">REST API Reference for GetPlanRecommendation Operation</seealso>
        Task<GetPlanRecommendationResponse> GetPlanRecommendationAsync(GetPlanRecommendationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a user's current subscription and any pending change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscription service method.</param>
        /// <returns>The response from the GetSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscription">REST API Reference for GetSubscription Operation</seealso>
        GetSubscriptionResponse GetSubscription(GetSubscriptionRequest request);
#endif

        /// <summary>
        /// Returns a user's current subscription and any pending change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscription">REST API Reference for GetSubscription Operation</seealso>
        Task<GetSubscriptionResponse> GetSubscriptionAsync(GetSubscriptionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the historical subscription records for a user. We recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscriptionHistory service method.</param>
        /// <returns>The response from the GetSubscriptionHistory service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscriptionHistory">REST API Reference for GetSubscriptionHistory Operation</seealso>
        GetSubscriptionHistoryResponse GetSubscriptionHistory(GetSubscriptionHistoryRequest request);
#endif

        /// <summary>
        /// Returns the historical subscription records for a user. We recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscriptionHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSubscriptionHistory service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscriptionHistory">REST API Reference for GetSubscriptionHistory Operation</seealso>
        Task<GetSubscriptionHistoryResponse> GetSubscriptionHistoryAsync(GetSubscriptionHistoryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a single third-party cost by its identifier. An unknown cost identifier returns
        /// a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetThirdPartyCost service method.</param>
        /// <returns>The response from the GetThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetThirdPartyCost">REST API Reference for GetThirdPartyCost Operation</seealso>
        GetThirdPartyCostResponse GetThirdPartyCost(GetThirdPartyCostRequest request);
#endif

        /// <summary>
        /// Returns a single third-party cost by its identifier. An unknown cost identifier returns
        /// a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetThirdPartyCost service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetThirdPartyCost">REST API Reference for GetThirdPartyCost Operation</seealso>
        Task<GetThirdPartyCostResponse> GetThirdPartyCostAsync(GetThirdPartyCostRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the apps owned by the caller. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApps service method.</param>
        /// <returns>The response from the ListApps service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListApps">REST API Reference for ListApps Operation</seealso>
        ListAppsResponse ListApps(ListAppsRequest request);
#endif

        /// <summary>
        /// Returns the apps owned by the caller. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApps service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListApps service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListApps">REST API Reference for ListApps Operation</seealso>
        Task<ListAppsResponse> ListAppsAsync(ListAppsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the metrics for an app. Returns a paginated list; we recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListMetrics service method.</param>
        /// <returns>The response from the ListMetrics service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListMetrics">REST API Reference for ListMetrics Operation</seealso>
        ListMetricsResponse ListMetrics(ListMetricsRequest request);
#endif

        /// <summary>
        /// Returns the metrics for an app. Returns a paginated list; we recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListMetrics service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListMetrics service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListMetrics">REST API Reference for ListMetrics Operation</seealso>
        Task<ListMetricsResponse> ListMetricsAsync(ListMetricsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the one-time prices for an app. Returns a paginated list; use the nextToken
        /// value to retrieve additional pages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOneTimePrices service method.</param>
        /// <returns>The response from the ListOneTimePrices service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListOneTimePrices">REST API Reference for ListOneTimePrices Operation</seealso>
        ListOneTimePricesResponse ListOneTimePrices(ListOneTimePricesRequest request);
#endif

        /// <summary>
        /// Lists the one-time prices for an app. Returns a paginated list; use the nextToken
        /// value to retrieve additional pages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOneTimePrices service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOneTimePrices service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListOneTimePrices">REST API Reference for ListOneTimePrices Operation</seealso>
        Task<ListOneTimePricesResponse> ListOneTimePricesAsync(ListOneTimePricesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the plans for an app. We recommend using pagination to ensure that the operation
        /// returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPlans service method.</param>
        /// <returns>The response from the ListPlans service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListPlans">REST API Reference for ListPlans Operation</seealso>
        ListPlansResponse ListPlans(ListPlansRequest request);
#endif

        /// <summary>
        /// Returns the plans for an app. We recommend using pagination to ensure that the operation
        /// returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPlans service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPlans service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListPlans">REST API Reference for ListPlans Operation</seealso>
        Task<ListPlansResponse> ListPlansAsync(ListPlansRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the subscriptions for an app. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSubscriptions service method.</param>
        /// <returns>The response from the ListSubscriptions service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListSubscriptions">REST API Reference for ListSubscriptions Operation</seealso>
        ListSubscriptionsResponse ListSubscriptions(ListSubscriptionsRequest request);
#endif

        /// <summary>
        /// Returns the subscriptions for an app. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSubscriptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSubscriptions service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListSubscriptions">REST API Reference for ListSubscriptions Operation</seealso>
        Task<ListSubscriptionsResponse> ListSubscriptionsAsync(ListSubscriptionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the third-party costs for an app. To calculate a total, sum the amount of
        /// the returned items; the costs are not prorated. Returns a paginated list; we recommend
        /// using pagination to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListThirdPartyCosts service method.</param>
        /// <returns>The response from the ListThirdPartyCosts service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListThirdPartyCosts">REST API Reference for ListThirdPartyCosts Operation</seealso>
        ListThirdPartyCostsResponse ListThirdPartyCosts(ListThirdPartyCostsRequest request);
#endif

        /// <summary>
        /// Returns the third-party costs for an app. To calculate a total, sum the amount of
        /// the returned items; the costs are not prorated. Returns a paginated list; we recommend
        /// using pagination to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListThirdPartyCosts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListThirdPartyCosts service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListThirdPartyCosts">REST API Reference for ListThirdPartyCosts Operation</seealso>
        Task<ListThirdPartyCostsResponse> ListThirdPartyCostsAsync(ListThirdPartyCostsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Publishes the app's current draft configuration to live in a single atomic operation.
        /// The published configuration includes all plans, metrics, capabilities, usage packs,
        /// add-ons, and free trials. A draft with more plans than the Published plans per app
        /// quota allows is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishDraft service method.</param>
        /// <returns>The response from the PublishDraft service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PublishDraft">REST API Reference for PublishDraft Operation</seealso>
        PublishDraftResponse PublishDraft(PublishDraftRequest request);
#endif

        /// <summary>
        /// Publishes the app's current draft configuration to live in a single atomic operation.
        /// The published configuration includes all plans, metrics, capabilities, usage packs,
        /// add-ons, and free trials. A draft with more plans than the Published plans per app
        /// quota allows is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishDraft service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PublishDraft service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PublishDraft">REST API Reference for PublishDraft Operation</seealso>
        Task<PublishDraftResponse> PublishDraftAsync(PublishDraftRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Records an AWS service usage event for cost attribution. The event is accepted and
        /// processed asynchronously.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAwsServiceEvent service method.</param>
        /// <returns>The response from the PutAwsServiceEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutAwsServiceEvent">REST API Reference for PutAwsServiceEvent Operation</seealso>
        PutAwsServiceEventResponse PutAwsServiceEvent(PutAwsServiceEventRequest request);
#endif

        /// <summary>
        /// Records an AWS service usage event for cost attribution. The event is accepted and
        /// processed asynchronously.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAwsServiceEvent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAwsServiceEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutAwsServiceEvent">REST API Reference for PutAwsServiceEvent Operation</seealso>
        Task<PutAwsServiceEventResponse> PutAwsServiceEventAsync(PutAwsServiceEventRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds charges that you compute to the end user's next subscription invoice. The charges
        /// go to the billing period of the user's current subscription that contains the current
        /// time. You don't specify a period. Each charge has a `chargeId` that you choose. If
        /// you submit a `chargeId` again in the same billing period, the existing charge is replaced
        /// instead of added again. A `chargeId` belongs to the first billing period that accepts
        /// it, so use a value that is unique for this user across all billing periods, such as
        /// a UUID or your own invoice line ID. The request succeeds or fails as a whole: either
        /// every charge is accepted or none is. A successful response means that every charge
        /// was accepted. If you submit a `chargeId` after its billing period has ended, the request
        /// fails with a `ConflictException`. The charge is already recorded. Don't submit it
        /// again under a new `chargeId`, because that bills it twice. A billing period holds
        /// at most 100 `chargeId` values for each user. If a request would exceed 100, it fails
        /// with a `ServiceQuotaExceededException`. Submitting a `chargeId` that is already in
        /// the period doesn't count toward the limit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutCustomCharges service method.</param>
        /// <returns>The response from the PutCustomCharges service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutCustomCharges">REST API Reference for PutCustomCharges Operation</seealso>
        PutCustomChargesResponse PutCustomCharges(PutCustomChargesRequest request);
#endif

        /// <summary>
        /// Adds charges that you compute to the end user's next subscription invoice. The charges
        /// go to the billing period of the user's current subscription that contains the current
        /// time. You don't specify a period. Each charge has a `chargeId` that you choose. If
        /// you submit a `chargeId` again in the same billing period, the existing charge is replaced
        /// instead of added again. A `chargeId` belongs to the first billing period that accepts
        /// it, so use a value that is unique for this user across all billing periods, such as
        /// a UUID or your own invoice line ID. The request succeeds or fails as a whole: either
        /// every charge is accepted or none is. A successful response means that every charge
        /// was accepted. If you submit a `chargeId` after its billing period has ended, the request
        /// fails with a `ConflictException`. The charge is already recorded. Don't submit it
        /// again under a new `chargeId`, because that bills it twice. A billing period holds
        /// at most 100 `chargeId` values for each user. If a request would exceed 100, it fails
        /// with a `ServiceQuotaExceededException`. Submitting a `chargeId` that is already in
        /// the period doesn't count toward the limit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutCustomCharges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutCustomCharges service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutCustomCharges">REST API Reference for PutCustomCharges Operation</seealso>
        Task<PutCustomChargesResponse> PutCustomChargesAsync(PutCustomChargesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Records a usage event for a user of an app. Usage events are the raw input that metrics
        /// aggregate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvent service method.</param>
        /// <returns>The response from the PutEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutEvent">REST API Reference for PutEvent Operation</seealso>
        PutEventResponse PutEvent(PutEventRequest request);
#endif

        /// <summary>
        /// Records a usage event for a user of an app. Usage events are the raw input that metrics
        /// aggregate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutEvent">REST API Reference for PutEvent Operation</seealso>
        Task<PutEventResponse> PutEventAsync(PutEventRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or updates a seller-declared third-party (non-AWS) monthly cost for an app. Omit
        /// the cost identifier to create a new cost, or supply an existing cost identifier to
        /// update it in place. The amount is a flat monthly value, and currency defaults to USD
        /// when omitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutThirdPartyCost service method.</param>
        /// <returns>The response from the PutThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutThirdPartyCost">REST API Reference for PutThirdPartyCost Operation</seealso>
        PutThirdPartyCostResponse PutThirdPartyCost(PutThirdPartyCostRequest request);
#endif

        /// <summary>
        /// Adds or updates a seller-declared third-party (non-AWS) monthly cost for an app. Omit
        /// the cost identifier to create a new cost, or supply an existing cost identifier to
        /// update it in place. The amount is a flat monthly value, and currency defaults to USD
        /// when omitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutThirdPartyCost service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutThirdPartyCost">REST API Reference for PutThirdPartyCost Operation</seealso>
        Task<PutThirdPartyCostResponse> PutThirdPartyCostAsync(PutThirdPartyCostRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or overwrites tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes tags from an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateApp service method.</param>
        /// <returns>The response from the UpdateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateApp">REST API Reference for UpdateApp Operation</seealso>
        UpdateAppResponse UpdateApp(UpdateAppRequest request);
#endif

        /// <summary>
        /// Updates an existing app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateApp">REST API Reference for UpdateApp Operation</seealso>
        Task<UpdateAppResponse> UpdateAppAsync(UpdateAppRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the payment and tax details on an app's payment registration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAppPaymentRegistration service method.</param>
        /// <returns>The response from the UpdateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateAppPaymentRegistration">REST API Reference for UpdateAppPaymentRegistration Operation</seealso>
        UpdateAppPaymentRegistrationResponse UpdateAppPaymentRegistration(UpdateAppPaymentRegistrationRequest request);
#endif

        /// <summary>
        /// Updates the payment and tax details on an app's payment registration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAppPaymentRegistration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateAppPaymentRegistration">REST API Reference for UpdateAppPaymentRegistration Operation</seealso>
        Task<UpdateAppPaymentRegistrationResponse> UpdateAppPaymentRegistrationAsync(UpdateAppPaymentRegistrationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing metric. Only a draft metric, one that has never been published,
        /// can be modified. After a metric is published, every field is frozen and any update
        /// is rejected with a ConflictException. To change a published metric, archive it and
        /// create a new metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateMetric service method.</param>
        /// <returns>The response from the UpdateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateMetric">REST API Reference for UpdateMetric Operation</seealso>
        UpdateMetricResponse UpdateMetric(UpdateMetricRequest request);
#endif

        /// <summary>
        /// Updates an existing metric. Only a draft metric, one that has never been published,
        /// can be modified. After a metric is published, every field is frozen and any update
        /// is rejected with a ConflictException. To change a published metric, archive it and
        /// create a new metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateMetric">REST API Reference for UpdateMetric Operation</seealso>
        Task<UpdateMetricResponse> UpdateMetricAsync(UpdateMetricRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the definition of a one-time price. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOneTimePrice service method.</param>
        /// <returns>The response from the UpdateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateOneTimePrice">REST API Reference for UpdateOneTimePrice Operation</seealso>
        UpdateOneTimePriceResponse UpdateOneTimePrice(UpdateOneTimePriceRequest request);
#endif

        /// <summary>
        /// Updates the definition of a one-time price. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateOneTimePrice">REST API Reference for UpdateOneTimePrice Operation</seealso>
        Task<UpdateOneTimePriceResponse> UpdateOneTimePriceAsync(UpdateOneTimePriceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing plan. Only a draft plan, one that has never been published, can
        /// be modified. After a plan is published, all of its fields are frozen and any update
        /// is rejected with a ConflictException. To change the terms of a published plan, archive
        /// it and create a new plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePlan service method.</param>
        /// <returns>The response from the UpdatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdatePlan">REST API Reference for UpdatePlan Operation</seealso>
        UpdatePlanResponse UpdatePlan(UpdatePlanRequest request);
#endif

        /// <summary>
        /// Updates an existing plan. Only a draft plan, one that has never been published, can
        /// be modified. After a plan is published, all of its fields are frozen and any update
        /// is rejected with a ConflictException. To change the terms of a published plan, archive
        /// it and create a new plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdatePlan">REST API Reference for UpdatePlan Operation</seealso>
        Task<UpdatePlanResponse> UpdatePlanAsync(UpdatePlanRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonAppMonetizationConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonAppMonetizationConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonAppMonetizationConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonAppMonetizationConfig to create AmazonAppMonetizationClient");
            }

            return awsCredentials == null ?
                    new AmazonAppMonetizationClient(serviceClientConfig) :
                    new AmazonAppMonetizationClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
