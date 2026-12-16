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
using Amazon.CODA.Model;

#pragma warning disable CS1570

namespace Amazon.CODA
{
    /// <summary>
    /// <para>Interface for accessing CODA</para>
    ///
    /// Amazon Web Services IAM CODA lets a service provider obtain scoped access to a customer's
    /// Amazon Web Services accounts with the customer's approval. A service provider uses
    /// this API to define capabilities (permission templates, or entitlements that provision
    /// no IAM role), bundle them into packages, and offer a package as a delegation to a
    /// customer account, or to an organization or organizational units (OUs) in Organizations.
    /// The customer uses the same API to accept or reject the delegation. After acceptance,
    /// IAM CODA creates a capability grant for each capability in the package in each account
    /// that the delegation covers (a linked account), and associates the grants with an access
    /// group. An operator is a principal that the access group's resource policy allows to
    /// use the grants. To use a grant, an operator calls the IssueGrantContext operation
    /// of IAM CODA Access and presents the returned grant context to the STS AssumeRole operation.
    /// IAM CODA does not issue credentials.
    /// </summary>
    public partial interface IAmazonCODA : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        ICODAPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>ACCEPTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// You must have permission to create and view CloudFormation stacks and stack sets and
        /// to create the IAM CODA service-linked role in the target account. For an organization
        /// or OU target, you must call from the organization's management account and have permission
        /// to view the organization, list the accounts in each OU, and activate trusted access
        /// for CloudFormation StackSets, which this operation activates if it is not active.
        /// If provisioning cannot start, the operation fails with <c>ValidationException</c>
        /// or <c>ConflictException</c>. If acceptance would exceed the service provider's quota
        /// for active delegations, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// In all cases, the delegation remains <c>REQUESTED</c>.
        /// </para>
        ///  
        /// <para>
        /// After acceptance, IAM CODA creates a capability grant for each capability in the delegated
        /// package in each account that the delegation covers, and associates the grants with
        /// the delegation's default access group.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegation service method.</param>
        /// <returns>The response from the AcceptDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegation">REST API Reference for AcceptDelegation Operation</seealso>
        AcceptDelegationResponse AcceptDelegation(AcceptDelegationRequest request);
#endif

