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
using Amazon.MarketplaceAgreement.Model;

#pragma warning disable CS1570

namespace Amazon.MarketplaceAgreement
{
    /// <summary>
    /// <para>Interface for accessing MarketplaceAgreement</para>
    ///
    /// AWS Marketplace is a curated digital catalog that customers can use to find, buy,
    /// deploy, and manage third-party software, data, and services to build solutions and
    /// run their businesses. The AWS Marketplace Agreement Service provides an API interface
    /// that helps AWS Marketplace sellers and buyers manage their product-related agreements,
    /// including listing, searching, creating, and filtering agreements.
    /// </summary>
    public partial interface IAmazonMarketplaceAgreement : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IMarketplaceAgreementPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to approve an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once every level
        /// is approved, the agreement approval transitions to <c>APPROVED</c> status. You can
        /// optionally provide purchase order references and a note.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementApproval service method.</param>
        /// <returns>The response from the AcceptAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementApproval">REST API Reference for AcceptAgreementApproval Operation</seealso>
        AcceptAgreementApprovalResponse AcceptAgreementApproval(AcceptAgreementApprovalRequest request);
#endif

        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to approve an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once every level
        /// is approved, the agreement approval transitions to <c>APPROVED</c> status. You can
        /// optionally provide purchase order references and a note.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementApproval">REST API Reference for AcceptAgreementApproval Operation</seealso>
        Task<AcceptAgreementApprovalResponse> AcceptAgreementApprovalAsync(AcceptAgreementApprovalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to accept a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the cancellation request transitions to <c>APPROVED</c> status
        /// and the agreement cancellation will be processed.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementCancellationRequest service method.</param>
        /// <returns>The response from the AcceptAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementCancellationRequest">REST API Reference for AcceptAgreementCancellationRequest Operation</seealso>
        AcceptAgreementCancellationRequestResponse AcceptAgreementCancellationRequest(AcceptAgreementCancellationRequestRequest request);
#endif

        /// <summary>
        /// Allows buyers (acceptors) to accept a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the cancellation request transitions to <c>APPROVED</c> status
        /// and the agreement cancellation will be processed.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementCancellationRequest">REST API Reference for AcceptAgreementCancellationRequest Operation</seealso>
        Task<AcceptAgreementCancellationRequestResponse> AcceptAgreementCancellationRequestAsync(AcceptAgreementCancellationRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to accept a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the payment request transitions to <c>APPROVED</c> status and
        /// the charge will be processed. Buyers can optionally provide a purchase order reference
        /// for their internal tracking.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementPaymentRequest service method.</param>
        /// <returns>The response from the AcceptAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementPaymentRequest">REST API Reference for AcceptAgreementPaymentRequest Operation</seealso>
        AcceptAgreementPaymentRequestResponse AcceptAgreementPaymentRequest(AcceptAgreementPaymentRequestRequest request);
#endif

        /// <summary>
        /// Allows buyers (acceptors) to accept a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once accepted, the payment request transitions to <c>APPROVED</c> status and
        /// the charge will be processed. Buyers can optionally provide a purchase order reference
        /// for their internal tracking.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be accepted. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementPaymentRequest">REST API Reference for AcceptAgreementPaymentRequest Operation</seealso>
        Task<AcceptAgreementPaymentRequestResponse> AcceptAgreementPaymentRequestAsync(AcceptAgreementPaymentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Accepts an agreement request to finalize the agreement. The acceptor can optionally
        /// provide purchase orders to associate with the agreement charges.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementRequest service method.</param>
        /// <returns>The response from the AcceptAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementRequest">REST API Reference for AcceptAgreementRequest Operation</seealso>
        AcceptAgreementRequestResponse AcceptAgreementRequest(AcceptAgreementRequestRequest request);
#endif

        /// <summary>
        /// Accepts an agreement request to finalize the agreement. The acceptor can optionally
        /// provide purchase orders to associate with the agreement charges.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/AcceptAgreementRequest">REST API Reference for AcceptAgreementRequest Operation</seealso>
        Task<AcceptAgreementRequestResponse> AcceptAgreementRequestAsync(AcceptAgreementRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to submit billing adjustment requests for one or more invoices
        /// within an agreement. Each entry in the batch specifies an invoice and the adjustment
        /// amount. The operation returns successfully created adjustment request IDs and any
        /// errors for entries that failed to process.
        /// 
        ///  <note> 
        /// <para>
        /// Each entry requires a unique <c>clientToken</c> for idempotency.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchCreateBillingAdjustmentRequest service method.</param>
        /// <returns>The response from the BatchCreateBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/BatchCreateBillingAdjustmentRequest">REST API Reference for BatchCreateBillingAdjustmentRequest Operation</seealso>
        BatchCreateBillingAdjustmentRequestResponse BatchCreateBillingAdjustmentRequest(BatchCreateBillingAdjustmentRequestRequest request);
#endif

        /// <summary>
        /// Allows sellers (proposers) to submit billing adjustment requests for one or more invoices
        /// within an agreement. Each entry in the batch specifies an invoice and the adjustment
        /// amount. The operation returns successfully created adjustment request IDs and any
        /// errors for entries that failed to process.
        /// 
        ///  <note> 
        /// <para>
        /// Each entry requires a unique <c>clientToken</c> for idempotency.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchCreateBillingAdjustmentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchCreateBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/BatchCreateBillingAdjustmentRequest">REST API Reference for BatchCreateBillingAdjustmentRequest Operation</seealso>
        Task<BatchCreateBillingAdjustmentRequestResponse> BatchCreateBillingAdjustmentRequestAsync(BatchCreateBillingAdjustmentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows an acceptor to cancel an active agreement. Not all agreements are eligible
        /// for cancellation. Use the error response to determine why a cancellation request was
        /// rejected.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreement service method.</param>
        /// <returns>The response from the CancelAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreement">REST API Reference for CancelAgreement Operation</seealso>
        CancelAgreementResponse CancelAgreement(CancelAgreementRequest request);
#endif

        /// <summary>
        /// Allows an acceptor to cancel an active agreement. Not all agreements are eligible
        /// for cancellation. Use the error response to determine why a cancellation request was
        /// rejected.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreement service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreement">REST API Reference for CancelAgreement Operation</seealso>
        Task<CancelAgreementResponse> CancelAgreementAsync(CancelAgreementRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to withdraw an existing agreement cancellation request
        /// that is in a pending state. Once cancelled, the cancellation request transitions to
        /// <c>CANCELLED</c> status and can no longer be approved or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementCancellationRequest service method.</param>
        /// <returns>The response from the CancelAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementCancellationRequest">REST API Reference for CancelAgreementCancellationRequest Operation</seealso>
        CancelAgreementCancellationRequestResponse CancelAgreementCancellationRequest(CancelAgreementCancellationRequestRequest request);
#endif

        /// <summary>
        /// Allows sellers (proposers) to withdraw an existing agreement cancellation request
        /// that is in a pending state. Once cancelled, the cancellation request transitions to
        /// <c>CANCELLED</c> status and can no longer be approved or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementCancellationRequest">REST API Reference for CancelAgreementCancellationRequest Operation</seealso>
        Task<CancelAgreementCancellationRequestResponse> CancelAgreementCancellationRequestAsync(CancelAgreementCancellationRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to cancel a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once cancelled, the payment request transitions to <c>CANCELLED</c> status
        /// and can no longer be accepted or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementPaymentRequest service method.</param>
        /// <returns>The response from the CancelAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementPaymentRequest">REST API Reference for CancelAgreementPaymentRequest Operation</seealso>
        CancelAgreementPaymentRequestResponse CancelAgreementPaymentRequest(CancelAgreementPaymentRequestRequest request);
#endif

        /// <summary>
        /// Allows sellers (proposers) to cancel a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once cancelled, the payment request transitions to <c>CANCELLED</c> status
        /// and can no longer be accepted or rejected by the buyer.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be cancelled. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementPaymentRequest">REST API Reference for CancelAgreementPaymentRequest Operation</seealso>
        Task<CancelAgreementPaymentRequestResponse> CancelAgreementPaymentRequestAsync(CancelAgreementPaymentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to cancel an agreement request that is in <c>PENDING_APPROVAL</c>
        /// status, or in <c>APPROVED</c> status when no agreement has been created from it. Once
        /// cancelled, the agreement request transitions to <c>CANCELLED</c> status and its open
        /// agreement approvals are cancelled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementRequest service method.</param>
        /// <returns>The response from the CancelAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementRequest">REST API Reference for CancelAgreementRequest Operation</seealso>
        CancelAgreementRequestResponse CancelAgreementRequest(CancelAgreementRequestRequest request);
#endif

        /// <summary>
        /// Allows buyers (acceptors) to cancel an agreement request that is in <c>PENDING_APPROVAL</c>
        /// status, or in <c>APPROVED</c> status when no agreement has been created from it. Once
        /// cancelled, the agreement request transitions to <c>CANCELLED</c> status and its open
        /// agreement approvals are cancelled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CancelAgreementRequest">REST API Reference for CancelAgreementRequest Operation</seealso>
        Task<CancelAgreementRequestResponse> CancelAgreementRequestAsync(CancelAgreementRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an agreement request that acts as a quote for the terms you want to accept.
        /// The agreement request captures the requested terms, calculates charges, and returns
        /// a summary. Use <c>AcceptAgreementRequest</c> with the returned <c>agreementRequestId</c>
        /// to finalize the agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgreementRequest service method.</param>
        /// <returns>The response from the CreateAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CreateAgreementRequest">REST API Reference for CreateAgreementRequest Operation</seealso>
        CreateAgreementRequestResponse CreateAgreementRequest(CreateAgreementRequestRequest request);
#endif

        /// <summary>
        /// Creates an agreement request that acts as a quote for the terms you want to accept.
        /// The agreement request captures the requested terms, calculates charges, and returns
        /// a summary. Use <c>AcceptAgreementRequest</c> with the returned <c>agreementRequestId</c>
        /// to finalize the agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ServiceQuotaExceededException">
        /// Request exceeded the maximum allowed limit (quota) for a specific resource or API
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/CreateAgreementRequest">REST API Reference for CreateAgreementRequest Operation</seealso>
        Task<CreateAgreementRequestResponse> CreateAgreementRequestAsync(CreateAgreementRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about an agreement, such as the proposer, acceptor, start date, and
        /// end date.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeAgreement service method.</param>
        /// <returns>The response from the DescribeAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/DescribeAgreement">REST API Reference for DescribeAgreement Operation</seealso>
        DescribeAgreementResponse DescribeAgreement(DescribeAgreementRequest request);
#endif

        /// <summary>
        /// Provides details about an agreement, such as the proposer, acceptor, start date, and
        /// end date.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeAgreement service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeAgreement service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/DescribeAgreement">REST API Reference for DescribeAgreement Operation</seealso>
        Task<DescribeAgreementResponse> DescribeAgreementAsync(DescribeAgreementRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific agreement approval, including its
        /// approval levels, the approvers at each level, and the decision of each approver. The
        /// acceptor, or the management account or a delegated administrator of the acceptor's
        /// AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementApproval service method.</param>
        /// <returns>The response from the GetAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementApproval">REST API Reference for GetAgreementApproval Operation</seealso>
        GetAgreementApprovalResponse GetAgreementApproval(GetAgreementApprovalRequest request);
#endif

        /// <summary>
        /// Retrieves detailed information about a specific agreement approval, including its
        /// approval levels, the approvers at each level, and the decision of each approver. The
        /// acceptor, or the management account or a delegated administrator of the acceptor's
        /// AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementApproval">REST API Reference for GetAgreementApproval Operation</seealso>
        Task<GetAgreementApprovalResponse> GetAgreementApprovalAsync(GetAgreementApprovalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific agreement cancellation request. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to view cancellation
        /// requests associated with their agreements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementCancellationRequest service method.</param>
        /// <returns>The response from the GetAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementCancellationRequest">REST API Reference for GetAgreementCancellationRequest Operation</seealso>
        GetAgreementCancellationRequestResponse GetAgreementCancellationRequest(GetAgreementCancellationRequestRequest request);
#endif

        /// <summary>
        /// Retrieves detailed information about a specific agreement cancellation request. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to view cancellation
        /// requests associated with their agreements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementCancellationRequest">REST API Reference for GetAgreementCancellationRequest Operation</seealso>
        Task<GetAgreementCancellationRequestResponse> GetAgreementCancellationRequestAsync(GetAgreementCancellationRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Obtains details about the acceptor's contact information for an active agreement that
        /// you participate in as the proposer, acceptor, or manufacturer.
        /// 
        ///  <note> 
        /// <para>
        /// If the acceptor's contact information isn't available, the operation succeeds but
        /// doesn't return <c>acceptorContact</c>. This happens when the acceptor didn't provide
        /// it, the information was removed, or the agreement isn't active.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementContacts service method.</param>
        /// <returns>The response from the GetAgreementContacts service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementContacts">REST API Reference for GetAgreementContacts Operation</seealso>
        GetAgreementContactsResponse GetAgreementContacts(GetAgreementContactsRequest request);
#endif

        /// <summary>
        /// Obtains details about the acceptor's contact information for an active agreement that
        /// you participate in as the proposer, acceptor, or manufacturer.
        /// 
        ///  <note> 
        /// <para>
        /// If the acceptor's contact information isn't available, the operation succeeds but
        /// doesn't return <c>acceptorContact</c>. This happens when the acceptor didn't provide
        /// it, the information was removed, or the agreement isn't active.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementContacts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementContacts service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementContacts">REST API Reference for GetAgreementContacts Operation</seealso>
        Task<GetAgreementContactsResponse> GetAgreementContactsAsync(GetAgreementContactsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Obtains details about the entitlements of an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementEntitlements service method.</param>
        /// <returns>The response from the GetAgreementEntitlements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementEntitlements">REST API Reference for GetAgreementEntitlements Operation</seealso>
        GetAgreementEntitlementsResponse GetAgreementEntitlements(GetAgreementEntitlementsRequest request);
#endif

        /// <summary>
        /// Obtains details about the entitlements of an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementEntitlements service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementEntitlements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementEntitlements">REST API Reference for GetAgreementEntitlements Operation</seealso>
        Task<GetAgreementEntitlementsResponse> GetAgreementEntitlementsAsync(GetAgreementEntitlementsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific payment request. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to view payment requests associated
        /// with their agreements. The response includes the current status, charge details, timestamps,
        /// and the charge ID if the request has been approved.
        /// 
        ///  <note> 
        /// <para>
        /// The calling identity must be either the acceptor or proposer of the payment request.
        /// A <c>ResourceNotFoundException</c> is returned if the payment request does not exist.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementPaymentRequest service method.</param>
        /// <returns>The response from the GetAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementPaymentRequest">REST API Reference for GetAgreementPaymentRequest Operation</seealso>
        GetAgreementPaymentRequestResponse GetAgreementPaymentRequest(GetAgreementPaymentRequestRequest request);
#endif

        /// <summary>
        /// Retrieves detailed information about a specific payment request. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to view payment requests associated
        /// with their agreements. The response includes the current status, charge details, timestamps,
        /// and the charge ID if the request has been approved.
        /// 
        ///  <note> 
        /// <para>
        /// The calling identity must be either the acceptor or proposer of the payment request.
        /// A <c>ResourceNotFoundException</c> is returned if the payment request does not exist.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementPaymentRequest">REST API Reference for GetAgreementPaymentRequest Operation</seealso>
        Task<GetAgreementPaymentRequestResponse> GetAgreementPaymentRequestAsync(GetAgreementPaymentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific agreement request, including its status,
        /// intent, approval requirement, and charges. The acceptor, or the management account
        /// or a delegated administrator of the acceptor's AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequest service method.</param>
        /// <returns>The response from the GetAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequest">REST API Reference for GetAgreementRequest Operation</seealso>
        GetAgreementRequestResponse GetAgreementRequest(GetAgreementRequestRequest request);
#endif

        /// <summary>
        /// Retrieves detailed information about a specific agreement request, including its status,
        /// intent, approval requirement, and charges. The acceptor, or the management account
        /// or a delegated administrator of the acceptor's AWS organization, can call this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequest">REST API Reference for GetAgreementRequest Operation</seealso>
        Task<GetAgreementRequestResponse> GetAgreementRequestAsync(GetAgreementRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the approval plans that apply to an agreement request. The acceptor, or
        /// the management account or a delegated administrator of the acceptor's AWS organization,
        /// can call this operation. Each approval plan lists its approval levels and the approvers
        /// at each level. Pass the <c>planReference</c> of an approval plan to <c>StartAgreementApprovals</c>
        /// to start an agreement approval for it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestApprovalPlans service method.</param>
        /// <returns>The response from the GetAgreementRequestApprovalPlans service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestApprovalPlans">REST API Reference for GetAgreementRequestApprovalPlans Operation</seealso>
        GetAgreementRequestApprovalPlansResponse GetAgreementRequestApprovalPlans(GetAgreementRequestApprovalPlansRequest request);
#endif

        /// <summary>
        /// Retrieves the approval plans that apply to an agreement request. The acceptor, or
        /// the management account or a delegated administrator of the acceptor's AWS organization,
        /// can call this operation. Each approval plan lists its approval levels and the approvers
        /// at each level. Pass the <c>planReference</c> of an approval plan to <c>StartAgreementApprovals</c>
        /// to start an agreement approval for it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestApprovalPlans service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementRequestApprovalPlans service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestApprovalPlans">REST API Reference for GetAgreementRequestApprovalPlans Operation</seealso>
        Task<GetAgreementRequestApprovalPlansResponse> GetAgreementRequestApprovalPlansAsync(GetAgreementRequestApprovalPlansRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the terms proposed for an agreement request, such as pricing, legal, and
        /// renewal terms. The acceptor, or the management account or a delegated administrator
        /// of the acceptor's AWS organization, can call this operation. This operation is similar
        /// to <c>GetAgreementTerms</c>, but it takes an <c>agreementRequestId</c> instead of
        /// an <c>agreementId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestTerms service method.</param>
        /// <returns>The response from the GetAgreementRequestTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestTerms">REST API Reference for GetAgreementRequestTerms Operation</seealso>
        GetAgreementRequestTermsResponse GetAgreementRequestTerms(GetAgreementRequestTermsRequest request);
#endif

        /// <summary>
        /// Retrieves the terms proposed for an agreement request, such as pricing, legal, and
        /// renewal terms. The acceptor, or the management account or a delegated administrator
        /// of the acceptor's AWS organization, can call this operation. This operation is similar
        /// to <c>GetAgreementTerms</c>, but it takes an <c>agreementRequestId</c> instead of
        /// an <c>agreementId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementRequestTerms service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementRequestTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementRequestTerms">REST API Reference for GetAgreementRequestTerms Operation</seealso>
        Task<GetAgreementRequestTermsResponse> GetAgreementRequestTermsAsync(GetAgreementRequestTermsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Obtains details about the terms in an agreement that you participated in as proposer
        /// or acceptor.
        /// 
        ///  
        /// <para>
        /// The details include:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>TermType</c> – The type of term, such as <c>LegalTerm</c>, <c>RenewalTerm</c>,
        /// or <c>ConfigurableUpfrontPricingTerm</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermID</c> – The ID of the particular term, which is common between offer and
        /// agreement.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermPayload</c> – The key information contained in the term, such as the EULA
        /// for <c>LegalTerm</c> or pricing and dimensions for various pricing terms, such as
        /// <c>ConfigurableUpfrontPricingTerm</c> or <c>UsageBasedPricingTerm</c>.
        /// </para>
        ///  </li> </ul> <ul> <li> 
        /// <para>
        ///  <c>Configuration</c> – The buyer/acceptor's selection at the time of agreement creation,
        /// such as the number of units purchased for a dimension or setting the <c>EnableAutoRenew</c>
        /// flag.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementTerms service method.</param>
        /// <returns>The response from the GetAgreementTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementTerms">REST API Reference for GetAgreementTerms Operation</seealso>
        GetAgreementTermsResponse GetAgreementTerms(GetAgreementTermsRequest request);
#endif

        /// <summary>
        /// Obtains details about the terms in an agreement that you participated in as proposer
        /// or acceptor.
        /// 
        ///  
        /// <para>
        /// The details include:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>TermType</c> – The type of term, such as <c>LegalTerm</c>, <c>RenewalTerm</c>,
        /// or <c>ConfigurableUpfrontPricingTerm</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermID</c> – The ID of the particular term, which is common between offer and
        /// agreement.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TermPayload</c> – The key information contained in the term, such as the EULA
        /// for <c>LegalTerm</c> or pricing and dimensions for various pricing terms, such as
        /// <c>ConfigurableUpfrontPricingTerm</c> or <c>UsageBasedPricingTerm</c>.
        /// </para>
        ///  </li> </ul> <ul> <li> 
        /// <para>
        ///  <c>Configuration</c> – The buyer/acceptor's selection at the time of agreement creation,
        /// such as the number of units purchased for a dimension or setting the <c>EnableAutoRenew</c>
        /// flag.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgreementTerms service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgreementTerms service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetAgreementTerms">REST API Reference for GetAgreementTerms Operation</seealso>
        Task<GetAgreementTermsResponse> GetAgreementTermsAsync(GetAgreementTermsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves detailed information about a specific billing adjustment request. Sellers
        /// (proposers) can use this operation to view the status and details of a billing adjustment
        /// request they submitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingAdjustmentRequest service method.</param>
        /// <returns>The response from the GetBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetBillingAdjustmentRequest">REST API Reference for GetBillingAdjustmentRequest Operation</seealso>
        GetBillingAdjustmentRequestResponse GetBillingAdjustmentRequest(GetBillingAdjustmentRequestRequest request);
#endif

        /// <summary>
        /// Retrieves detailed information about a specific billing adjustment request. Sellers
        /// (proposers) can use this operation to view the status and details of a billing adjustment
        /// request they submitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetBillingAdjustmentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetBillingAdjustmentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/GetBillingAdjustmentRequest">REST API Reference for GetBillingAdjustmentRequest Operation</seealso>
        Task<GetBillingAdjustmentRequestResponse> GetBillingAdjustmentRequestAsync(GetBillingAdjustmentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists agreement approvals available to you as a buyer. Use <c>REQUESTER</c> as the
        /// <c>partyType</c> to list the agreement approvals that your account started. Use <c>AWS_ORGANIZATION_ADMIN</c>
        /// to list the agreement approvals in your AWS organization, if your account is the management
        /// account or a delegated administrator of the organization. You can filter the results
        /// by agreement request, approval type, and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementApprovals service method.</param>
        /// <returns>The response from the ListAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementApprovals">REST API Reference for ListAgreementApprovals Operation</seealso>
        ListAgreementApprovalsResponse ListAgreementApprovals(ListAgreementApprovalsRequest request);
#endif

        /// <summary>
        /// Lists agreement approvals available to you as a buyer. Use <c>REQUESTER</c> as the
        /// <c>partyType</c> to list the agreement approvals that your account started. Use <c>AWS_ORGANIZATION_ADMIN</c>
        /// to list the agreement approvals in your AWS organization, if your account is the management
        /// account or a delegated administrator of the organization. You can filter the results
        /// by agreement request, approval type, and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementApprovals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementApprovals">REST API Reference for ListAgreementApprovals Operation</seealso>
        Task<ListAgreementApprovalsResponse> ListAgreementApprovalsAsync(ListAgreementApprovalsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists agreement cancellation requests available to you as a seller or buyer. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to find cancellation
        /// requests by specifying their party type and applying optional filters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCancellationRequests service method.</param>
        /// <returns>The response from the ListAgreementCancellationRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCancellationRequests">REST API Reference for ListAgreementCancellationRequests Operation</seealso>
        ListAgreementCancellationRequestsResponse ListAgreementCancellationRequests(ListAgreementCancellationRequestsRequest request);
#endif

        /// <summary>
        /// Lists agreement cancellation requests available to you as a seller or buyer. Both
        /// sellers (proposers) and buyers (acceptors) can use this operation to find cancellation
        /// requests by specifying their party type and applying optional filters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCancellationRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementCancellationRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCancellationRequests">REST API Reference for ListAgreementCancellationRequests Operation</seealso>
        Task<ListAgreementCancellationRequestsResponse> ListAgreementCancellationRequestsAsync(ListAgreementCancellationRequestsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows acceptors to view charges and purchase orders that are associated with an agreement.
        /// The response includes details about all charges regardless of whether a purchase order
        /// is linked to each charge.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCharges service method.</param>
        /// <returns>The response from the ListAgreementCharges service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCharges">REST API Reference for ListAgreementCharges Operation</seealso>
        ListAgreementChargesResponse ListAgreementCharges(ListAgreementChargesRequest request);
#endif

        /// <summary>
        /// Allows acceptors to view charges and purchase orders that are associated with an agreement.
        /// The response includes details about all charges regardless of whether a purchase order
        /// is linked to each charge.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementCharges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementCharges service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementCharges">REST API Reference for ListAgreementCharges Operation</seealso>
        Task<ListAgreementChargesResponse> ListAgreementChargesAsync(ListAgreementChargesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to retrieve aggregated billing data from AWS Marketplace
        /// agreements using flexible grouping. Supports invoice-level aggregation with filtering
        /// by billing period, invoice type, and issued date.
        /// 
        ///  <note> 
        /// <para>
        /// The <c>groupBy</c> parameter is required and supports only <c>INVOICE_ID</c> as a
        /// value. The <c>agreementId</c> parameter is required.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementInvoiceLineItems service method.</param>
        /// <returns>The response from the ListAgreementInvoiceLineItems service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementInvoiceLineItems">REST API Reference for ListAgreementInvoiceLineItems Operation</seealso>
        ListAgreementInvoiceLineItemsResponse ListAgreementInvoiceLineItems(ListAgreementInvoiceLineItemsRequest request);
#endif

        /// <summary>
        /// Allows sellers (proposers) to retrieve aggregated billing data from AWS Marketplace
        /// agreements using flexible grouping. Supports invoice-level aggregation with filtering
        /// by billing period, invoice type, and issued date.
        /// 
        ///  <note> 
        /// <para>
        /// The <c>groupBy</c> parameter is required and supports only <c>INVOICE_ID</c> as a
        /// value. The <c>agreementId</c> parameter is required.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementInvoiceLineItems service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementInvoiceLineItems service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementInvoiceLineItems">REST API Reference for ListAgreementInvoiceLineItems Operation</seealso>
        Task<ListAgreementInvoiceLineItemsResponse> ListAgreementInvoiceLineItemsAsync(ListAgreementInvoiceLineItemsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists payment requests available to you as a seller or buyer. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to find payment requests by specifying
        /// their party type and applying optional parameters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided. Pagination is supported through <c>maxResults</c>
        /// (1-50, default 50) and <c>nextToken</c> parameters.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementPaymentRequests service method.</param>
        /// <returns>The response from the ListAgreementPaymentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementPaymentRequests">REST API Reference for ListAgreementPaymentRequests Operation</seealso>
        ListAgreementPaymentRequestsResponse ListAgreementPaymentRequests(ListAgreementPaymentRequestsRequest request);
#endif

        /// <summary>
        /// Lists payment requests available to you as a seller or buyer. Both sellers (proposers)
        /// and buyers (acceptors) can use this operation to find payment requests by specifying
        /// their party type and applying optional parameters.
        /// 
        ///  <note> 
        /// <para>
        ///  <c>PartyType</c> is a required parameter. A <c>ValidationException</c> is returned
        /// if <c>PartyType</c> is not provided. Pagination is supported through <c>maxResults</c>
        /// (1-50, default 50) and <c>nextToken</c> parameters.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementPaymentRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementPaymentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementPaymentRequests">REST API Reference for ListAgreementPaymentRequests Operation</seealso>
        Task<ListAgreementPaymentRequestsResponse> ListAgreementPaymentRequestsAsync(ListAgreementPaymentRequestsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists agreement requests available to you as a buyer (acceptor). You can filter the
        /// results by <c>catalog</c>, <c>status</c>, and <c>resourceId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementRequests service method.</param>
        /// <returns>The response from the ListAgreementRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementRequests">REST API Reference for ListAgreementRequests Operation</seealso>
        ListAgreementRequestsResponse ListAgreementRequests(ListAgreementRequestsRequest request);
#endif

        /// <summary>
        /// Lists agreement requests available to you as a buyer (acceptor). You can filter the
        /// results by <c>catalog</c>, <c>status</c>, and <c>resourceId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgreementRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgreementRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListAgreementRequests">REST API Reference for ListAgreementRequests Operation</seealso>
        Task<ListAgreementRequestsResponse> ListAgreementRequestsAsync(ListAgreementRequestsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists billing adjustment requests for a specific agreement. Sellers (proposers) can
        /// use this operation to view all billing adjustment requests associated with an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingAdjustmentRequests service method.</param>
        /// <returns>The response from the ListBillingAdjustmentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListBillingAdjustmentRequests">REST API Reference for ListBillingAdjustmentRequests Operation</seealso>
        ListBillingAdjustmentRequestsResponse ListBillingAdjustmentRequests(ListBillingAdjustmentRequestsRequest request);
#endif

        /// <summary>
        /// Lists billing adjustment requests for a specific agreement. Sellers (proposers) can
        /// use this operation to view all billing adjustment requests associated with an agreement.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListBillingAdjustmentRequests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListBillingAdjustmentRequests service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/ListBillingAdjustmentRequests">REST API Reference for ListBillingAdjustmentRequests Operation</seealso>
        Task<ListBillingAdjustmentRequestsResponse> ListBillingAdjustmentRequestsAsync(ListBillingAdjustmentRequestsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to reject an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once rejected,
        /// the agreement approval and its agreement request transition to <c>REJECTED</c> status.
        /// You must provide a reason for the rejection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementApproval service method.</param>
        /// <returns>The response from the RejectAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementApproval">REST API Reference for RejectAgreementApproval Operation</seealso>
        RejectAgreementApprovalResponse RejectAgreementApproval(RejectAgreementApprovalRequest request);
#endif

        /// <summary>
        /// Allows the management account or a delegated administrator of the buyer's AWS organization
        /// to reject an agreement approval that is in <c>PENDING_APPROVAL</c> status, as the
        /// organization administrator approver or on behalf of another approver. Once rejected,
        /// the agreement approval and its agreement request transition to <c>REJECTED</c> status.
        /// You must provide a reason for the rejection.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectAgreementApproval service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementApproval">REST API Reference for RejectAgreementApproval Operation</seealso>
        Task<RejectAgreementApprovalResponse> RejectAgreementApprovalAsync(RejectAgreementApprovalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to reject a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the cancellation request transitions to <c>REJECTED</c> status
        /// and the agreement remains active. Buyers must provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementCancellationRequest service method.</param>
        /// <returns>The response from the RejectAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementCancellationRequest">REST API Reference for RejectAgreementCancellationRequest Operation</seealso>
        RejectAgreementCancellationRequestResponse RejectAgreementCancellationRequest(RejectAgreementCancellationRequestRequest request);
#endif

        /// <summary>
        /// Allows buyers (acceptors) to reject a cancellation request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the cancellation request transitions to <c>REJECTED</c> status
        /// and the agreement remains active. Buyers must provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only cancellation requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the cancellation request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementCancellationRequest">REST API Reference for RejectAgreementCancellationRequest Operation</seealso>
        Task<RejectAgreementCancellationRequestResponse> RejectAgreementCancellationRequestAsync(RejectAgreementCancellationRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to reject a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the payment request transitions to <c>REJECTED</c> status and
        /// cannot be accepted. Buyers can optionally provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementPaymentRequest service method.</param>
        /// <returns>The response from the RejectAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementPaymentRequest">REST API Reference for RejectAgreementPaymentRequest Operation</seealso>
        RejectAgreementPaymentRequestResponse RejectAgreementPaymentRequest(RejectAgreementPaymentRequestRequest request);
#endif

        /// <summary>
        /// Allows buyers (acceptors) to reject a payment request that is in <c>PENDING_APPROVAL</c>
        /// status. Once rejected, the payment request transitions to <c>REJECTED</c> status and
        /// cannot be accepted. Buyers can optionally provide a reason for the rejection.
        /// 
        ///  <note> 
        /// <para>
        /// Only payment requests in <c>PENDING_APPROVAL</c> status can be rejected. A <c>ConflictException</c>
        /// is thrown if the payment request is in any other status.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/RejectAgreementPaymentRequest">REST API Reference for RejectAgreementPaymentRequest Operation</seealso>
        Task<RejectAgreementPaymentRequestResponse> RejectAgreementPaymentRequestAsync(RejectAgreementPaymentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Searches across all agreements that a proposer or an acceptor has in AWS Marketplace.
        /// The search returns a list of agreements with basic agreement information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgreements service method.</param>
        /// <returns>The response from the SearchAgreements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SearchAgreements">REST API Reference for SearchAgreements Operation</seealso>
        SearchAgreementsResponse SearchAgreements(SearchAgreementsRequest request);
#endif

        /// <summary>
        /// Searches across all agreements that a proposer or an acceptor has in AWS Marketplace.
        /// The search returns a list of agreements with basic agreement information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgreements service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchAgreements service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SearchAgreements">REST API Reference for SearchAgreements Operation</seealso>
        Task<SearchAgreementsResponse> SearchAgreementsAsync(SearchAgreementsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to submit a cancellation request for an active agreement.
        /// The cancellation request is created in <c>PENDING_APPROVAL</c> status, at which point
        /// the buyer can review it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementCancellationRequest service method.</param>
        /// <returns>The response from the SendAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementCancellationRequest">REST API Reference for SendAgreementCancellationRequest Operation</seealso>
        SendAgreementCancellationRequestResponse SendAgreementCancellationRequest(SendAgreementCancellationRequestRequest request);
#endif

        /// <summary>
        /// Allows sellers (proposers) to submit a cancellation request for an active agreement.
        /// The cancellation request is created in <c>PENDING_APPROVAL</c> status, at which point
        /// the buyer can review it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementCancellationRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SendAgreementCancellationRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementCancellationRequest">REST API Reference for SendAgreementCancellationRequest Operation</seealso>
        Task<SendAgreementCancellationRequestResponse> SendAgreementCancellationRequestAsync(SendAgreementCancellationRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows sellers (proposers) to submit a payment request to buyers (acceptors) for a
        /// specific charge amount for an agreement that includes a <c>VariablePaymentTerm</c>.
        /// The payment request is created in <c>PENDING_APPROVAL</c> status, at which point the
        /// buyer can accept or reject it.
        /// 
        ///  <note> 
        /// <para>
        /// The agreement must be active and have a <c>VariablePaymentTerm</c> to support payment
        /// requests. The <c>chargeAmount</c> must not exceed the remaining available balance
        /// under the <c>VariablePaymentTerm</c> <c>maxTotalChargeAmount</c>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementPaymentRequest service method.</param>
        /// <returns>The response from the SendAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementPaymentRequest">REST API Reference for SendAgreementPaymentRequest Operation</seealso>
        SendAgreementPaymentRequestResponse SendAgreementPaymentRequest(SendAgreementPaymentRequestRequest request);
#endif

        /// <summary>
        /// Allows sellers (proposers) to submit a payment request to buyers (acceptors) for a
        /// specific charge amount for an agreement that includes a <c>VariablePaymentTerm</c>.
        /// The payment request is created in <c>PENDING_APPROVAL</c> status, at which point the
        /// buyer can accept or reject it.
        /// 
        ///  <note> 
        /// <para>
        /// The agreement must be active and have a <c>VariablePaymentTerm</c> to support payment
        /// requests. The <c>chargeAmount</c> must not exceed the remaining available balance
        /// under the <c>VariablePaymentTerm</c> <c>maxTotalChargeAmount</c>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendAgreementPaymentRequest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SendAgreementPaymentRequest service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/SendAgreementPaymentRequest">REST API Reference for SendAgreementPaymentRequest Operation</seealso>
        Task<SendAgreementPaymentRequestResponse> SendAgreementPaymentRequestAsync(SendAgreementPaymentRequestRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows buyers (acceptors) to start the approvals that their organization requires
        /// for an agreement request. You start one agreement approval for each approval plan
        /// that you specify. Use <c>GetAgreementRequestApprovalPlans</c> to retrieve the approval
        /// plans of the agreement request. Once the agreement approvals start, the agreement
        /// request transitions to <c>PENDING_APPROVAL</c> status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAgreementApprovals service method.</param>
        /// <returns>The response from the StartAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/StartAgreementApprovals">REST API Reference for StartAgreementApprovals Operation</seealso>
        StartAgreementApprovalsResponse StartAgreementApprovals(StartAgreementApprovalsRequest request);
#endif

        /// <summary>
        /// Allows buyers (acceptors) to start the approvals that their organization requires
        /// for an agreement request. You start one agreement approval for each approval plan
        /// that you specify. Use <c>GetAgreementRequestApprovalPlans</c> to retrieve the approval
        /// plans of the agreement request. Once the agreement approvals start, the agreement
        /// request transitions to <c>PENDING_APPROVAL</c> status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAgreementApprovals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAgreementApprovals service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/StartAgreementApprovals">REST API Reference for StartAgreementApprovals Operation</seealso>
        Task<StartAgreementApprovalsResponse> StartAgreementApprovalsAsync(StartAgreementApprovalsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Allows acceptors to associate purchase orders with agreement charges after an agreement
        /// is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePurchaseOrders service method.</param>
        /// <returns>The response from the UpdatePurchaseOrders service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/UpdatePurchaseOrders">REST API Reference for UpdatePurchaseOrders Operation</seealso>
        UpdatePurchaseOrdersResponse UpdatePurchaseOrders(UpdatePurchaseOrdersRequest request);
#endif

        /// <summary>
        /// Allows acceptors to associate purchase orders with agreement charges after an agreement
        /// is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePurchaseOrders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePurchaseOrders service method, as returned by MarketplaceAgreement.</returns>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.AccessDeniedException">
        /// User does not have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ConflictException">
        /// Request was denied due to a resource conflict.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.InternalServerException">
        /// Unexpected error during processing of request.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ResourceNotFoundException">
        /// Request references a resource which does not exist.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ThrottlingException">
        /// Request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.MarketplaceAgreement.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/marketplace-agreement-2020-03-01/UpdatePurchaseOrders">REST API Reference for UpdatePurchaseOrders Operation</seealso>
        Task<UpdatePurchaseOrdersResponse> UpdatePurchaseOrdersAsync(UpdatePurchaseOrdersRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonMarketplaceAgreementConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonMarketplaceAgreementConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonMarketplaceAgreementConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonMarketplaceAgreementConfig to create AmazonMarketplaceAgreementClient");
            }

            return awsCredentials == null ?
                    new AmazonMarketplaceAgreementClient(serviceClientConfig) :
                    new AmazonMarketplaceAgreementClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
