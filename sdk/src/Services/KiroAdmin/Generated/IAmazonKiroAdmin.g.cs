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
using Amazon.KiroAdmin.Model;

#pragma warning disable CS1570

namespace Amazon.KiroAdmin
{
    /// <summary>
    /// <para>Interface for accessing KiroAdmin</para>
    ///
    /// Use the Kiro Admin API to manage Kiro subscriptions and credit pools for the users
    /// and groups in your organization. With the Kiro Admin API, you can: - Create, update,
    /// delete, and list your Kiro profiles, and find the identifiers you need for other calls,
    /// such as the profile ARN and the credit pool ARN. - Subscribe users and groups to a
    /// Kiro subscription tier, change their tier, unsubscribe them, and list who is subscribed.
    /// - Add users and groups to a credit pool and list its members, and set and list credit
    /// usage limits for the pool, a group, or a user. - Look up the users and groups in the
    /// external identity provider connected to your Kiro profile. - Check whether your account
    /// can use a prepaid or postpaid credit pool, and list your credit purchases. Users and
    /// groups must already exist in IAM Identity Center or in your external identity provider.
    /// To manage users and groups in IAM Identity Center, use the Identity Store API. For
    /// more information, see [Subscription management](https://kiro.dev/docs/enterprise/subscription-management/)
    /// in the Kiro documentation.
    /// </summary>
    public partial interface IAmazonKiroAdmin : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IKiroAdminPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Returns details for up to 50 groups in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeGroups service method.</param>
        /// <returns>The response from the BatchDescribeGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeGroups">REST API Reference for BatchDescribeGroups Operation</seealso>
        BatchDescribeGroupsResponse BatchDescribeGroups(BatchDescribeGroupsRequest request);
#endif