        /// <summary>
        /// Accepts a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>ACCEPTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// You must have permission to create and view CloudFormation stacks and stack sets and
        /// to create the IAM CODA service-linked role in the target account. For an organization
        /// or OU target, you must call from the organization's management account and have permission
        /// to view the organization, list the accounts in each OU, and activate trusted access
        /// for CloudFormation StackSets, which this operation activates if it is not active.
        /// If provisioning cannot start, the operation fails with <c>ValidationException</c>
        /// or <c>ConflictException</c>. If acceptance would exceed the service provider's quota
        /// for active delegations, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// In all cases, the delegation remains <c>REQUESTED</c>.
        /// </para>
        ///  
        /// <para>
        /// After acceptance, IAM CODA creates a capability grant for each capability in the delegated
        /// package in each account that the delegation covers, and associates the grants with
        /// the delegation's default access group.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegation">REST API Reference for AcceptDelegation Operation</seealso>
        Task<AcceptDelegationResponse> AcceptDelegationAsync(AcceptDelegationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Accepts a pending renewal and changes the delegation's expiration to its <c>ProposedExpiresAt</c>
        /// value. Only the customer that the delegation targets can call this operation, and
        /// only while the delegation is <c>ACCEPTED</c>, has not expired, and has a pending renewal.
        /// Otherwise, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegationRenewal service method.</param>
        /// <returns>The response from the AcceptDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegationRenewal">REST API Reference for AcceptDelegationRenewal Operation</seealso>
        AcceptDelegationRenewalResponse AcceptDelegationRenewal(AcceptDelegationRenewalRequest request);
#endif

        /// <summary>
        /// Accepts a pending renewal and changes the delegation's expiration to its <c>ProposedExpiresAt</c>
        /// value. Only the customer that the delegation targets can call this operation, and
        /// only while the delegation is <c>ACCEPTED</c>, has not expired, and has a pending renewal.
        /// Otherwise, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegationRenewal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegationRenewal">REST API Reference for AcceptDelegationRenewal Operation</seealso>
        Task<AcceptDelegationRenewalResponse> AcceptDelegationRenewalAsync(AcceptDelegationRenewalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Associates a capability grant with an access group. The capability grant must be <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCapabilityGrant service method.</param>
        /// <returns>The response from the AssociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AssociateCapabilityGrant">REST API Reference for AssociateCapabilityGrant Operation</seealso>
        AssociateCapabilityGrantResponse AssociateCapabilityGrant(AssociateCapabilityGrantRequest request);
#endif

        /// <summary>
        /// Associates a capability grant with an access group. The capability grant must be <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCapabilityGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AssociateCapabilityGrant">REST API Reference for AssociateCapabilityGrant Operation</seealso>
        Task<AssociateCapabilityGrantResponse> AssociateCapabilityGrantAsync(AssociateCapabilityGrantRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a delegation that you offered. Only the service provider that created the
        /// delegation can call this operation, and only while the delegation is <c>REQUESTED</c>.
        /// If the delegation is already <c>CANCELLED</c>, the operation returns it unchanged.
        /// For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelDelegation service method.</param>
        /// <returns>The response from the CancelDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CancelDelegation">REST API Reference for CancelDelegation Operation</seealso>
        CancelDelegationResponse CancelDelegation(CancelDelegationRequest request);
#endif

        /// <summary>
        /// Cancels a delegation that you offered. Only the service provider that created the
        /// delegation can call this operation, and only while the delegation is <c>REQUESTED</c>.
        /// If the delegation is already <c>CANCELLED</c>, the operation returns it unchanged.
        /// For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CancelDelegation">REST API Reference for CancelDelegation Operation</seealso>
        Task<CancelDelegationResponse> CancelDelegationAsync(CancelDelegationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an access group. The default resource policy of the access group allows principals
        /// in your account to call the IssueGrantContext operation of IAM CODA Access if their
        /// identity-based policies also allow it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessGroup service method.</param>
        /// <returns>The response from the CreateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateAccessGroup">REST API Reference for CreateAccessGroup Operation</seealso>
        CreateAccessGroupResponse CreateAccessGroup(CreateAccessGroupRequest request);
#endif

        /// <summary>
        /// Creates an access group. The default resource policy of the access group allows principals
        /// in your account to call the IssueGrantContext operation of IAM CODA Access if their
        /// identity-based policies also allow it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateAccessGroup">REST API Reference for CreateAccessGroup Operation</seealso>
        Task<CreateAccessGroupResponse> CreateAccessGroupAsync(CreateAccessGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a capability: a permission template that you can bundle in a package and delegate.
        /// If the request would exceed your quota for capabilities, the operation fails with
        /// <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCapability service method.</param>
        /// <returns>The response from the CreateCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateCapability">REST API Reference for CreateCapability Operation</seealso>
        CreateCapabilityResponse CreateCapability(CreateCapabilityRequest request);
#endif

        /// <summary>
        /// Creates a capability: a permission template that you can bundle in a package and delegate.
        /// If the request would exceed your quota for capabilities, the operation fails with
        /// <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCapability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateCapability">REST API Reference for CreateCapability Operation</seealso>
        Task<CreateCapabilityResponse> CreateCapabilityAsync(CreateCapabilityRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Offers a package of capabilities to a customer account, or to an organization or organizational
        /// units (OUs) in Organizations. Your account must have an eligible Amazon Web Services
        /// Support plan; otherwise, the operation fails with <c>AccessDeniedException</c>. The
        /// delegation starts in <c>REQUESTED</c> status. If the customer does not accept or reject
        /// it within 7 days, it moves to <c>REQUEST_EXPIRED</c>. If the request would exceed
        /// your quota for pending delegations, or for the rate of delegations offered to the
        /// same target account, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegation service method.</param>
        /// <returns>The response from the CreateDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegation">REST API Reference for CreateDelegation Operation</seealso>
        CreateDelegationResponse CreateDelegation(CreateDelegationRequest request);
#endif

        /// <summary>
        /// Offers a package of capabilities to a customer account, or to an organization or organizational
        /// units (OUs) in Organizations. Your account must have an eligible Amazon Web Services
        /// Support plan; otherwise, the operation fails with <c>AccessDeniedException</c>. The
        /// delegation starts in <c>REQUESTED</c> status. If the customer does not accept or reject
        /// it within 7 days, it moves to <c>REQUEST_EXPIRED</c>. If the request would exceed
        /// your quota for pending delegations, or for the rate of delegations offered to the
        /// same target account, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegation">REST API Reference for CreateDelegation Operation</seealso>
        Task<CreateDelegationResponse> CreateDelegationAsync(CreateDelegationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Proposes a new expiration date for a delegation. Only the service provider that created
        /// the delegation can call this operation, and only while the delegation is <c>ACCEPTED</c>,
        /// has not expired, and has no pending renewal. Otherwise, the operation fails with <c>ConflictException</c>.
        /// Your account must have an eligible Amazon Web Services Support plan; otherwise, the
        /// operation fails with <c>AccessDeniedException</c>.
        /// 
        ///  
        /// <para>
        /// The customer responds with AcceptDelegationRenewal or RejectDelegationRenewal. While
        /// the renewal is pending, the delegation's <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c>
        /// and its <c>Status</c> does not change. You cannot replace a pending renewal; propose
        /// a new one after the customer accepts or rejects it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegationRenewal service method.</param>
        /// <returns>The response from the CreateDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegationRenewal">REST API Reference for CreateDelegationRenewal Operation</seealso>
        CreateDelegationRenewalResponse CreateDelegationRenewal(CreateDelegationRenewalRequest request);
#endif

        /// <summary>
        /// Proposes a new expiration date for a delegation. Only the service provider that created
        /// the delegation can call this operation, and only while the delegation is <c>ACCEPTED</c>,
        /// has not expired, and has no pending renewal. Otherwise, the operation fails with <c>ConflictException</c>.
        /// Your account must have an eligible Amazon Web Services Support plan; otherwise, the
        /// operation fails with <c>AccessDeniedException</c>.
        /// 
        ///  
        /// <para>
        /// The customer responds with AcceptDelegationRenewal or RejectDelegationRenewal. While
        /// the renewal is pending, the delegation's <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c>
        /// and its <c>Status</c> does not change. You cannot replace a pending renewal; propose
        /// a new one after the customer accepts or rejects it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegationRenewal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegationRenewal">REST API Reference for CreateDelegationRenewal Operation</seealso>
        Task<CreateDelegationRenewalResponse> CreateDelegationRenewalAsync(CreateDelegationRenewalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a package bundling one or more capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePackage service method.</param>
        /// <returns>The response from the CreatePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreatePackage">REST API Reference for CreatePackage Operation</seealso>
        CreatePackageResponse CreatePackage(CreatePackageRequest request);
#endif

        /// <summary>
        /// Creates a package bundling one or more capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePackage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreatePackage">REST API Reference for CreatePackage Operation</seealso>
        Task<CreatePackageResponse> CreatePackageAsync(CreatePackageRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified access group. If capability grants are associated with the access
        /// group, or a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status
        /// references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessGroup service method.</param>
        /// <returns>The response from the DeleteAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteAccessGroup">REST API Reference for DeleteAccessGroup Operation</seealso>
        DeleteAccessGroupResponse DeleteAccessGroup(DeleteAccessGroupRequest request);
#endif

        /// <summary>
        /// Deletes the specified access group. If capability grants are associated with the access
        /// group, or a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status
        /// references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteAccessGroup">REST API Reference for DeleteAccessGroup Operation</seealso>
        Task<DeleteAccessGroupResponse> DeleteAccessGroupAsync(DeleteAccessGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified capability. If a package includes the capability, or a delegation
        /// in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status references it, the
        /// operation fails with <c>ConflictException</c>. You cannot delete an Amazon Web Services
        /// managed capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCapability service method.</param>
        /// <returns>The response from the DeleteCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteCapability">REST API Reference for DeleteCapability Operation</seealso>
        DeleteCapabilityResponse DeleteCapability(DeleteCapabilityRequest request);
#endif

        /// <summary>
        /// Deletes the specified capability. If a package includes the capability, or a delegation
        /// in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status references it, the
        /// operation fails with <c>ConflictException</c>. You cannot delete an Amazon Web Services
        /// managed capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCapability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteCapability">REST API Reference for DeleteCapability Operation</seealso>
        Task<DeleteCapabilityResponse> DeleteCapabilityAsync(DeleteCapabilityRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified package. If a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>,
        /// or <c>SUSPENDED</c> status references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePackage service method.</param>
        /// <returns>The response from the DeletePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeletePackage">REST API Reference for DeletePackage Operation</seealso>
        DeletePackageResponse DeletePackage(DeletePackageRequest request);
#endif

        /// <summary>
        /// Deletes the specified package. If a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>,
        /// or <c>SUSPENDED</c> status references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePackage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeletePackage">REST API Reference for DeletePackage Operation</seealso>
        Task<DeletePackageResponse> DeletePackageAsync(DeletePackageRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates a capability grant from an access group. If the capability grant is
        /// not associated with the access group, the operation fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCapabilityGrant service method.</param>
        /// <returns>The response from the DisassociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DisassociateCapabilityGrant">REST API Reference for DisassociateCapabilityGrant Operation</seealso>
        DisassociateCapabilityGrantResponse DisassociateCapabilityGrant(DisassociateCapabilityGrantRequest request);
#endif

        /// <summary>
        /// Disassociates a capability grant from an access group. If the capability grant is
        /// not associated with the access group, the operation fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCapabilityGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DisassociateCapabilityGrant">REST API Reference for DisassociateCapabilityGrant Operation</seealso>
        Task<DisassociateCapabilityGrantResponse> DisassociateCapabilityGrantAsync(DisassociateCapabilityGrantRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroup service method.</param>
        /// <returns>The response from the GetAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroup">REST API Reference for GetAccessGroup Operation</seealso>
        GetAccessGroupResponse GetAccessGroup(GetAccessGroupRequest request);
#endif

        /// <summary>
        /// Returns the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroup">REST API Reference for GetAccessGroup Operation</seealso>
        Task<GetAccessGroupResponse> GetAccessGroupAsync(GetAccessGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the resource policy of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroupPolicy service method.</param>
        /// <returns>The response from the GetAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroupPolicy">REST API Reference for GetAccessGroupPolicy Operation</seealso>
        GetAccessGroupPolicyResponse GetAccessGroupPolicy(GetAccessGroupPolicyRequest request);
#endif

        /// <summary>
        /// Returns the resource policy of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroupPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroupPolicy">REST API Reference for GetAccessGroupPolicy Operation</seealso>
        Task<GetAccessGroupPolicyResponse> GetAccessGroupPolicyAsync(GetAccessGroupPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapability service method.</param>
        /// <returns>The response from the GetCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapability">REST API Reference for GetCapability Operation</seealso>
        GetCapabilityResponse GetCapability(GetCapabilityRequest request);
#endif

        /// <summary>
        /// Returns the specified capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapability">REST API Reference for GetCapability Operation</seealso>
        Task<GetCapabilityResponse> GetCapabilityAsync(GetCapabilityRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified capability grant.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapabilityGrant service method.</param>
        /// <returns>The response from the GetCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapabilityGrant">REST API Reference for GetCapabilityGrant Operation</seealso>
        GetCapabilityGrantResponse GetCapabilityGrant(GetCapabilityGrantRequest request);
#endif

        /// <summary>
        /// Returns the specified capability grant.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapabilityGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapabilityGrant">REST API Reference for GetCapabilityGrant Operation</seealso>
        Task<GetCapabilityGrantResponse> GetCapabilityGrantAsync(GetCapabilityGrantRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified delegation, including the permissions that each capability provisions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDelegation service method.</param>
        /// <returns>The response from the GetDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetDelegation">REST API Reference for GetDelegation Operation</seealso>
        GetDelegationResponse GetDelegation(GetDelegationRequest request);
#endif

        /// <summary>
        /// Returns the specified delegation, including the permissions that each capability provisions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetDelegation">REST API Reference for GetDelegation Operation</seealso>
        Task<GetDelegationResponse> GetDelegationAsync(GetDelegationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLinkedAccount service method.</param>
        /// <returns>The response from the GetLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetLinkedAccount">REST API Reference for GetLinkedAccount Operation</seealso>
        GetLinkedAccountResponse GetLinkedAccount(GetLinkedAccountRequest request);
#endif

        /// <summary>
        /// Returns the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLinkedAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetLinkedAccount">REST API Reference for GetLinkedAccount Operation</seealso>
        Task<GetLinkedAccountResponse> GetLinkedAccountAsync(GetLinkedAccountRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified package.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPackage service method.</param>
        /// <returns>The response from the GetPackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetPackage">REST API Reference for GetPackage Operation</seealso>
        GetPackageResponse GetPackage(GetPackageRequest request);
#endif

        /// <summary>
        /// Returns the specified package.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPackage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetPackage">REST API Reference for GetPackage Operation</seealso>
        Task<GetPackageResponse> GetPackageAsync(GetPackageRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the settings of your service provider account, including the session context
        /// mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSettings service method.</param>
        /// <returns>The response from the GetSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetSettings">REST API Reference for GetSettings Operation</seealso>
        GetSettingsResponse GetSettings(GetSettingsRequest request);
#endif

        /// <summary>
        /// Returns the settings of your service provider account, including the session context
        /// mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSettings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetSettings">REST API Reference for GetSettings Operation</seealso>
        Task<GetSettingsResponse> GetSettingsAsync(GetSettingsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists your access groups.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessGroups service method.</param>
        /// <returns>The response from the ListAccessGroups service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListAccessGroups">REST API Reference for ListAccessGroups Operation</seealso>
        ListAccessGroupsResponse ListAccessGroups(ListAccessGroupsRequest request);
#endif

        /// <summary>
        /// Lists your access groups.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAccessGroups service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListAccessGroups">REST API Reference for ListAccessGroups Operation</seealso>
        Task<ListAccessGroupsResponse> ListAccessGroupsAsync(ListAccessGroupsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists your capabilities or Amazon Web Services managed capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilities service method.</param>
        /// <returns>The response from the ListCapabilities service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilities">REST API Reference for ListCapabilities Operation</seealso>
        ListCapabilitiesResponse ListCapabilities(ListCapabilitiesRequest request);
#endif

        /// <summary>
        /// Lists your capabilities or Amazon Web Services managed capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilities service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCapabilities service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilities">REST API Reference for ListCapabilities Operation</seealso>
        Task<ListCapabilitiesResponse> ListCapabilitiesAsync(ListCapabilitiesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists your capability grants. The target account of a delegation can list that delegation's
        /// grants; see <c>CapabilityArn</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilityGrants service method.</param>
        /// <returns>The response from the ListCapabilityGrants service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilityGrants">REST API Reference for ListCapabilityGrants Operation</seealso>
        ListCapabilityGrantsResponse ListCapabilityGrants(ListCapabilityGrantsRequest request);
#endif

        /// <summary>
        /// Lists your capability grants. The target account of a delegation can list that delegation's
        /// grants; see <c>CapabilityArn</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilityGrants service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCapabilityGrants service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilityGrants">REST API Reference for ListCapabilityGrants Operation</seealso>
        Task<ListCapabilityGrantsResponse> ListCapabilityGrantsAsync(ListCapabilityGrantsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the delegations that you offered (<c>OUTGOING</c>) or that target your account
        /// (<c>INCOMING</c>).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDelegations service method.</param>
        /// <returns>The response from the ListDelegations service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListDelegations">REST API Reference for ListDelegations Operation</seealso>
        ListDelegationsResponse ListDelegations(ListDelegationsRequest request);
#endif

        /// <summary>
        /// Lists the delegations that you offered (<c>OUTGOING</c>) or that target your account
        /// (<c>INCOMING</c>).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDelegations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDelegations service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListDelegations">REST API Reference for ListDelegations Operation</seealso>
        Task<ListDelegationsResponse> ListDelegationsAsync(ListDelegationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists your linked accounts, which are the accounts that you have capability grants
        /// for.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListLinkedAccounts service method.</param>
        /// <returns>The response from the ListLinkedAccounts service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListLinkedAccounts">REST API Reference for ListLinkedAccounts Operation</seealso>
        ListLinkedAccountsResponse ListLinkedAccounts(ListLinkedAccountsRequest request);
#endif

        /// <summary>
        /// Lists your linked accounts, which are the accounts that you have capability grants
        /// for.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListLinkedAccounts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListLinkedAccounts service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListLinkedAccounts">REST API Reference for ListLinkedAccounts Operation</seealso>
        Task<ListLinkedAccountsResponse> ListLinkedAccountsAsync(ListLinkedAccountsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists your packages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPackages service method.</param>
        /// <returns>The response from the ListPackages service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListPackages">REST API Reference for ListPackages Operation</seealso>
        ListPackagesResponse ListPackages(ListPackagesRequest request);
#endif

        /// <summary>
        /// Lists your packages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPackages service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPackages service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListPackages">REST API Reference for ListPackages Operation</seealso>
        Task<ListPackagesResponse> ListPackagesAsync(ListPackagesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags attached to the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags attached to the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Sets the resource policy of the specified access group. The change can take a short
        /// time to apply to calls to the IssueGrantContext operation of IAM CODA Access.
        /// 
        ///  
        /// <para>
        /// An empty policy document resets the access group to its default policy, which allows
        /// principals in the owning account to call that operation if their identity-based policies
        /// also allow it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAccessGroupPolicy service method.</param>
        /// <returns>The response from the PutAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/PutAccessGroupPolicy">REST API Reference for PutAccessGroupPolicy Operation</seealso>
        PutAccessGroupPolicyResponse PutAccessGroupPolicy(PutAccessGroupPolicyRequest request);
#endif

        /// <summary>
        /// Sets the resource policy of the specified access group. The change can take a short
        /// time to apply to calls to the IssueGrantContext operation of IAM CODA Access.
        /// 
        ///  
        /// <para>
        /// An empty policy document resets the access group to its default policy, which allows
        /// principals in the owning account to call that operation if their identity-based policies
        /// also allow it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAccessGroupPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/PutAccessGroupPolicy">REST API Reference for PutAccessGroupPolicy Operation</seealso>
        Task<PutAccessGroupPolicyResponse> PutAccessGroupPolicyAsync(PutAccessGroupPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Rejects a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>REJECTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegation service method.</param>
        /// <returns>The response from the RejectDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegation">REST API Reference for RejectDelegation Operation</seealso>
        RejectDelegationResponse RejectDelegation(RejectDelegationRequest request);
#endif

        /// <summary>
        /// Rejects a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>REJECTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegation">REST API Reference for RejectDelegation Operation</seealso>
        Task<RejectDelegationResponse> RejectDelegationAsync(RejectDelegationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Rejects a pending renewal. The delegation keeps its current <c>ExpiresAt</c> value.
        /// Only the customer that the delegation targets can call this operation, and only while
        /// the delegation is <c>ACCEPTED</c> and has a pending renewal. Otherwise, the operation
        /// fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegationRenewal service method.</param>
        /// <returns>The response from the RejectDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegationRenewal">REST API Reference for RejectDelegationRenewal Operation</seealso>
        RejectDelegationRenewalResponse RejectDelegationRenewal(RejectDelegationRenewalRequest request);
#endif

        /// <summary>
        /// Rejects a pending renewal. The delegation keeps its current <c>ExpiresAt</c> value.
        /// Only the customer that the delegation targets can call this operation, and only while
        /// the delegation is <c>ACCEPTED</c> and has a pending renewal. Otherwise, the operation
        /// fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegationRenewal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegationRenewal">REST API Reference for RejectDelegationRenewal Operation</seealso>
        Task<RejectDelegationRenewalResponse> RejectDelegationRenewalAsync(RejectDelegationRenewalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Revokes a delegation. Only the service provider that created the delegation or the
        /// customer that it targets can call this operation, and only while the delegation is
        /// <c>ACCEPTED</c>. If the delegation is already <c>REVOKED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeDelegation service method.</param>
        /// <returns>The response from the RevokeDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RevokeDelegation">REST API Reference for RevokeDelegation Operation</seealso>
        RevokeDelegationResponse RevokeDelegation(RevokeDelegationRequest request);
#endif

        /// <summary>
        /// Revokes a delegation. Only the service provider that created the delegation or the
        /// customer that it targets can call this operation, and only while the delegation is
        /// <c>ACCEPTED</c>. If the delegation is already <c>REVOKED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RevokeDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RevokeDelegation">REST API Reference for RevokeDelegation Operation</seealso>
        Task<RevokeDelegationResponse> RevokeDelegationAsync(RevokeDelegationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or overwrites tags on the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes the specified tags from the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes the specified tags from the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name or description of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessGroup service method.</param>
        /// <returns>The response from the UpdateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateAccessGroup">REST API Reference for UpdateAccessGroup Operation</seealso>
        UpdateAccessGroupResponse UpdateAccessGroup(UpdateAccessGroupRequest request);
#endif

        /// <summary>
        /// Updates the name or description of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateAccessGroup">REST API Reference for UpdateAccessGroup Operation</seealso>
        Task<UpdateAccessGroupResponse> UpdateAccessGroupAsync(UpdateAccessGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the display name of the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateLinkedAccount service method.</param>
        /// <returns>The response from the UpdateLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateLinkedAccount">REST API Reference for UpdateLinkedAccount Operation</seealso>
        UpdateLinkedAccountResponse UpdateLinkedAccount(UpdateLinkedAccountRequest request);
#endif

        /// <summary>
        /// Updates the display name of the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateLinkedAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateLinkedAccount">REST API Reference for UpdateLinkedAccount Operation</seealso>
        Task<UpdateLinkedAccountResponse> UpdateLinkedAccountAsync(UpdateLinkedAccountRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Replaces the session context mapping of your service provider account. The operation
        /// replaces the entire mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSettings service method.</param>
        /// <returns>The response from the UpdateSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateSettings">REST API Reference for UpdateSettings Operation</seealso>
        UpdateSettingsResponse UpdateSettings(UpdateSettingsRequest request);
#endif

        /// <summary>
        /// Replaces the session context mapping of your service provider account. The operation
        /// replaces the entire mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSettings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateSettings">REST API Reference for UpdateSettings Operation</seealso>
        Task<UpdateSettingsResponse> UpdateSettingsAsync(UpdateSettingsRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonCODAConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonCODAConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonCODAConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonCODAConfig to create AmazonCODAClient");
            }

            return awsCredentials == null ?
                    new AmazonCODAClient(serviceClientConfig) :
                    new AmazonCODAClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
