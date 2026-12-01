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
using Amazon.Context.Model;

#pragma warning disable CS1570

namespace Amazon.Context
{
    /// <summary>
    /// <para>Interface for accessing Context</para>
    ///
    /// AWS Context is a service that connects to your data where it already lives and builds
    /// an agent context that maps your business: what your terms mean, how your numbers are
    /// calculated, and which rules apply. AI agents use an agent context to find and interpret
    /// the information they need. This API reference describes the operations that you use
    /// to connect data sources, create agent contexts, describe your data with ontologies,
    /// govern changes with curation policies and proposals, and search, traverse, query,
    /// or ask questions of an agent context.
    /// </summary>
    public partial interface IAmazonContext : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IContextPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts a curation proposal and applies its change to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptCurationProposal service method.</param>
        /// <returns>The response from the AcceptCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AcceptCurationProposal">REST API Reference for AcceptCurationProposal Operation</seealso>
        AcceptCurationProposalResponse AcceptCurationProposal(AcceptCurationProposalRequest request);
#endif

        /// <summary>
        /// Accepts a curation proposal and applies its change to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptCurationProposal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AcceptCurationProposal">REST API Reference for AcceptCurationProposal Operation</seealso>
        Task<AcceptCurationProposalResponse> AcceptCurationProposalAsync(AcceptCurationProposalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves ranked context from an agent context for a natural-language question, in
        /// a single response. Send the question as a user message in `messages` and read the
        /// ranked `retrievedContext`. AWS Context searches and traverses the agent context for
        /// you until it has gathered enough context or reaches `maxIterations`. Prefer this over
        /// SearchAgentContext when finding the context needs more than one search or hop. To
        /// stream progress and receive a generated answer, use AgenticRetrieveStream.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieve service method.</param>
        /// <returns>The response from the AgenticRetrieve service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieve">REST API Reference for AgenticRetrieve Operation</seealso>
        AgenticRetrieveResponse AgenticRetrieve(AgenticRetrieveRequest request);
#endif

        /// <summary>
        /// Retrieves ranked context from an agent context for a natural-language question, in
        /// a single response. Send the question as a user message in `messages` and read the
        /// ranked `retrievedContext`. AWS Context searches and traverses the agent context for
        /// you until it has gathered enough context or reaches `maxIterations`. Prefer this over
        /// SearchAgentContext when finding the context needs more than one search or hop. To
        /// stream progress and receive a generated answer, use AgenticRetrieveStream.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieve service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AgenticRetrieve service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieve">REST API Reference for AgenticRetrieve Operation</seealso>
        Task<AgenticRetrieveResponse> AgenticRetrieveAsync(AgenticRetrieveRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Answers a natural-language question against an agent context and streams the work
        /// as it happens. The response is an event stream that contains progress events while
        /// AWS Context searches the agent context, the answer in chunks as it is generated, and
        /// a final result. The final result contains the answer and the ranked retrieved context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieveStream service method.</param>
        /// <returns>The response from the AgenticRetrieveStream service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieveStream">REST API Reference for AgenticRetrieveStream Operation</seealso>
        AgenticRetrieveStreamResponse AgenticRetrieveStream(AgenticRetrieveStreamRequest request);
#endif

        /// <summary>
        /// Answers a natural-language question against an agent context and streams the work
        /// as it happens. The response is an event stream that contains progress events while
        /// AWS Context searches the agent context, the answer in chunks as it is generated, and
        /// a final result. The final result contains the answer and the ranked retrieved context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AgenticRetrieveStream service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AgenticRetrieveStream service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AgenticRetrieveStream">REST API Reference for AgenticRetrieveStream Operation</seealso>
        Task<AgenticRetrieveStreamResponse> AgenticRetrieveStreamAsync(AgenticRetrieveStreamRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Associates a curation policy with an agent context. The agent context enforces the
        /// policy's latest published version, including versions published later. Returns the
        /// association.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCurationPolicy service method.</param>
        /// <returns>The response from the AssociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AssociateCurationPolicy">REST API Reference for AssociateCurationPolicy Operation</seealso>
        AssociateCurationPolicyResponse AssociateCurationPolicy(AssociateCurationPolicyRequest request);
#endif

        /// <summary>
        /// Associates a curation policy with an agent context. The agent context enforces the
        /// policy's latest published version, including versions published later. Returns the
        /// association.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/AssociateCurationPolicy">REST API Reference for AssociateCurationPolicy Operation</seealso>
        Task<AssociateCurationPolicyResponse> AssociateCurationPolicyAsync(AssociateCurationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Cancels an ontology induction that is still <c>INDUCING</c>. The induction's status
        /// changes to <c>CANCELLED</c>, and no ontology is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelOntologyInduction service method.</param>
        /// <returns>The response from the CancelOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelOntologyInduction">REST API Reference for CancelOntologyInduction Operation</seealso>
        CancelOntologyInductionResponse CancelOntologyInduction(CancelOntologyInductionRequest request);
#endif

        /// <summary>
        /// Cancels an ontology induction that is still <c>INDUCING</c>. The induction's status
        /// changes to <c>CANCELLED</c>, and no ontology is created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelOntologyInduction">REST API Reference for CancelOntologyInduction Operation</seealso>
        Task<CancelOntologyInductionResponse> CancelOntologyInductionAsync(CancelOntologyInductionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a task that is <c>PENDING</c> or <c>IN_PROGRESS</c>. The task moves to <c>CANCELLING</c>,
        /// and then to <c>CANCELLED</c> when it stops. AWS Context keeps the change sets that
        /// the task already created. Canceling a <c>CANCELLED</c> task returns it unchanged.
        /// Canceling a <c>CANCELLING</c> task returns it unchanged, unless the task's work has
        /// already stopped, in which case the cancel completes and the task is returned as <c>CANCELLED</c>.
        /// Canceling a <c>COMPLETED</c> or <c>FAILED</c> task fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelTask service method.</param>
        /// <returns>The response from the CancelTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelTask">REST API Reference for CancelTask Operation</seealso>
        CancelTaskResponse CancelTask(CancelTaskRequest request);
#endif

        /// <summary>
        /// Cancels a task that is <c>PENDING</c> or <c>IN_PROGRESS</c>. The task moves to <c>CANCELLING</c>,
        /// and then to <c>CANCELLED</c> when it stops. AWS Context keeps the change sets that
        /// the task already created. Canceling a <c>CANCELLED</c> task returns it unchanged.
        /// Canceling a <c>CANCELLING</c> task returns it unchanged, unless the task's work has
        /// already stopped, in which case the cancel completes and the task is returned as <c>CANCELLED</c>.
        /// Canceling a <c>COMPLETED</c> or <c>FAILED</c> task fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CancelTask">REST API Reference for CancelTask Operation</seealso>
        Task<CancelTaskResponse> CancelTaskAsync(CancelTaskRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an agent context over one or more connections. Creation is asynchronous. GetAgentContext
        /// returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgentContext service method.</param>
        /// <returns>The response from the CreateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateAgentContext">REST API Reference for CreateAgentContext Operation</seealso>
        CreateAgentContextResponse CreateAgentContext(CreateAgentContextRequest request);
#endif

        /// <summary>
        /// Creates an agent context over one or more connections. Creation is asynchronous. GetAgentContext
        /// returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateAgentContext">REST API Reference for CreateAgentContext Operation</seealso>
        Task<CreateAgentContextResponse> CreateAgentContextAsync(CreateAgentContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Proposes a change to an agent context, as ChangeSetOperation items (the same items
        /// that ListChangeSetOperations returns), each setting one of <c>put</c>, <c>update</c>,
        /// or <c>delete</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateChangeSet service method.</param>
        /// <returns>The response from the CreateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateChangeSet">REST API Reference for CreateChangeSet Operation</seealso>
        CreateChangeSetResponse CreateChangeSet(CreateChangeSetRequest request);
#endif

        /// <summary>
        /// Proposes a change to an agent context, as ChangeSetOperation items (the same items
        /// that ListChangeSetOperations returns), each setting one of <c>put</c>, <c>update</c>,
        /// or <c>delete</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateChangeSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateChangeSet">REST API Reference for CreateChangeSet Operation</seealso>
        Task<CreateChangeSetResponse> CreateChangeSetAsync(CreateChangeSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a connection to a data source, such as an AWS Glue Data Catalog, an Amazon
        /// Bedrock knowledge base, or a third-party data catalog through an AWS Glue connection.
        /// GetConnection returns the connection's status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnection service method.</param>
        /// <returns>The response from the CreateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateConnection">REST API Reference for CreateConnection Operation</seealso>
        CreateConnectionResponse CreateConnection(CreateConnectionRequest request);
#endif

        /// <summary>
        /// Creates a connection to a data source, such as an AWS Glue Data Catalog, an Amazon
        /// Bedrock knowledge base, or a third-party data catalog through an AWS Glue connection.
        /// GetConnection returns the connection's status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateConnection">REST API Reference for CreateConnection Operation</seealso>
        Task<CreateConnectionResponse> CreateConnectionAsync(CreateConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a curation policy, which decides which changes to an agent context are held
        /// for review as curation proposals instead of applied automatically. The policy starts
        /// as an unpublished draft. The agent contexts associated with it enforce it once CreateCurationPolicyVersion
        /// publishes it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicy service method.</param>
        /// <returns>The response from the CreateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicy">REST API Reference for CreateCurationPolicy Operation</seealso>
        CreateCurationPolicyResponse CreateCurationPolicy(CreateCurationPolicyRequest request);
#endif

        /// <summary>
        /// Creates a curation policy, which decides which changes to an agent context are held
        /// for review as curation proposals instead of applied automatically. The policy starts
        /// as an unpublished draft. The agent contexts associated with it enforce it once CreateCurationPolicyVersion
        /// publishes it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicy">REST API Reference for CreateCurationPolicy Operation</seealso>
        Task<CreateCurationPolicyResponse> CreateCurationPolicyAsync(CreateCurationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Publishes a curation policy's working copy as a new, immutable version. The agent
        /// contexts associated with the policy start enforcing the new version. Returns the updated
        /// policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicyVersion service method.</param>
        /// <returns>The response from the CreateCurationPolicyVersion service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicyVersion">REST API Reference for CreateCurationPolicyVersion Operation</seealso>
        CreateCurationPolicyVersionResponse CreateCurationPolicyVersion(CreateCurationPolicyVersionRequest request);
#endif

        /// <summary>
        /// Publishes a curation policy's working copy as a new, immutable version. The agent
        /// contexts associated with the policy start enforcing the new version. Returns the updated
        /// policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCurationPolicyVersion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCurationPolicyVersion service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateCurationPolicyVersion">REST API Reference for CreateCurationPolicyVersion Operation</seealso>
        Task<CreateCurationPolicyVersionResponse> CreateCurationPolicyVersionAsync(CreateCurationPolicyVersionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates an ontology from an OWL ontology document. An ontology defines the types of
        /// nodes and edges in an agent context. Returns the new ontology's ID and ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOntology service method.</param>
        /// <returns>The response from the CreateOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateOntology">REST API Reference for CreateOntology Operation</seealso>
        CreateOntologyResponse CreateOntology(CreateOntologyRequest request);
#endif

        /// <summary>
        /// Creates an ontology from an OWL ontology document. An ontology defines the types of
        /// nodes and edges in an agent context. Returns the new ontology's ID and ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOntology service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/CreateOntology">REST API Reference for CreateOntology Operation</seealso>
        Task<CreateOntologyResponse> CreateOntologyAsync(CreateOntologyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an agent context. Deletion is asynchronous. An agent context that does not
        /// exist or is already being deleted returns ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAgentContext service method.</param>
        /// <returns>The response from the DeleteAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteAgentContext">REST API Reference for DeleteAgentContext Operation</seealso>
        DeleteAgentContextResponse DeleteAgentContext(DeleteAgentContextRequest request);
#endif

        /// <summary>
        /// Deletes an agent context. Deletion is asynchronous. An agent context that does not
        /// exist or is already being deleted returns ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteAgentContext">REST API Reference for DeleteAgentContext Operation</seealso>
        Task<DeleteAgentContextResponse> DeleteAgentContextAsync(DeleteAgentContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a connection. While any agent context still uses the connection, the request
        /// fails with <c>ConflictException</c>. Remove the connection from each agent context
        /// with UpdateAgentContext, and wait until AWS Context has removed the connection's data
        /// from the agent context, before you retry. For a <c>DATABRICKS</c> or <c>SNOWFLAKE</c>
        /// connection, <c>deletionMode</c> specifies whether AWS Context also deletes the AWS
        /// Glue connection. If the connection stays <c>DELETING</c>, call DeleteConnection again
        /// to finish the cleanup. Deleting a connection that doesn't exist or is already being
        /// deleted succeeds, so you can safely retry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnection service method.</param>
        /// <returns>The response from the DeleteConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteConnection">REST API Reference for DeleteConnection Operation</seealso>
        DeleteConnectionResponse DeleteConnection(DeleteConnectionRequest request);
#endif

        /// <summary>
        /// Deletes a connection. While any agent context still uses the connection, the request
        /// fails with <c>ConflictException</c>. Remove the connection from each agent context
        /// with UpdateAgentContext, and wait until AWS Context has removed the connection's data
        /// from the agent context, before you retry. For a <c>DATABRICKS</c> or <c>SNOWFLAKE</c>
        /// connection, <c>deletionMode</c> specifies whether AWS Context also deletes the AWS
        /// Glue connection. If the connection stays <c>DELETING</c>, call DeleteConnection again
        /// to finish the cleanup. Deleting a connection that doesn't exist or is already being
        /// deleted succeeds, so you can safely retry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteConnection">REST API Reference for DeleteConnection Operation</seealso>
        Task<DeleteConnectionResponse> DeleteConnectionAsync(DeleteConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a curation policy. While the policy is associated with any agent context,
        /// the request fails with <c>ConflictException</c>. Disassociate it with DisassociateCurationPolicy
        /// first. You can't delete a default policy that AWS Context created in your account:
        /// the request fails with <c>ConflictException</c>. Disassociate it instead. After the
        /// delete, GetCurationPolicy returns the policy with status <c>DELETED</c>, and ListCurationPolicies
        /// doesn't return it. Deleting a policy that is already deleted succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCurationPolicy service method.</param>
        /// <returns>The response from the DeleteCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteCurationPolicy">REST API Reference for DeleteCurationPolicy Operation</seealso>
        DeleteCurationPolicyResponse DeleteCurationPolicy(DeleteCurationPolicyRequest request);
#endif

        /// <summary>
        /// Deletes a curation policy. While the policy is associated with any agent context,
        /// the request fails with <c>ConflictException</c>. Disassociate it with DisassociateCurationPolicy
        /// first. You can't delete a default policy that AWS Context created in your account:
        /// the request fails with <c>ConflictException</c>. Disassociate it instead. After the
        /// delete, GetCurationPolicy returns the policy with status <c>DELETED</c>, and ListCurationPolicies
        /// doesn't return it. Deleting a policy that is already deleted succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteCurationPolicy">REST API Reference for DeleteCurationPolicy Operation</seealso>
        Task<DeleteCurationPolicyResponse> DeleteCurationPolicyAsync(DeleteCurationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an ontology that you own and all of its versions. You can't delete an AWS
        /// managed ontology. While an agent context maps the ontology, the request fails with
        /// <c>ConflictException</c>. Remove the ontology from the agent context's connection
        /// mappings with UpdateAgentContext first. If an agent context mapped the ontology in
        /// the last 5 minutes, the request also fails with <c>ConflictException</c>, and you
        /// can retry later. A <c>DRAFT</c> ontology that an induction created is deleted together
        /// with its induction. Deleting an ontology that is already deleted succeeds. AWS Context
        /// never reuses the ID of a deleted ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntology service method.</param>
        /// <returns>The response from the DeleteOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntology">REST API Reference for DeleteOntology Operation</seealso>
        DeleteOntologyResponse DeleteOntology(DeleteOntologyRequest request);
#endif

        /// <summary>
        /// Deletes an ontology that you own and all of its versions. You can't delete an AWS
        /// managed ontology. While an agent context maps the ontology, the request fails with
        /// <c>ConflictException</c>. Remove the ontology from the agent context's connection
        /// mappings with UpdateAgentContext first. If an agent context mapped the ontology in
        /// the last 5 minutes, the request also fails with <c>ConflictException</c>, and you
        /// can retry later. A <c>DRAFT</c> ontology that an induction created is deleted together
        /// with its induction. Deleting an ontology that is already deleted succeeds. AWS Context
        /// never reuses the ID of a deleted ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntology service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntology">REST API Reference for DeleteOntology Operation</seealso>
        Task<DeleteOntologyResponse> DeleteOntologyAsync(DeleteOntologyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an ontology induction. You can delete a <c>FAILED</c> or <c>CANCELLED</c>
        /// induction, or one whose ontology is <c>PUBLISHED</c> or was deleted after it was published.
        /// While the induction is <c>INDUCING</c>, or while its ontology is still a <c>DRAFT</c>,
        /// the request fails with <c>ConflictException</c>. To stop a running induction, call
        /// CancelOntologyInduction first. To delete a draft ontology and its induction together,
        /// call DeleteOntology. Deleting an induction doesn't change its published ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntologyInduction service method.</param>
        /// <returns>The response from the DeleteOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntologyInduction">REST API Reference for DeleteOntologyInduction Operation</seealso>
        DeleteOntologyInductionResponse DeleteOntologyInduction(DeleteOntologyInductionRequest request);
#endif

        /// <summary>
        /// Deletes an ontology induction. You can delete a <c>FAILED</c> or <c>CANCELLED</c>
        /// induction, or one whose ontology is <c>PUBLISHED</c> or was deleted after it was published.
        /// While the induction is <c>INDUCING</c>, or while its ontology is still a <c>DRAFT</c>,
        /// the request fails with <c>ConflictException</c>. To stop a running induction, call
        /// CancelOntologyInduction first. To delete a draft ontology and its induction together,
        /// call DeleteOntology. Deleting an induction doesn't change its published ontology.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteOntologyInduction">REST API Reference for DeleteOntologyInduction Operation</seealso>
        Task<DeleteOntologyInductionResponse> DeleteOntologyInductionAsync(DeleteOntologyInductionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes the resource-based policy from an agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourcePolicy service method.</param>
        /// <returns>The response from the DeleteResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteResourcePolicy">REST API Reference for DeleteResourcePolicy Operation</seealso>
        DeleteResourcePolicyResponse DeleteResourcePolicy(DeleteResourcePolicyRequest request);
#endif

        /// <summary>
        /// Removes the resource-based policy from an agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DeleteResourcePolicy">REST API Reference for DeleteResourcePolicy Operation</seealso>
        Task<DeleteResourcePolicyResponse> DeleteResourcePolicyAsync(DeleteResourcePolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates a curation policy from an agent context, so the agent context stops
        /// enforcing it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCurationPolicy service method.</param>
        /// <returns>The response from the DisassociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DisassociateCurationPolicy">REST API Reference for DisassociateCurationPolicy Operation</seealso>
        DisassociateCurationPolicyResponse DisassociateCurationPolicy(DisassociateCurationPolicyRequest request);
#endif

        /// <summary>
        /// Disassociates a curation policy from an agent context, so the agent context stops
        /// enforcing it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/DisassociateCurationPolicy">REST API Reference for DisassociateCurationPolicy Operation</seealso>
        Task<DisassociateCurationPolicyResponse> DisassociateCurationPolicyAsync(DisassociateCurationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Runs one read-only SQL query over the tables of a connection in an agent context,
        /// and returns the result as typed columns and rows. Use this to read structured data
        /// directly when you can write the query yourself. If the result's rows are larger than
        /// 5 MiB, the call fails with <c>ValidationException</c>. Add a <c>LIMIT</c> clause or
        /// select fewer columns.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ExecuteSql service method.</param>
        /// <returns>The response from the ExecuteSql service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ExecuteSql">REST API Reference for ExecuteSql Operation</seealso>
        ExecuteSqlResponse ExecuteSql(ExecuteSqlRequest request);
#endif

        /// <summary>
        /// Runs one read-only SQL query over the tables of a connection in an agent context,
        /// and returns the result as typed columns and rows. Use this to read structured data
        /// directly when you can write the query yourself. If the result's rows are larger than
        /// 5 MiB, the call fails with <c>ValidationException</c>. Add a <c>LIMIT</c> clause or
        /// select fewer columns.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ExecuteSql service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ExecuteSql service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ExecuteSql">REST API Reference for ExecuteSql Operation</seealso>
        Task<ExecuteSqlResponse> ExecuteSqlAsync(ExecuteSqlRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns an agent context's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentContext service method.</param>
        /// <returns>The response from the GetAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetAgentContext">REST API Reference for GetAgentContext Operation</seealso>
        GetAgentContextResponse GetAgentContext(GetAgentContextRequest request);
#endif

        /// <summary>
        /// Returns an agent context's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetAgentContext">REST API Reference for GetAgentContext Operation</seealso>
        Task<GetAgentContextResponse> GetAgentContextAsync(GetAgentContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns one change set's metadata: its <c>status</c> and the other fields of the change
        /// set, without its operations. To see what the change set wrote, list its operations
        /// with ListChangeSetOperations. For <c>changeSetId</c>, pass a change set's <c>id</c>
        /// from ListChangeSets.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChangeSet service method.</param>
        /// <returns>The response from the GetChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetChangeSet">REST API Reference for GetChangeSet Operation</seealso>
        GetChangeSetResponse GetChangeSet(GetChangeSetRequest request);
#endif

        /// <summary>
        /// Returns one change set's metadata: its <c>status</c> and the other fields of the change
        /// set, without its operations. To see what the change set wrote, list its operations
        /// with ListChangeSetOperations. For <c>changeSetId</c>, pass a change set's <c>id</c>
        /// from ListChangeSets.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChangeSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetChangeSet">REST API Reference for GetChangeSet Operation</seealso>
        Task<GetChangeSetResponse> GetChangeSetAsync(GetChangeSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a connection's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnection service method.</param>
        /// <returns>The response from the GetConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetConnection">REST API Reference for GetConnection Operation</seealso>
        GetConnectionResponse GetConnection(GetConnectionRequest request);
#endif

        /// <summary>
        /// Returns a connection's configuration and status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetConnection">REST API Reference for GetConnection Operation</seealso>
        Task<GetConnectionResponse> GetConnectionAsync(GetConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a curation policy's configuration, status, and policy document.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationPolicy service method.</param>
        /// <returns>The response from the GetCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationPolicy">REST API Reference for GetCurationPolicy Operation</seealso>
        GetCurationPolicyResponse GetCurationPolicy(GetCurationPolicyRequest request);
#endif

        /// <summary>
        /// Returns a curation policy's configuration, status, and policy document.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationPolicy">REST API Reference for GetCurationPolicy Operation</seealso>
        Task<GetCurationPolicyResponse> GetCurationPolicyAsync(GetCurationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a curation proposal and a summary of the change that it holds for review.
        /// ListChangeSetOperations returns the change's individual operations.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationProposal service method.</param>
        /// <returns>The response from the GetCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationProposal">REST API Reference for GetCurationProposal Operation</seealso>
        GetCurationProposalResponse GetCurationProposal(GetCurationProposalRequest request);
#endif

        /// <summary>
        /// Returns a curation proposal and a summary of the change that it holds for review.
        /// ListChangeSetOperations returns the change's individual operations.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCurationProposal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetCurationProposal">REST API Reference for GetCurationProposal Operation</seealso>
        Task<GetCurationProposalResponse> GetCurationProposalAsync(GetCurationProposalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns an ontology's status and one of its versions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntology service method.</param>
        /// <returns>The response from the GetOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntology">REST API Reference for GetOntology Operation</seealso>
        GetOntologyResponse GetOntology(GetOntologyRequest request);
#endif

        /// <summary>
        /// Returns an ontology's status and one of its versions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntology service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOntology service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntology">REST API Reference for GetOntology Operation</seealso>
        Task<GetOntologyResponse> GetOntologyAsync(GetOntologyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns an ontology induction's status, and, once it is a draft, the ontology it created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntologyInduction service method.</param>
        /// <returns>The response from the GetOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntologyInduction">REST API Reference for GetOntologyInduction Operation</seealso>
        GetOntologyInductionResponse GetOntologyInduction(GetOntologyInductionRequest request);
#endif

        /// <summary>
        /// Returns an ontology induction's status, and, once it is a draft, the ontology it created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetOntologyInduction">REST API Reference for GetOntologyInduction Operation</seealso>
        Task<GetOntologyInductionResponse> GetOntologyInductionAsync(GetOntologyInductionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the resource-based policy attached to an agent context, with its revision
        /// ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        GetResourcePolicyResponse GetResourcePolicy(GetResourcePolicyRequest request);
#endif

        /// <summary>
        /// Returns the resource-based policy attached to an agent context, with its revision
        /// ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetResourcePolicy">REST API Reference for GetResourcePolicy Operation</seealso>
        Task<GetResourcePolicyResponse> GetResourcePolicyAsync(GetResourcePolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns a task's configuration, status, and results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <returns>The response from the GetTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        GetTaskResponse GetTask(GetTaskRequest request);
#endif

        /// <summary>
        /// Returns a task's configuration, status, and results.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        Task<GetTaskResponse> GetTaskAsync(GetTaskRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the agent contexts in your account. A page can hold fewer items than <c>maxResults</c>,
        /// or none, and still return a <c>nextToken</c>. Keep paging until <c>nextToken</c> is
        /// absent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgentContexts service method.</param>
        /// <returns>The response from the ListAgentContexts service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListAgentContexts">REST API Reference for ListAgentContexts Operation</seealso>
        ListAgentContextsResponse ListAgentContexts(ListAgentContextsRequest request);
#endif

        /// <summary>
        /// Lists the agent contexts in your account. A page can hold fewer items than <c>maxResults</c>,
        /// or none, and still return a <c>nextToken</c>. Keep paging until <c>nextToken</c> is
        /// absent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAgentContexts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAgentContexts service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListAgentContexts">REST API Reference for ListAgentContexts Operation</seealso>
        Task<ListAgentContextsResponse> ListAgentContextsAsync(ListAgentContextsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns what one change set wrote: every operation it holds (the nodes and relationships
        /// it adds, updates, or deletes), one page at a time, in order. This is the only read
        /// that returns a change set's contents.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSetOperations service method.</param>
        /// <returns>The response from the ListChangeSetOperations service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSetOperations">REST API Reference for ListChangeSetOperations Operation</seealso>
        ListChangeSetOperationsResponse ListChangeSetOperations(ListChangeSetOperationsRequest request);
#endif

        /// <summary>
        /// Returns what one change set wrote: every operation it holds (the nodes and relationships
        /// it adds, updates, or deletes), one page at a time, in order. This is the only read
        /// that returns a change set's contents.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSetOperations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListChangeSetOperations service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSetOperations">REST API Reference for ListChangeSetOperations Operation</seealso>
        Task<ListChangeSetOperationsResponse> ListChangeSetOperationsAsync(ListChangeSetOperationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists an agent context's change sets that have the specified <c>status</c>, newest
        /// first. Each item is a summary of the change set, without its operations. To see what
        /// a change set wrote, call ListChangeSetOperations with its <c>id</c> as <c>changeSetId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSets service method.</param>
        /// <returns>The response from the ListChangeSets service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSets">REST API Reference for ListChangeSets Operation</seealso>
        ListChangeSetsResponse ListChangeSets(ListChangeSetsRequest request);
#endif

        /// <summary>
        /// Lists an agent context's change sets that have the specified <c>status</c>, newest
        /// first. Each item is a summary of the change set, without its operations. To see what
        /// a change set wrote, call ListChangeSetOperations with its <c>id</c> as <c>changeSetId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChangeSets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListChangeSets service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListChangeSets">REST API Reference for ListChangeSets Operation</seealso>
        Task<ListChangeSetsResponse> ListChangeSetsAsync(ListChangeSetsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the connections in your account, most recently updated first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnections service method.</param>
        /// <returns>The response from the ListConnections service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListConnections">REST API Reference for ListConnections Operation</seealso>
        ListConnectionsResponse ListConnections(ListConnectionsRequest request);
#endif

        /// <summary>
        /// Lists the connections in your account, most recently updated first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnections service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConnections service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListConnections">REST API Reference for ListConnections Operation</seealso>
        Task<ListConnectionsResponse> ListConnectionsAsync(ListConnectionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the curation policies in your account, or the ones associated with an agent
        /// context. Each item is a summary without the policy document. GetCurationPolicy returns
        /// the document. If <c>agentContextId</c> doesn't name an agent context in your account,
        /// the operation returns an empty page instead of an error.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationPolicies service method.</param>
        /// <returns>The response from the ListCurationPolicies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationPolicies">REST API Reference for ListCurationPolicies Operation</seealso>
        ListCurationPoliciesResponse ListCurationPolicies(ListCurationPoliciesRequest request);
#endif

        /// <summary>
        /// Lists the curation policies in your account, or the ones associated with an agent
        /// context. Each item is a summary without the policy document. GetCurationPolicy returns
        /// the document. If <c>agentContextId</c> doesn't name an agent context in your account,
        /// the operation returns an empty page instead of an error.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCurationPolicies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationPolicies">REST API Reference for ListCurationPolicies Operation</seealso>
        Task<ListCurationPoliciesResponse> ListCurationPoliciesAsync(ListCurationPoliciesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists an agent context's curation proposals, newest first. A curation proposal holds
        /// a change to the agent context for review.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationProposals service method.</param>
        /// <returns>The response from the ListCurationProposals service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationProposals">REST API Reference for ListCurationProposals Operation</seealso>
        ListCurationProposalsResponse ListCurationProposals(ListCurationProposalsRequest request);
#endif

        /// <summary>
        /// Lists an agent context's curation proposals, newest first. A curation proposal holds
        /// a change to the agent context for review.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCurationProposals service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCurationProposals service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListCurationProposals">REST API Reference for ListCurationProposals Operation</seealso>
        Task<ListCurationProposalsResponse> ListCurationProposalsAsync(ListCurationProposalsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the ontologies in your account, with the status of each.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologies service method.</param>
        /// <returns>The response from the ListOntologies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologies">REST API Reference for ListOntologies Operation</seealso>
        ListOntologiesResponse ListOntologies(ListOntologiesRequest request);
#endif

        /// <summary>
        /// Lists the ontologies in your account, with the status of each.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOntologies service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologies">REST API Reference for ListOntologies Operation</seealso>
        Task<ListOntologiesResponse> ListOntologiesAsync(ListOntologiesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the ontology inductions in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologyInductions service method.</param>
        /// <returns>The response from the ListOntologyInductions service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologyInductions">REST API Reference for ListOntologyInductions Operation</seealso>
        ListOntologyInductionsResponse ListOntologyInductions(ListOntologyInductionsRequest request);
#endif

        /// <summary>
        /// Lists the ontology inductions in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOntologyInductions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOntologyInductions service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListOntologyInductions">REST API Reference for ListOntologyInductions Operation</seealso>
        Task<ListOntologyInductionsResponse> ListOntologyInductionsAsync(ListOntologyInductionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the tags on an agent context, connection, curation policy, customer-owned
        /// ontology, or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Returns the tags on an agent context, connection, curation policy, customer-owned
        /// ontology, or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists an agent context's tasks, newest first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <returns>The response from the ListTasks service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        ListTasksResponse ListTasks(ListTasksRequest request);
#endif

        /// <summary>
        /// Lists an agent context's tasks, newest first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTasks service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        Task<ListTasksResponse> ListTasksAsync(ListTasksRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Attaches a resource-based policy to an agent context, or replaces the one it has.
        /// The policy controls which other accounts can call operations on the agent context.
        /// Returns the policy's revision ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutResourcePolicy service method.</param>
        /// <returns>The response from the PutResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutResourcePolicy">REST API Reference for PutResourcePolicy Operation</seealso>
        PutResourcePolicyResponse PutResourcePolicy(PutResourcePolicyRequest request);
#endif

        /// <summary>
        /// Attaches a resource-based policy to an agent context, or replaces the one it has.
        /// The policy controls which other accounts can call operations on the agent context.
        /// Returns the policy's revision ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutResourcePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutResourcePolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutResourcePolicy">REST API Reference for PutResourcePolicy Operation</seealso>
        Task<PutResourcePolicyResponse> PutResourcePolicyAsync(PutResourcePolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Submits an agent's execution traces so that AWS Context can extract reusable knowledge
        /// and skills from them. Call it when an agent finishes a task or session that is worth
        /// learning from. In <c>agentContextArns</c>, name the agent contexts that the traces
        /// are about. AWS Context analyzes the traces for each of them.
        /// 
        ///  
        /// <para>
        /// Each <c>traceDocuments</c> entry is one raw trace document in the trace schema that
        /// <c>format</c> selects. You can send 1–100 documents per call. Each document can be
        /// up to 5 MiB before encoding. If you use an AWS SDK, pass each document's raw bytes.
        /// If you call PutTrace through the agent context's MCP server or another JSON client,
        /// send each document as a base64-encoded string. To send a larger trace, split it across
        /// calls that share a <c>sessionId</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>sessionId</c> groups related calls into one session. If you omit it, AWS Context
        /// generates one and returns it in the response so that you can reuse it.
        /// </para>
        ///  
        /// <para>
        /// Each agent context can hold up to 100,000 trace documents. If a request would exceed
        /// this quota, it fails with <c>ServiceQuotaExceededException</c>, and AWS Context stores
        /// no documents. If a request fails for any other reason, AWS Context might have stored
        /// some of its documents. To store the rest without duplicates, retry with the same <c>clientToken</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTrace service method.</param>
        /// <returns>The response from the PutTrace service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutTrace">REST API Reference for PutTrace Operation</seealso>
        PutTraceResponse PutTrace(PutTraceRequest request);
#endif

        /// <summary>
        /// Submits an agent's execution traces so that AWS Context can extract reusable knowledge
        /// and skills from them. Call it when an agent finishes a task or session that is worth
        /// learning from. In <c>agentContextArns</c>, name the agent contexts that the traces
        /// are about. AWS Context analyzes the traces for each of them.
        /// 
        ///  
        /// <para>
        /// Each <c>traceDocuments</c> entry is one raw trace document in the trace schema that
        /// <c>format</c> selects. You can send 1–100 documents per call. Each document can be
        /// up to 5 MiB before encoding. If you use an AWS SDK, pass each document's raw bytes.
        /// If you call PutTrace through the agent context's MCP server or another JSON client,
        /// send each document as a base64-encoded string. To send a larger trace, split it across
        /// calls that share a <c>sessionId</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>sessionId</c> groups related calls into one session. If you omit it, AWS Context
        /// generates one and returns it in the response so that you can reuse it.
        /// </para>
        ///  
        /// <para>
        /// Each agent context can hold up to 100,000 trace documents. If a request would exceed
        /// this quota, it fails with <c>ServiceQuotaExceededException</c>, and AWS Context stores
        /// no documents. If a request fails for any other reason, AWS Context might have stored
        /// some of its documents. To store the rest without duplicates, retry with the same <c>clientToken</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTrace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTrace service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/PutTrace">REST API Reference for PutTrace Operation</seealso>
        Task<PutTraceResponse> PutTraceAsync(PutTraceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Rejects a curation proposal. Its change is not applied to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectCurationProposal service method.</param>
        /// <returns>The response from the RejectCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/RejectCurationProposal">REST API Reference for RejectCurationProposal Operation</seealso>
        RejectCurationProposalResponse RejectCurationProposal(RejectCurationProposalRequest request);
#endif

        /// <summary>
        /// Rejects a curation proposal. Its change is not applied to the agent context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectCurationProposal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectCurationProposal service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/RejectCurationProposal">REST API Reference for RejectCurationProposal Operation</seealso>
        Task<RejectCurationProposalResponse> RejectCurationProposalAsync(RejectCurationProposalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Searches an agent context for entities matching a query. Returns ranked entities with
        /// relevance scores and metadata. To see the edges around a result node, pass its node
        /// ID to TraverseAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgentContext service method.</param>
        /// <returns>The response from the SearchAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/SearchAgentContext">REST API Reference for SearchAgentContext Operation</seealso>
        SearchAgentContextResponse SearchAgentContext(SearchAgentContextRequest request);
#endif

        /// <summary>
        /// Searches an agent context for entities matching a query. Returns ranked entities with
        /// relevance scores and metadata. To see the edges around a result node, pass its node
        /// ID to TraverseAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SearchAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SearchAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/SearchAgentContext">REST API Reference for SearchAgentContext Operation</seealso>
        Task<SearchAgentContextResponse> SearchAgentContextAsync(SearchAgentContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts an ontology induction, which induces a draft ontology from the documents that
        /// you provide. The induction runs asynchronously. To get its status, call GetOntologyInduction.
        /// When the induction's status is <c>DRAFT</c>, AWS Context has created the ontology
        /// as a <c>DRAFT</c>: GetOntologyInduction returns the ontology's ID, and GetOntology
        /// returns the draft. To publish the draft, use the AWS Context console. Because AWS
        /// Context creates the ontology on your behalf, you need <c>context:CreateOntology</c>
        /// permission in addition to <c>context:StartOntologyInduction</c>. If you specify tags,
        /// you also need <c>context:TagResource</c> permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartOntologyInduction service method.</param>
        /// <returns>The response from the StartOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartOntologyInduction">REST API Reference for StartOntologyInduction Operation</seealso>
        StartOntologyInductionResponse StartOntologyInduction(StartOntologyInductionRequest request);
#endif

        /// <summary>
        /// Starts an ontology induction, which induces a draft ontology from the documents that
        /// you provide. The induction runs asynchronously. To get its status, call GetOntologyInduction.
        /// When the induction's status is <c>DRAFT</c>, AWS Context has created the ontology
        /// as a <c>DRAFT</c>: GetOntologyInduction returns the ontology's ID, and GetOntology
        /// returns the draft. To publish the draft, use the AWS Context console. Because AWS
        /// Context creates the ontology on your behalf, you need <c>context:CreateOntology</c>
        /// permission in addition to <c>context:StartOntologyInduction</c>. If you specify tags,
        /// you also need <c>context:TagResource</c> permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartOntologyInduction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartOntologyInduction service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartOntologyInduction">REST API Reference for StartOntologyInduction Operation</seealso>
        Task<StartOntologyInductionResponse> StartOntologyInductionAsync(StartOntologyInductionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a task that imports a data dictionary, verified queries, or ontologies into
        /// an agent context. The task runs asynchronously and records the changes it makes as
        /// change sets. GetTask returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTask service method.</param>
        /// <returns>The response from the StartTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartTask">REST API Reference for StartTask Operation</seealso>
        StartTaskResponse StartTask(StartTaskRequest request);
#endif

        /// <summary>
        /// Starts a task that imports a data dictionary, verified queries, or ontologies into
        /// an agent context. The task runs asynchronously and records the changes it makes as
        /// change sets. GetTask returns its status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTask service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/StartTask">REST API Reference for StartTask Operation</seealso>
        Task<StartTaskResponse> StartTaskAsync(StartTaskRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds tags to an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the neighbors of a seed node in an agent context, each with its properties,
        /// hop distance, and the edges that connect it to the seed. To get the seed node ID,
        /// call SearchAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TraverseAgentContext service method.</param>
        /// <returns>The response from the TraverseAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TraverseAgentContext">REST API Reference for TraverseAgentContext Operation</seealso>
        TraverseAgentContextResponse TraverseAgentContext(TraverseAgentContextRequest request);
#endif

        /// <summary>
        /// Returns the neighbors of a seed node in an agent context, each with its properties,
        /// hop distance, and the edges that connect it to the seed. To get the seed node ID,
        /// call SearchAgentContext.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TraverseAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TraverseAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/TraverseAgentContext">REST API Reference for TraverseAgentContext Operation</seealso>
        Task<TraverseAgentContextResponse> TraverseAgentContextAsync(TraverseAgentContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes tags from an agent context, connection, curation policy, customer-owned ontology,
        /// or ontology induction.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an agent context's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAgentContext service method.</param>
        /// <returns>The response from the UpdateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateAgentContext">REST API Reference for UpdateAgentContext Operation</seealso>
        UpdateAgentContextResponse UpdateAgentContext(UpdateAgentContextRequest request);
#endif

        /// <summary>
        /// Updates an agent context's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAgentContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAgentContext service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateAgentContext">REST API Reference for UpdateAgentContext Operation</seealso>
        Task<UpdateAgentContextResponse> UpdateAgentContextAsync(UpdateAgentContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Drops operations from a change set that is held for curator review. Returns the updated
        /// change set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateChangeSet service method.</param>
        /// <returns>The response from the UpdateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateChangeSet">REST API Reference for UpdateChangeSet Operation</seealso>
        UpdateChangeSetResponse UpdateChangeSet(UpdateChangeSetRequest request);
#endif

        /// <summary>
        /// Drops operations from a change set that is held for curator review. Returns the updated
        /// change set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateChangeSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateChangeSet service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateChangeSet">REST API Reference for UpdateChangeSet Operation</seealso>
        Task<UpdateChangeSetResponse> UpdateChangeSetAsync(UpdateChangeSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a connection's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnection service method.</param>
        /// <returns>The response from the UpdateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateConnection">REST API Reference for UpdateConnection Operation</seealso>
        UpdateConnectionResponse UpdateConnection(UpdateConnectionRequest request);
#endif

        /// <summary>
        /// Updates a connection's configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateConnection service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota. Check the quota that <c>quotaCode</c> names,
        /// reduce your usage, and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateConnection">REST API Reference for UpdateConnection Operation</seealso>
        Task<UpdateConnectionResponse> UpdateConnectionAsync(UpdateConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a curation policy's working copy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCurationPolicy service method.</param>
        /// <returns>The response from the UpdateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateCurationPolicy">REST API Reference for UpdateCurationPolicy Operation</seealso>
        UpdateCurationPolicyResponse UpdateCurationPolicy(UpdateCurationPolicyRequest request);
#endif

        /// <summary>
        /// Updates a curation policy's working copy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCurationPolicy service method, as returned by Context.</returns>
        /// <exception cref="Amazon.Context.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this operation. Verify that you have permission
        /// to perform the operation on the resource.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Check the resource's
        /// current state before you retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.InternalServerException">
        /// The request failed because of an internal error. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ResourceNotFoundException">
        /// The specified resource was not found. Check that the ID is correct and that the resource
        /// exists in your account and Region.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ThrottlingException">
        /// The request was denied because it exceeded a request rate quota. Wait, then retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.Context.Model.ValidationException">
        /// The input fails to satisfy the constraints of the operation. Correct the input before
        /// you retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/context-2022-07-26/UpdateCurationPolicy">REST API Reference for UpdateCurationPolicy Operation</seealso>
        Task<UpdateCurationPolicyResponse> UpdateCurationPolicyAsync(UpdateCurationPolicyRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonContextConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonContextConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonContextConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonContextConfig to create AmazonContextClient");
            }

            return awsCredentials == null ?
                    new AmazonContextClient(serviceClientConfig) :
                    new AmazonContextClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