        /// <summary>
        /// Returns details for up to 50 groups in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchDescribeGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeGroups">REST API Reference for BatchDescribeGroups Operation</seealso>
        Task<BatchDescribeGroupsResponse> BatchDescribeGroupsAsync(BatchDescribeGroupsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns details for up to 50 users in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeUsers service method.</param>
        /// <returns>The response from the BatchDescribeUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeUsers">REST API Reference for BatchDescribeUsers Operation</seealso>
        BatchDescribeUsersResponse BatchDescribeUsers(BatchDescribeUsersRequest request);
#endif

        /// <summary>
        /// Returns details for up to 50 users in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeUsers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchDescribeUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeUsers">REST API Reference for BatchDescribeUsers Operation</seealso>
        Task<BatchDescribeUsersResponse> BatchDescribeUsersAsync(BatchDescribeUsersRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Subscribes a user or group to a Kiro subscription tier, or adds a user or group to
        /// your account's credit pool. To subscribe a user or group, set `subscriptionType` to
        /// a Kiro tier. To add a user or group to the credit pool, set `subscriptionType` to
        /// `CREDIT_POOL`. To create the credit pool, set `assignmentType` to `CREATE_POOL` and
        /// `subscriptionType` to `CREDIT_POOL`, and omit `principalId` and `principalType`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssignment service method.</param>
        /// <returns>The response from the CreateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateAssignment">REST API Reference for CreateAssignment Operation</seealso>
        CreateAssignmentResponse CreateAssignment(CreateAssignmentRequest request);
#endif

        /// <summary>
        /// Subscribes a user or group to a Kiro subscription tier, or adds a user or group to
        /// your account's credit pool. To subscribe a user or group, set `subscriptionType` to
        /// a Kiro tier. To add a user or group to the credit pool, set `subscriptionType` to
        /// `CREDIT_POOL`. To create the credit pool, set `assignmentType` to `CREATE_POOL` and
        /// `subscriptionType` to `CREDIT_POOL`, and omit `principalId` and `principalType`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssignment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateAssignment">REST API Reference for CreateAssignment Operation</seealso>
        Task<CreateAssignmentResponse> CreateAssignmentAsync(CreateAssignmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a Kiro profile, which you can then use to give the users and groups of an
        /// identity source access to Kiro. Creation is asynchronous: the profile status is `CREATING`
        /// until it is `ACTIVE` or `CREATE_FAILED`. An account can have one profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfile service method.</param>
        /// <returns>The response from the CreateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateProfile">REST API Reference for CreateProfile Operation</seealso>
        CreateProfileResponse CreateProfile(CreateProfileRequest request);
#endif

        /// <summary>
        /// Creates a Kiro profile, which you can then use to give the users and groups of an
        /// identity source access to Kiro. Creation is asynchronous: the profile status is `CREATING`
        /// until it is `ACTIVE` or `CREATE_FAILED`. An account can have one profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateProfile">REST API Reference for CreateProfile Operation</seealso>
        Task<CreateProfileResponse> CreateProfileAsync(CreateProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Unsubscribes a user or group from Kiro, or removes them from the credit pool when
        /// `subscriptionType` is `CREDIT_POOL`. Use `deletionMode` to choose whether access ends
        /// now or at the end of the billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssignment service method.</param>
        /// <returns>The response from the DeleteAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteAssignment">REST API Reference for DeleteAssignment Operation</seealso>
        DeleteAssignmentResponse DeleteAssignment(DeleteAssignmentRequest request);
#endif

        /// <summary>
        /// Unsubscribes a user or group from Kiro, or removes them from the credit pool when
        /// `subscriptionType` is `CREDIT_POOL`. Use `deletionMode` to choose whether access ends
        /// now or at the end of the billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssignment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteAssignment">REST API Reference for DeleteAssignment Operation</seealso>
        Task<DeleteAssignmentResponse> DeleteAssignmentAsync(DeleteAssignmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a Kiro profile, its subscriptions and credit pool, and, for a profile that
        /// uses IAM Identity Center, the application that Kiro created for it. Deletion is asynchronous:
        /// the profile status is `DELETING` until the profile is removed or `DELETE_FAILED`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfile service method.</param>
        /// <returns>The response from the DeleteProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteProfile">REST API Reference for DeleteProfile Operation</seealso>
        DeleteProfileResponse DeleteProfile(DeleteProfileRequest request);
#endif

        /// <summary>
        /// Deletes a Kiro profile, its subscriptions and credit pool, and, for a profile that
        /// uses IAM Identity Center, the application that Kiro created for it. Deletion is asynchronous:
        /// the profile status is `DELETING` until the profile is removed or `DELETE_FAILED`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteProfile">REST API Reference for DeleteProfile Operation</seealso>
        Task<DeleteProfileResponse> DeleteProfileAsync(DeleteProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns whether your account uses, or would use, a prepaid or postpaid credit pool.
        /// Also returns whether another account pays for your account (for example, a member
        /// account in consolidated billing), whether credit pooling is available for your account's
        /// seller of record, and whether your account can add individual Kiro subscriptions.
        /// The result always applies to the account that makes the request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPaymentModelEligibility service method.</param>
        /// <returns>The response from the GetPaymentModelEligibility service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/GetPaymentModelEligibility">REST API Reference for GetPaymentModelEligibility Operation</seealso>
        GetPaymentModelEligibilityResponse GetPaymentModelEligibility(GetPaymentModelEligibilityRequest request);
#endif

        /// <summary>
        /// Returns whether your account uses, or would use, a prepaid or postpaid credit pool.
        /// Also returns whether another account pays for your account (for example, a member
        /// account in consolidated billing), whether credit pooling is available for your account's
        /// seller of record, and whether your account can add individual Kiro subscriptions.
        /// The result always applies to the account that makes the request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPaymentModelEligibility service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPaymentModelEligibility service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/GetPaymentModelEligibility">REST API Reference for GetPaymentModelEligibility Operation</seealso>
        Task<GetPaymentModelEligibilityResponse> GetPaymentModelEligibilityAsync(GetPaymentModelEligibilityRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the users and groups subscribed to a Kiro tier, or the users and groups in your
        /// account's credit pool. Set `assignmentCategory` to `SUBSCRIPTION` to list subscribed
        /// users and groups across all Kiro tiers. Set it to `CREDIT_POOL` to list the users
        /// and groups in the credit pool. The results are the assignments you created with CreateAssignment.
        /// A group is listed once, not expanded into its members.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssignments service method.</param>
        /// <returns>The response from the ListAssignments service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListAssignments">REST API Reference for ListAssignments Operation</seealso>
        ListAssignmentsResponse ListAssignments(ListAssignmentsRequest request);
#endif

        /// <summary>
        /// Lists the users and groups subscribed to a Kiro tier, or the users and groups in your
        /// account's credit pool. Set `assignmentCategory` to `SUBSCRIPTION` to list subscribed
        /// users and groups across all Kiro tiers. Set it to `CREDIT_POOL` to list the users
        /// and groups in the credit pool. The results are the assignments you created with CreateAssignment.
        /// A group is listed once, not expanded into its members.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssignments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssignments service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListAssignments">REST API Reference for ListAssignments Operation</seealso>
        Task<ListAssignmentsResponse> ListAssignmentsAsync(ListAssignmentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the credit purchases for the credit pool.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCreditPurchases service method.</param>
        /// <returns>The response from the ListCreditPurchases service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListCreditPurchases">REST API Reference for ListCreditPurchases Operation</seealso>
        ListCreditPurchasesResponse ListCreditPurchases(ListCreditPurchasesRequest request);
#endif

        /// <summary>
        /// Lists the credit purchases for the credit pool.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCreditPurchases service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCreditPurchases service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListCreditPurchases">REST API Reference for ListCreditPurchases Operation</seealso>
        Task<ListCreditPurchasesResponse> ListCreditPurchasesAsync(ListCreditPurchasesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the groups in the external identity provider connected to your Kiro profile.
        /// Pass the ARN of your credit pool instead of the profile ARN to list only the groups
        /// in the credit pool. For profiles that use IAM Identity Center, use the Identity Store
        /// ListGroups operation instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGroups service method.</param>
        /// <returns>The response from the ListGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListGroups">REST API Reference for ListGroups Operation</seealso>
        ListGroupsResponse ListGroups(ListGroupsRequest request);
#endif

        /// <summary>
        /// Lists the groups in the external identity provider connected to your Kiro profile.
        /// Pass the ARN of your credit pool instead of the profile ARN to list only the groups
        /// in the credit pool. For profiles that use IAM Identity Center, use the Identity Store
        /// ListGroups operation instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListGroups">REST API Reference for ListGroups Operation</seealso>
        Task<ListGroupsResponse> ListGroupsAsync(ListGroupsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists one or more Kiro profiles that you have created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfiles service method.</param>
        /// <returns>The response from the ListProfiles service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListProfiles">REST API Reference for ListProfiles Operation</seealso>
        ListProfilesResponse ListProfiles(ListProfilesRequest request);
#endif

        /// <summary>
        /// Lists one or more Kiro profiles that you have created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfiles service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProfiles service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListProfiles">REST API Reference for ListProfiles Operation</seealso>
        Task<ListProfilesResponse> ListProfilesAsync(ListProfilesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the credit usage limits set for the credit pool, its groups, and its users.
        /// Each limit is the one currently in effect for its scope.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsageLimits service method.</param>
        /// <returns>The response from the ListUsageLimits service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsageLimits">REST API Reference for ListUsageLimits Operation</seealso>
        ListUsageLimitsResponse ListUsageLimits(ListUsageLimitsRequest request);
#endif

        /// <summary>
        /// Lists the credit usage limits set for the credit pool, its groups, and its users.
        /// Each limit is the one currently in effect for its scope.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsageLimits service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListUsageLimits service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsageLimits">REST API Reference for ListUsageLimits Operation</seealso>
        Task<ListUsageLimitsResponse> ListUsageLimitsAsync(ListUsageLimitsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the users in the external identity provider connected to your Kiro profile.
        /// For profiles that use IAM Identity Center, use the Identity Store ListUsers operation
        /// instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsers service method.</param>
        /// <returns>The response from the ListUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsers">REST API Reference for ListUsers Operation</seealso>
        ListUsersResponse ListUsers(ListUsersRequest request);
#endif

        /// <summary>
        /// Lists the users in the external identity provider connected to your Kiro profile.
        /// For profiles that use IAM Identity Center, use the Identity Store ListUsers operation
        /// instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsers">REST API Reference for ListUsers Operation</seealso>
        Task<ListUsersResponse> ListUsersAsync(ListUsersRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Sets or removes a credit usage limit for the credit pool, a group, or a user.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SetUsageLimit service method.</param>
        /// <returns>The response from the SetUsageLimit service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/SetUsageLimit">REST API Reference for SetUsageLimit Operation</seealso>
        SetUsageLimitResponse SetUsageLimit(SetUsageLimitRequest request);
#endif

        /// <summary>
        /// Sets or removes a credit usage limit for the credit pool, a group, or a user.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SetUsageLimit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SetUsageLimit service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/SetUsageLimit">REST API Reference for SetUsageLimit Operation</seealso>
        Task<SetUsageLimitResponse> SetUsageLimitAsync(SetUsageLimitRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Changes the Kiro subscription tier of a user or group that already has a Kiro subscription.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssignment service method.</param>
        /// <returns>The response from the UpdateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateAssignment">REST API Reference for UpdateAssignment Operation</seealso>
        UpdateAssignmentResponse UpdateAssignment(UpdateAssignmentRequest request);
#endif

        /// <summary>
        /// Changes the Kiro subscription tier of a user or group that already has a Kiro subscription.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssignment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateAssignment">REST API Reference for UpdateAssignment Operation</seealso>
        Task<UpdateAssignmentResponse> UpdateAssignmentAsync(UpdateAssignmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name, description, code reference configuration, or encryption key of
        /// a Kiro profile. The update is asynchronous: the profile status is `UPDATING` until
        /// the update finishes, and then `ACTIVE`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfile service method.</param>
        /// <returns>The response from the UpdateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateProfile">REST API Reference for UpdateProfile Operation</seealso>
        UpdateProfileResponse UpdateProfile(UpdateProfileRequest request);
#endif

        /// <summary>
        /// Updates the name, description, code reference configuration, or encryption key of
        /// a Kiro profile. The update is asynchronous: the profile status is `UPDATING` until
        /// the update finishes, and then `ACTIVE`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateProfile">REST API Reference for UpdateProfile Operation</seealso>
        Task<UpdateProfileResponse> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonKiroAdminConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonKiroAdminConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonKiroAdminConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonKiroAdminConfig to create AmazonKiroAdminClient");
            }

            return awsCredentials == null ?
                    new AmazonKiroAdminClient(serviceClientConfig) :
                    new AmazonKiroAdminClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
