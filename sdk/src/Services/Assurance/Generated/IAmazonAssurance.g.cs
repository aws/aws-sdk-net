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
using Amazon.Assurance.Model;

#pragma warning disable CS1570

namespace Amazon.Assurance
{
    /// <summary>
    /// <para>Interface for accessing Assurance</para>
    ///
    /// AWS Assurance is a compliance service that helps you achieve and maintain compliance
    /// with security and governance frameworks by discovering in-scope resources, running
    /// assessments against framework controls, capturing evidence, and tracking remediation
    /// tasks.
    /// </summary>
    public partial interface IAmazonAssurance : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IAssurancePaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts a pending invitation to connect your account to an environment. To use this
        /// operation, you must have permission to call <c>iam:CreateServiceLinkedRole</c>.
        /// 
        ///  
        /// <para>
        /// The invitation becomes ACTIVE when AWS Assurance can assume its service-linked role
        /// in your account. If AWS Assurance can't create or assume the role, the request fails
        /// and the invitation stays PENDING.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptInvitation service method.</param>
        /// <returns>The response from the AcceptInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AcceptInvitation">REST API Reference for AcceptInvitation Operation</seealso>
        AcceptInvitationResponse AcceptInvitation(AcceptInvitationRequest request);
#endif

        /// <summary>
        /// Accepts a pending invitation to connect your account to an environment. To use this
        /// operation, you must have permission to call <c>iam:CreateServiceLinkedRole</c>.
        /// 
        ///  
        /// <para>
        /// The invitation becomes ACTIVE when AWS Assurance can assume its service-linked role
        /// in your account. If AWS Assurance can't create or assume the role, the request fails
        /// and the invitation stays PENDING.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AcceptInvitation">REST API Reference for AcceptInvitation Operation</seealso>
        Task<AcceptInvitationResponse> AcceptInvitationAsync(AcceptInvitationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Assigns a permission set to a principal with optional scopes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssignPermissionSet service method.</param>
        /// <returns>The response from the AssignPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AssignPermissionSet">REST API Reference for AssignPermissionSet Operation</seealso>
        AssignPermissionSetResponse AssignPermissionSet(AssignPermissionSetRequest request);
#endif

        /// <summary>
        /// Assigns a permission set to a principal with optional scopes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssignPermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssignPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AssignPermissionSet">REST API Reference for AssignPermissionSet Operation</seealso>
        Task<AssignPermissionSetResponse> AssignPermissionSetAsync(AssignPermissionSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple comments in a single request. Use it instead of calling <c>GetComment</c>
        /// for each comment. If the operation can't return a comment, it lists the comment in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetComment service method.</param>
        /// <returns>The response from the BatchGetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetComment">REST API Reference for BatchGetComment Operation</seealso>
        BatchGetCommentResponse BatchGetComment(BatchGetCommentRequest request);
#endif

        /// <summary>
        /// Retrieves multiple comments in a single request. Use it instead of calling <c>GetComment</c>
        /// for each comment. If the operation can't return a comment, it lists the comment in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetComment">REST API Reference for BatchGetComment Operation</seealso>
        Task<BatchGetCommentResponse> BatchGetCommentAsync(BatchGetCommentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple controls in a single request. Use it instead of calling <c>GetControl</c>
        /// for each control. If the operation can't return a control, it lists the control in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetControl service method.</param>
        /// <returns>The response from the BatchGetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetControl">REST API Reference for BatchGetControl Operation</seealso>
        BatchGetControlResponse BatchGetControl(BatchGetControlRequest request);
#endif

        /// <summary>
        /// Retrieves multiple controls in a single request. Use it instead of calling <c>GetControl</c>
        /// for each control. If the operation can't return a control, it lists the control in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetControl">REST API Reference for BatchGetControl Operation</seealso>
        Task<BatchGetControlResponse> BatchGetControlAsync(BatchGetControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple tasks in a single request. Use it instead of calling <c>GetTask</c>
        /// for each task. If the operation can't return a task, it lists the task in <c>errors</c>
        /// and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetTask service method.</param>
        /// <returns>The response from the BatchGetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetTask">REST API Reference for BatchGetTask Operation</seealso>
        BatchGetTaskResponse BatchGetTask(BatchGetTaskRequest request);
#endif

        /// <summary>
        /// Retrieves multiple tasks in a single request. Use it instead of calling <c>GetTask</c>
        /// for each task. If the operation can't return a task, it lists the task in <c>errors</c>
        /// and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetTask">REST API Reference for BatchGetTask Operation</seealso>
        Task<BatchGetTaskResponse> BatchGetTaskAsync(BatchGetTaskRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a streaming chat turn with the AWS Assurance agent. Returns an event stream
        /// of chat events, including chunks, tool calls, and errors.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Chat service method.</param>
        /// <returns>The response from the Chat service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/Chat">REST API Reference for Chat Operation</seealso>
        ChatResponse Chat(ChatRequest request);
#endif

        /// <summary>
        /// Starts a streaming chat turn with the AWS Assurance agent. Returns an event stream
        /// of chat events, including chunks, tool calls, and errors.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Chat service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the Chat service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/Chat">REST API Reference for Chat Operation</seealso>
        Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds a new comment to a specific control.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateComment service method.</param>
        /// <returns>The response from the CreateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateComment">REST API Reference for CreateComment Operation</seealso>
        CreateCommentResponse CreateComment(CreateCommentRequest request);
#endif

        /// <summary>
        /// Adds a new comment to a specific control.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateComment">REST API Reference for CreateComment Operation</seealso>
        Task<CreateCommentResponse> CreateCommentAsync(CreateCommentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a leaf control, which is a control with no child controls, in a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControl service method.</param>
        /// <returns>The response from the CreateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControl">REST API Reference for CreateControl Operation</seealso>
        CreateControlResponse CreateControl(CreateControlRequest request);
#endif

        /// <summary>
        /// Creates a leaf control, which is a control with no child controls, in a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControl">REST API Reference for CreateControl Operation</seealso>
        Task<CreateControlResponse> CreateControlAsync(CreateControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a control group within a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControlGroup service method.</param>
        /// <returns>The response from the CreateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControlGroup">REST API Reference for CreateControlGroup Operation</seealso>
        CreateControlGroupResponse CreateControlGroup(CreateControlGroupRequest request);
#endif

        /// <summary>
        /// Creates a control group within a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControlGroup">REST API Reference for CreateControlGroup Operation</seealso>
        Task<CreateControlGroupResponse> CreateControlGroupAsync(CreateControlGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new governance environment with the specified name and service role. If
        /// you provide <c>identityStore</c>, AWS Assurance creates an IAM Identity Center managed
        /// application for the environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <returns>The response from the CreateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        CreateEnvironmentResponse CreateEnvironment(CreateEnvironmentRequest request);
#endif

        /// <summary>
        /// Creates a new governance environment with the specified name and service role. If
        /// you provide <c>identityStore</c>, AWS Assurance creates an IAM Identity Center managed
        /// application for the environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        Task<CreateEnvironmentResponse> CreateEnvironmentAsync(CreateEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a connection between a governance environment and an evidence source. Specify
        /// the source in <c>providerConfig</c>.
        /// 
        ///  
        /// <para>
        /// If you call this operation again for a source that is already connected, AWS Assurance
        /// returns the current status of the connection and doesn't create a second one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironmentConnection service method.</param>
        /// <returns>The response from the CreateEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironmentConnection">REST API Reference for CreateEnvironmentConnection Operation</seealso>
        CreateEnvironmentConnectionResponse CreateEnvironmentConnection(CreateEnvironmentConnectionRequest request);
#endif

        /// <summary>
        /// Creates a connection between a governance environment and an evidence source. Specify
        /// the source in <c>providerConfig</c>.
        /// 
        ///  
        /// <para>
        /// If you call this operation again for a source that is already connected, AWS Assurance
        /// returns the current status of the connection and doesn't create a second one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironmentConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironmentConnection">REST API Reference for CreateEnvironmentConnection Operation</seealso>
        Task<CreateEnvironmentConnectionResponse> CreateEnvironmentConnectionAsync(CreateEnvironmentConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a custom framework. The framework name must not start with <c>AWS:</c>. New
        /// frameworks are created in <c>PENDING</c> status. Use <c>PublishFramework</c> to make
        /// them <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateFramework service method.</param>
        /// <returns>The response from the CreateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateFramework">REST API Reference for CreateFramework Operation</seealso>
        CreateFrameworkResponse CreateFramework(CreateFrameworkRequest request);
#endif

        /// <summary>
        /// Creates a custom framework. The framework name must not start with <c>AWS:</c>. New
        /// frameworks are created in <c>PENDING</c> status. Use <c>PublishFramework</c> to make
        /// them <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateFramework">REST API Reference for CreateFramework Operation</seealso>
        Task<CreateFrameworkResponse> CreateFrameworkAsync(CreateFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a pending invitation for a customer account to connect to an environment.
        /// Call this operation from the account that owns the environment.
        /// 
        ///  
        /// <para>
        /// At most one non-terminal (PENDING or ACTIVE) invitation can exist per <c>(environment,
        /// inviteeAccountId)</c> pair. If you call this operation when a non-terminal invitation
        /// already exists, the service returns <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInvitation service method.</param>
        /// <returns>The response from the CreateInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateInvitation">REST API Reference for CreateInvitation Operation</seealso>
        CreateInvitationResponse CreateInvitation(CreateInvitationRequest request);
#endif

        /// <summary>
        /// Creates a pending invitation for a customer account to connect to an environment.
        /// Call this operation from the account that owns the environment.
        /// 
        ///  
        /// <para>
        /// At most one non-terminal (PENDING or ACTIVE) invitation can exist per <c>(environment,
        /// inviteeAccountId)</c> pair. If you call this operation when a non-terminal invitation
        /// already exists, the service returns <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateInvitation">REST API Reference for CreateInvitation Operation</seealso>
        Task<CreateInvitationResponse> CreateInvitationAsync(CreateInvitationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new permission set in the environment. Returns the identifier the service
        /// assigned to it; retrieve its attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePermissionSet service method.</param>
        /// <returns>The response from the CreatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreatePermissionSet">REST API Reference for CreatePermissionSet Operation</seealso>
        CreatePermissionSetResponse CreatePermissionSet(CreatePermissionSetRequest request);
#endif

        /// <summary>
        /// Creates a new permission set in the environment. Returns the identifier the service
        /// assigned to it; retrieve its attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreatePermissionSet">REST API Reference for CreatePermissionSet Operation</seealso>
        Task<CreatePermissionSetResponse> CreatePermissionSetAsync(CreatePermissionSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new project with a list of resources in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProject service method.</param>
        /// <returns>The response from the CreateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateProject">REST API Reference for CreateProject Operation</seealso>
        CreateProjectResponse CreateProject(CreateProjectRequest request);
#endif

        /// <summary>
        /// Creates a new project with a list of resources in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateProject">REST API Reference for CreateProject Operation</seealso>
        Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteComment service method.</param>
        /// <returns>The response from the DeleteComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteComment">REST API Reference for DeleteComment Operation</seealso>
        DeleteCommentResponse DeleteComment(DeleteCommentRequest request);
#endif

        /// <summary>
        /// Deletes a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteComment">REST API Reference for DeleteComment Operation</seealso>
        Task<DeleteCommentResponse> DeleteCommentAsync(DeleteCommentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom control. The operation also removes any associated evaluation metadata
        /// (control intents and workflow type).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControl service method.</param>
        /// <returns>The response from the DeleteControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControl">REST API Reference for DeleteControl Operation</seealso>
        DeleteControlResponse DeleteControl(DeleteControlRequest request);
#endif

        /// <summary>
        /// Deletes a custom control. The operation also removes any associated evaluation metadata
        /// (control intents and workflow type).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControl">REST API Reference for DeleteControl Operation</seealso>
        Task<DeleteControlResponse> DeleteControlAsync(DeleteControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a control group. The group must be empty (no child controls) before you delete
        /// it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControlGroup service method.</param>
        /// <returns>The response from the DeleteControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControlGroup">REST API Reference for DeleteControlGroup Operation</seealso>
        DeleteControlGroupResponse DeleteControlGroup(DeleteControlGroupRequest request);
#endif

        /// <summary>
        /// Deletes a control group. The group must be empty (no child controls) before you delete
        /// it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControlGroup">REST API Reference for DeleteControlGroup Operation</seealso>
        Task<DeleteControlGroupResponse> DeleteControlGroupAsync(DeleteControlGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        DeleteEnvironmentResponse DeleteEnvironment(DeleteEnvironmentRequest request);
#endif

        /// <summary>
        /// Deletes a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        Task<DeleteEnvironmentResponse> DeleteEnvironmentAsync(DeleteEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a connection from a governance environment. Specify the connection in <c>providerConfig</c>.
        /// Deleting a connection doesn't delete any evidence.
        /// 
        ///  
        /// <para>
        /// If the connection doesn't exist, the operation succeeds without returning an error.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironmentConnection service method.</param>
        /// <returns>The response from the DeleteEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironmentConnection">REST API Reference for DeleteEnvironmentConnection Operation</seealso>
        DeleteEnvironmentConnectionResponse DeleteEnvironmentConnection(DeleteEnvironmentConnectionRequest request);
#endif

        /// <summary>
        /// Deletes a connection from a governance environment. Specify the connection in <c>providerConfig</c>.
        /// Deleting a connection doesn't delete any evidence.
        /// 
        ///  
        /// <para>
        /// If the connection doesn't exist, the operation succeeds without returning an error.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironmentConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironmentConnection">REST API Reference for DeleteEnvironmentConnection Operation</seealso>
        Task<DeleteEnvironmentConnectionResponse> DeleteEnvironmentConnectionAsync(DeleteEnvironmentConnectionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEvidence service method.</param>
        /// <returns>The response from the DeleteEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEvidence">REST API Reference for DeleteEvidence Operation</seealso>
        DeleteEvidenceResponse DeleteEvidence(DeleteEvidenceRequest request);
#endif

        /// <summary>
        /// Removes an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEvidence">REST API Reference for DeleteEvidence Operation</seealso>
        Task<DeleteEvidenceResponse> DeleteEvidenceAsync(DeleteEvidenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom framework that you no longer need. You can delete only custom frameworks.
        /// Managed frameworks are read-only. Before you delete a framework, you must disable
        /// it in every project where it is enabled. Otherwise, you receive a <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// A framework in <c>PENDING</c> status must be empty (no control groups or controls)
        /// before you delete it. Otherwise, you receive a <c>ConflictException</c>. When you
        /// delete an <c>ACTIVE</c> (published) framework, AWS Assurance also deletes its control
        /// groups and controls.
        /// </para>
        ///  
        /// <para>
        /// In every project, AWS Assurance also deletes your data for this framework version:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Assessments and their results
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Annotations
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Tasks, task history, and comments
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Decisions that mark a control or requirement as not applicable, and their justifications
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Consider this data permanently deleted as soon as the operation succeeds. Your evidence
        /// remains available, but it is no longer linked to the framework's controls.
        /// </para>
        ///  
        /// <para>
        /// To keep an assessment report, export it before you disable the framework. First, call
        /// <c>StartAssessmentReportExport</c>. Then wait until <c>GetAssessmentReportExport</c>
        /// reports <c>COMPLETED</c>. Finally, get the report with <c>GetAssessmentReportContent</c>.
        /// </para>
        ///  
        /// <para>
        /// The deletion can continue after the operation returns and might take some time. For
        /// example, the deletion might take longer while an assessment that uses the framework
        /// is still running. Until the deletion completes, creating a framework with the same
        /// name and version returns a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteFramework service method.</param>
        /// <returns>The response from the DeleteFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteFramework">REST API Reference for DeleteFramework Operation</seealso>
        DeleteFrameworkResponse DeleteFramework(DeleteFrameworkRequest request);
#endif

        /// <summary>
        /// Deletes a custom framework that you no longer need. You can delete only custom frameworks.
        /// Managed frameworks are read-only. Before you delete a framework, you must disable
        /// it in every project where it is enabled. Otherwise, you receive a <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// A framework in <c>PENDING</c> status must be empty (no control groups or controls)
        /// before you delete it. Otherwise, you receive a <c>ConflictException</c>. When you
        /// delete an <c>ACTIVE</c> (published) framework, AWS Assurance also deletes its control
        /// groups and controls.
        /// </para>
        ///  
        /// <para>
        /// In every project, AWS Assurance also deletes your data for this framework version:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Assessments and their results
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Annotations
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Tasks, task history, and comments
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Decisions that mark a control or requirement as not applicable, and their justifications
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Consider this data permanently deleted as soon as the operation succeeds. Your evidence
        /// remains available, but it is no longer linked to the framework's controls.
        /// </para>
        ///  
        /// <para>
        /// To keep an assessment report, export it before you disable the framework. First, call
        /// <c>StartAssessmentReportExport</c>. Then wait until <c>GetAssessmentReportExport</c>
        /// reports <c>COMPLETED</c>. Finally, get the report with <c>GetAssessmentReportContent</c>.
        /// </para>
        ///  
        /// <para>
        /// The deletion can continue after the operation returns and might take some time. For
        /// example, the deletion might take longer while an assessment that uses the framework
        /// is still running. Until the deletion completes, creating a framework with the same
        /// name and version returns a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteFramework">REST API Reference for DeleteFramework Operation</seealso>
        Task<DeleteFrameworkResponse> DeleteFrameworkAsync(DeleteFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an invitation or unlinks a connected account for an environment. Call this
        /// operation from the environment owner account. This operation is idempotent—deleting
        /// an already-removed invitation or connection has no effect.
        /// 
        ///  
        /// <para>
        /// Withdraws a pending invitation or removes an active connection, in any state. After
        /// you remove the connection, AWS Assurance no longer evaluates that account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvitation service method.</param>
        /// <returns>The response from the DeleteInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteInvitation">REST API Reference for DeleteInvitation Operation</seealso>
        DeleteInvitationResponse DeleteInvitation(DeleteInvitationRequest request);
#endif

        /// <summary>
        /// Deletes an invitation or unlinks a connected account for an environment. Call this
        /// operation from the environment owner account. This operation is idempotent—deleting
        /// an already-removed invitation or connection has no effect.
        /// 
        ///  
        /// <para>
        /// Withdraws a pending invitation or removes an active connection, in any state. After
        /// you remove the connection, AWS Assurance no longer evaluates that account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteInvitation">REST API Reference for DeleteInvitation Operation</seealso>
        Task<DeleteInvitationResponse> DeleteInvitationAsync(DeleteInvitationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a permission set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePermissionSet service method.</param>
        /// <returns>The response from the DeletePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeletePermissionSet">REST API Reference for DeletePermissionSet Operation</seealso>
        DeletePermissionSetResponse DeletePermissionSet(DeletePermissionSetRequest request);
#endif

        /// <summary>
        /// Deletes a permission set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeletePermissionSet">REST API Reference for DeletePermissionSet Operation</seealso>
        Task<DeletePermissionSetResponse> DeletePermissionSetAsync(DeletePermissionSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProject service method.</param>
        /// <returns>The response from the DeleteProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteProject">REST API Reference for DeleteProject Operation</seealso>
        DeleteProjectResponse DeleteProject(DeleteProjectRequest request);
#endif

        /// <summary>
        /// Deletes a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteProject">REST API Reference for DeleteProject Operation</seealso>
        Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes the delegated administrator for AWS Assurance from your organization. The
        /// account that was the delegated administrator can no longer manage organization-scoped
        /// environments. The management account keeps ownership of any resources that the delegated
        /// administrator created.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeregisterOrganizationDelegatedAdmin service method.</param>
        /// <returns>The response from the DeregisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeregisterOrganizationDelegatedAdmin">REST API Reference for DeregisterOrganizationDelegatedAdmin Operation</seealso>
        DeregisterOrganizationDelegatedAdminResponse DeregisterOrganizationDelegatedAdmin(DeregisterOrganizationDelegatedAdminRequest request);
#endif

        /// <summary>
        /// Removes the delegated administrator for AWS Assurance from your organization. The
        /// account that was the delegated administrator can no longer manage organization-scoped
        /// environments. The management account keeps ownership of any resources that the delegated
        /// administrator created.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeregisterOrganizationDelegatedAdmin service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeregisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeregisterOrganizationDelegatedAdmin">REST API Reference for DeregisterOrganizationDelegatedAdmin Operation</seealso>
        Task<DeregisterOrganizationDelegatedAdminResponse> DeregisterOrganizationDelegatedAdminAsync(DeregisterOrganizationDelegatedAdminRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Disables a previously enabled framework for a specific project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableFramework service method.</param>
        /// <returns>The response from the DisableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DisableFramework">REST API Reference for DisableFramework Operation</seealso>
        DisableFrameworkResponse DisableFramework(DisableFrameworkRequest request);
#endif

        /// <summary>
        /// Disables a previously enabled framework for a specific project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DisableFramework">REST API Reference for DisableFramework Operation</seealso>
        Task<DisableFrameworkResponse> DisableFrameworkAsync(DisableFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Enables a compliance framework for a project in a governance environment. AWS Assurance
        /// then assesses the project's resources against the framework's controls.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableFramework service method.</param>
        /// <returns>The response from the EnableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/EnableFramework">REST API Reference for EnableFramework Operation</seealso>
        EnableFrameworkResponse EnableFramework(EnableFrameworkRequest request);
#endif

        /// <summary>
        /// Enables a compliance framework for a project in a governance environment. AWS Assurance
        /// then assesses the project's resources against the framework's controls.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/EnableFramework">REST API Reference for EnableFramework Operation</seealso>
        Task<EnableFrameworkResponse> EnableFrameworkAsync(EnableFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the annotation for a specific piece of evidence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAnnotation service method.</param>
        /// <returns>The response from the GetAnnotation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAnnotation">REST API Reference for GetAnnotation Operation</seealso>
        GetAnnotationResponse GetAnnotation(GetAnnotationRequest request);
#endif

        /// <summary>
        /// Retrieves the annotation for a specific piece of evidence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAnnotation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAnnotation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAnnotation">REST API Reference for GetAnnotation Operation</seealso>
        Task<GetAnnotationResponse> GetAnnotationAsync(GetAnnotationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessment service method.</param>
        /// <returns>The response from the GetAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessment">REST API Reference for GetAssessment Operation</seealso>
        GetAssessmentResponse GetAssessment(GetAssessmentRequest request);
#endif

        /// <summary>
        /// Retrieves a single assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessment">REST API Reference for GetAssessment Operation</seealso>
        Task<GetAssessmentResponse> GetAssessmentAsync(GetAssessmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns an assessment report. The export must have the status <c>COMPLETED</c>.
        /// 
        ///  
        /// <para>
        /// A completed report stays available for at least 12 hours after the export starts.
        /// If the report is no longer available, start a new export.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportContent service method.</param>
        /// <returns>The response from the GetAssessmentReportContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportContent">REST API Reference for GetAssessmentReportContent Operation</seealso>
        GetAssessmentReportContentResponse GetAssessmentReportContent(GetAssessmentReportContentRequest request);
#endif

        /// <summary>
        /// Returns an assessment report. The export must have the status <c>COMPLETED</c>.
        /// 
        ///  
        /// <para>
        /// A completed report stays available for at least 12 hours after the export starts.
        /// If the report is no longer available, start a new export.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportContent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAssessmentReportContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportContent">REST API Reference for GetAssessmentReportContent Operation</seealso>
        Task<GetAssessmentReportContentResponse> GetAssessmentReportContentAsync(GetAssessmentReportContentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Gets the status of an assessment report export.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportExport service method.</param>
        /// <returns>The response from the GetAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportExport">REST API Reference for GetAssessmentReportExport Operation</seealso>
        GetAssessmentReportExportResponse GetAssessmentReportExport(GetAssessmentReportExportRequest request);
#endif

        /// <summary>
        /// Gets the status of an assessment report export.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportExport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportExport">REST API Reference for GetAssessmentReportExport Operation</seealso>
        Task<GetAssessmentReportExportResponse> GetAssessmentReportExportAsync(GetAssessmentReportExportRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Gets messages for a chat session in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChatMessages service method.</param>
        /// <returns>The response from the GetChatMessages service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetChatMessages">REST API Reference for GetChatMessages Operation</seealso>
        GetChatMessagesResponse GetChatMessages(GetChatMessagesRequest request);
#endif

        /// <summary>
        /// Gets messages for a chat session in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChatMessages service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetChatMessages service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetChatMessages">REST API Reference for GetChatMessages Operation</seealso>
        Task<GetChatMessagesResponse> GetChatMessagesAsync(GetChatMessagesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetComment service method.</param>
        /// <returns>The response from the GetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetComment">REST API Reference for GetComment Operation</seealso>
        GetCommentResponse GetComment(GetCommentRequest request);
#endif

        /// <summary>
        /// Retrieves a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetComment">REST API Reference for GetComment Operation</seealso>
        Task<GetCommentResponse> GetCommentAsync(GetCommentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single leaf control within a framework version, including its title, description,
        /// and requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControl service method.</param>
        /// <returns>The response from the GetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControl">REST API Reference for GetControl Operation</seealso>
        GetControlResponse GetControl(GetControlRequest request);
#endif

        /// <summary>
        /// Retrieves a single leaf control within a framework version, including its title, description,
        /// and requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControl">REST API Reference for GetControl Operation</seealso>
        Task<GetControlResponse> GetControlAsync(GetControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single control group's own attributes (title, description, status) within
        /// a framework version. Use ListControls with the group's controlId to retrieve the leaf
        /// controls within it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlGroup service method.</param>
        /// <returns>The response from the GetControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlGroup">REST API Reference for GetControlGroup Operation</seealso>
        GetControlGroupResponse GetControlGroup(GetControlGroupRequest request);
#endif

        /// <summary>
        /// Retrieves a single control group's own attributes (title, description, status) within
        /// a framework version. Use ListControls with the group's controlId to retrieve the leaf
        /// controls within it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlGroup">REST API Reference for GetControlGroup Operation</seealso>
        Task<GetControlGroupResponse> GetControlGroupAsync(GetControlGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the effective compliance status of a control in a project. The status combines
        /// the most recent assessment of the control with the not-applicable decisions that you
        /// declare on the control or its requirements. The framework version must be enabled
        /// in the project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlStatus service method.</param>
        /// <returns>The response from the GetControlStatus service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlStatus">REST API Reference for GetControlStatus Operation</seealso>
        GetControlStatusResponse GetControlStatus(GetControlStatusRequest request);
#endif

        /// <summary>
        /// Retrieves the effective compliance status of a control in a project. The status combines
        /// the most recent assessment of the control with the not-applicable decisions that you
        /// declare on the control or its requirements. The framework version must be enabled
        /// in the project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetControlStatus service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlStatus">REST API Reference for GetControlStatus Operation</seealso>
        Task<GetControlStatusResponse> GetControlStatusAsync(GetControlStatusRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a governance environment by ARN or domain. Provide exactly one of <c>environmentArn</c>
        /// or <c>domain</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <returns>The response from the GetEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        GetEnvironmentResponse GetEnvironment(GetEnvironmentRequest request);
#endif

        /// <summary>
        /// Retrieves a governance environment by ARN or domain. Provide exactly one of <c>environmentArn</c>
        /// or <c>domain</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        Task<GetEnvironmentResponse> GetEnvironmentAsync(GetEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves metadata for an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidence service method.</param>
        /// <returns>The response from the GetEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidence">REST API Reference for GetEvidence Operation</seealso>
        GetEvidenceResponse GetEvidence(GetEvidenceRequest request);
#endif

        /// <summary>
        /// Retrieves metadata for an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidence">REST API Reference for GetEvidence Operation</seealso>
        Task<GetEvidenceResponse> GetEvidenceAsync(GetEvidenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the content of an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidenceContent service method.</param>
        /// <returns>The response from the GetEvidenceContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.IntegrityException">
        /// The evidence item failed integrity verification. The evidence content might have been
        /// modified or the version might no longer be available. Verify the evidence item and
        /// try your request again.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidenceContent">REST API Reference for GetEvidenceContent Operation</seealso>
        GetEvidenceContentResponse GetEvidenceContent(GetEvidenceContentRequest request);
#endif

        /// <summary>
        /// Returns the content of an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidenceContent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEvidenceContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.IntegrityException">
        /// The evidence item failed integrity verification. The evidence content might have been
        /// modified or the version might no longer be available. Verify the evidence item and
        /// try your request again.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidenceContent">REST API Reference for GetEvidenceContent Operation</seealso>
        Task<GetEvidenceContentResponse> GetEvidenceContentAsync(GetEvidenceContentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a framework resource by type and key fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFramework service method.</param>
        /// <returns>The response from the GetFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetFramework">REST API Reference for GetFramework Operation</seealso>
        GetFrameworkResponse GetFramework(GetFrameworkRequest request);
#endif

        /// <summary>
        /// Retrieves a framework resource by type and key fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetFramework">REST API Reference for GetFramework Operation</seealso>
        Task<GetFrameworkResponse> GetFrameworkAsync(GetFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single invitation, identified by <c>environmentArn</c> and <c>inviteeAccountId</c>.
        /// You can call this operation from the account that owns the environment or from the
        /// invited account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvitation service method.</param>
        /// <returns>The response from the GetInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetInvitation">REST API Reference for GetInvitation Operation</seealso>
        GetInvitationResponse GetInvitation(GetInvitationRequest request);
#endif

        /// <summary>
        /// Retrieves a single invitation, identified by <c>environmentArn</c> and <c>inviteeAccountId</c>.
        /// You can call this operation from the account that owns the environment or from the
        /// invited account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetInvitation">REST API Reference for GetInvitation Operation</seealso>
        Task<GetInvitationResponse> GetInvitationAsync(GetInvitationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a permission set by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPermissionSet service method.</param>
        /// <returns>The response from the GetPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetPermissionSet">REST API Reference for GetPermissionSet Operation</seealso>
        GetPermissionSetResponse GetPermissionSet(GetPermissionSetRequest request);
#endif

        /// <summary>
        /// Retrieves a permission set by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetPermissionSet">REST API Reference for GetPermissionSet Operation</seealso>
        Task<GetPermissionSetResponse> GetPermissionSetAsync(GetPermissionSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProject service method.</param>
        /// <returns>The response from the GetProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetProject">REST API Reference for GetProject Operation</seealso>
        GetProjectResponse GetProject(GetProjectRequest request);
#endif

        /// <summary>
        /// Retrieves a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetProject">REST API Reference for GetProject Operation</seealso>
        Task<GetProjectResponse> GetProjectAsync(GetProjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Gets the status of a query that <c>StartResourceActivitiesQuery</c> started, and one
        /// page of its results. To get the next page, pass the <c>nextToken</c> value from the
        /// response in your next request.
        /// 
        ///  
        /// <para>
        /// Call this operation until <c>status</c> is <c>COMPLETE</c>, <c>FAILED</c>, or <c>EXPIRED</c>.
        /// The response includes results and a pagination token only when <c>status</c> is <c>COMPLETE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceActivitiesQueryResults service method.</param>
        /// <returns>The response from the GetResourceActivitiesQueryResults service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetResourceActivitiesQueryResults">REST API Reference for GetResourceActivitiesQueryResults Operation</seealso>
        GetResourceActivitiesQueryResultsResponse GetResourceActivitiesQueryResults(GetResourceActivitiesQueryResultsRequest request);
#endif

        /// <summary>
        /// Gets the status of a query that <c>StartResourceActivitiesQuery</c> started, and one
        /// page of its results. To get the next page, pass the <c>nextToken</c> value from the
        /// response in your next request.
        /// 
        ///  
        /// <para>
        /// Call this operation until <c>status</c> is <c>COMPLETE</c>, <c>FAILED</c>, or <c>EXPIRED</c>.
        /// The response includes results and a pagination token only when <c>status</c> is <c>COMPLETE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceActivitiesQueryResults service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourceActivitiesQueryResults service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetResourceActivitiesQueryResults">REST API Reference for GetResourceActivitiesQueryResults Operation</seealso>
        Task<GetResourceActivitiesQueryResultsResponse> GetResourceActivitiesQueryResultsAsync(GetResourceActivitiesQueryResultsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a specific task by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <returns>The response from the GetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        GetTaskResponse GetTask(GetTaskRequest request);
#endif

        /// <summary>
        /// Retrieves a specific task by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        Task<GetTaskResponse> GetTaskAsync(GetTaskRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the annotations on one assessment, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentAnnotations service method.</param>
        /// <returns>The response from the ListAssessmentAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentAnnotations">REST API Reference for ListAssessmentAnnotations Operation</seealso>
        ListAssessmentAnnotationsResponse ListAssessmentAnnotations(ListAssessmentAnnotationsRequest request);
#endif

        /// <summary>
        /// Lists the annotations on one assessment, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentAnnotations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessmentAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentAnnotations">REST API Reference for ListAssessmentAnnotations Operation</seealso>
        Task<ListAssessmentAnnotationsResponse> ListAssessmentAnnotationsAsync(ListAssessmentAnnotationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists assessment journal records, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentJournalRecords service method.</param>
        /// <returns>The response from the ListAssessmentJournalRecords service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentJournalRecords">REST API Reference for ListAssessmentJournalRecords Operation</seealso>
        ListAssessmentJournalRecordsResponse ListAssessmentJournalRecords(ListAssessmentJournalRecordsRequest request);
#endif

        /// <summary>
        /// Lists assessment journal records, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentJournalRecords service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessmentJournalRecords service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentJournalRecords">REST API Reference for ListAssessmentJournalRecords Operation</seealso>
        Task<ListAssessmentJournalRecordsResponse> ListAssessmentJournalRecordsAsync(ListAssessmentJournalRecordsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns the compliance score of a framework in a project over a time range. You can
        /// narrow the score to one control, one resource, or one control on one resource. You
        /// can also get one score per control for a resource.
        /// 
        ///  
        /// <para>
        /// The operation returns either the current score or a history of scores, depending on
        /// whether you specify a time range.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Current score. If you don't specify <c>startTime</c> or <c>endTime</c>, and you use
        /// the default <c>LAST</c> statistic, the operation returns the most recent score as
        /// a single data point. Its <c>timestamp</c> is the time of the assessment that produced
        /// the score. This option isn't available when you get one score per control.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// History. If you specify <c>startTime</c>, <c>endTime</c>, or both, or you specify
        /// the <c>MAX</c>, <c>MIN</c>, or <c>AVG</c> statistic, the operation divides the time
        /// range into buckets of one hour or one day (set by <c>period</c>). It returns one data
        /// point for each bucket that has a score, newest first. Buckets with no score are left
        /// out, so match each data point to its bucket by <c>timestamp</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Specify times in UTC. The time range includes <c>startTime</c> and excludes <c>endTime</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentOutcomes service method.</param>
        /// <returns>The response from the ListAssessmentOutcomes service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentOutcomes">REST API Reference for ListAssessmentOutcomes Operation</seealso>
        ListAssessmentOutcomesResponse ListAssessmentOutcomes(ListAssessmentOutcomesRequest request);
#endif

        /// <summary>
        /// Returns the compliance score of a framework in a project over a time range. You can
        /// narrow the score to one control, one resource, or one control on one resource. You
        /// can also get one score per control for a resource.
        /// 
        ///  
        /// <para>
        /// The operation returns either the current score or a history of scores, depending on
        /// whether you specify a time range.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Current score. If you don't specify <c>startTime</c> or <c>endTime</c>, and you use
        /// the default <c>LAST</c> statistic, the operation returns the most recent score as
        /// a single data point. Its <c>timestamp</c> is the time of the assessment that produced
        /// the score. This option isn't available when you get one score per control.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// History. If you specify <c>startTime</c>, <c>endTime</c>, or both, or you specify
        /// the <c>MAX</c>, <c>MIN</c>, or <c>AVG</c> statistic, the operation divides the time
        /// range into buckets of one hour or one day (set by <c>period</c>). It returns one data
        /// point for each bucket that has a score, newest first. Buckets with no score are left
        /// out, so match each data point to its bucket by <c>timestamp</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Specify times in UTC. The time range includes <c>startTime</c> and excludes <c>endTime</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentOutcomes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessmentOutcomes service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentOutcomes">REST API Reference for ListAssessmentOutcomes Operation</seealso>
        Task<ListAssessmentOutcomesResponse> ListAssessmentOutcomesAsync(ListAssessmentOutcomesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists assessments, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessments service method.</param>
        /// <returns>The response from the ListAssessments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessments">REST API Reference for ListAssessments Operation</seealso>
        ListAssessmentsResponse ListAssessments(ListAssessmentsRequest request);
#endif

        /// <summary>
        /// Lists assessments, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessments">REST API Reference for ListAssessments Operation</seealso>
        Task<ListAssessmentsResponse> ListAssessmentsAsync(ListAssessmentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists chat sessions for you in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChatSessions service method.</param>
        /// <returns>The response from the ListChatSessions service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListChatSessions">REST API Reference for ListChatSessions Operation</seealso>
        ListChatSessionsResponse ListChatSessions(ListChatSessionsRequest request);
#endif

        /// <summary>
        /// Lists chat sessions for you in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChatSessions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListChatSessions service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListChatSessions">REST API Reference for ListChatSessions Operation</seealso>
        Task<ListChatSessionsResponse> ListChatSessionsAsync(ListChatSessionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the comments on a specific control, optionally narrowed to a task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListComments service method.</param>
        /// <returns>The response from the ListComments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListComments">REST API Reference for ListComments Operation</seealso>
        ListCommentsResponse ListComments(ListCommentsRequest request);
#endif

        /// <summary>
        /// Lists the comments on a specific control, optionally narrowed to a task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListComments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListComments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListComments">REST API Reference for ListComments Operation</seealso>
        Task<ListCommentsResponse> ListCommentsAsync(ListCommentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the items that a connection can access, one level at a time, to help you find
        /// a document without knowing its URL. The list contains only items that the connection
        /// is authorized to access. If more results are available, the response includes <c>nextToken</c>.
        /// To get the next page, call this operation again with that token.
        /// 
        ///  
        /// <para>
        /// To list the top level, omit <c>parentId</c>. To list the contents of an item, such
        /// as a repository, site, library, or folder, specify its <c>id</c>. You can't list the
        /// contents of a <c>FILE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectionItems service method.</param>
        /// <returns>The response from the ListConnectionItems service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListConnectionItems">REST API Reference for ListConnectionItems Operation</seealso>
        ListConnectionItemsResponse ListConnectionItems(ListConnectionItemsRequest request);
#endif

        /// <summary>
        /// Lists the items that a connection can access, one level at a time, to help you find
        /// a document without knowing its URL. The list contains only items that the connection
        /// is authorized to access. If more results are available, the response includes <c>nextToken</c>.
        /// To get the next page, call this operation again with that token.
        /// 
        ///  
        /// <para>
        /// To list the top level, omit <c>parentId</c>. To list the contents of an item, such
        /// as a repository, site, library, or folder, specify its <c>id</c>. You can't list the
        /// contents of a <c>FILE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectionItems service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConnectionItems service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListConnectionItems">REST API Reference for ListConnectionItems Operation</seealso>
        Task<ListConnectionItemsResponse> ListConnectionItemsAsync(ListConnectionItemsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the control groups in a framework version. Each entry is a summary without the
        /// group's child controls. To get the controls in a group, call <c>ListControls</c> with
        /// the group's <c>controlId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlGroups service method.</param>
        /// <returns>The response from the ListControlGroups service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlGroups">REST API Reference for ListControlGroups Operation</seealso>
        ListControlGroupsResponse ListControlGroups(ListControlGroupsRequest request);
#endif

        /// <summary>
        /// Lists the control groups in a framework version. Each entry is a summary without the
        /// group's child controls. To get the controls in a group, call <c>ListControls</c> with
        /// the group's <c>controlId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListControlGroups service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlGroups">REST API Reference for ListControlGroups Operation</seealso>
        Task<ListControlGroupsResponse> ListControlGroupsAsync(ListControlGroupsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the resources that are in scope for the automated evaluation of a control. If
        /// no resource types apply to the control, the list is empty.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlResources service method.</param>
        /// <returns>The response from the ListControlResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlResources">REST API Reference for ListControlResources Operation</seealso>
        ListControlResourcesResponse ListControlResources(ListControlResourcesRequest request);
#endif

        /// <summary>
        /// Lists the resources that are in scope for the automated evaluation of a control. If
        /// no resource types apply to the control, the list is empty.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListControlResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlResources">REST API Reference for ListControlResources Operation</seealso>
        Task<ListControlResourcesResponse> ListControlResourcesAsync(ListControlResourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the leaf controls within a single control group in a framework version. Supports
        /// pagination through maxResults and nextToken.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControls service method.</param>
        /// <returns>The response from the ListControls service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControls">REST API Reference for ListControls Operation</seealso>
        ListControlsResponse ListControls(ListControlsRequest request);
#endif

        /// <summary>
        /// Lists the leaf controls within a single control group in a framework version. Supports
        /// pagination through maxResults and nextToken.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControls service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListControls service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControls">REST API Reference for ListControls Operation</seealso>
        Task<ListControlsResponse> ListControlsAsync(ListControlsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the resources that are in scope for an environment or project. Results are paginated.
        /// If more results are available, use the <c>nextToken</c> value returned in the response
        /// to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDiscoveredResources service method.</param>
        /// <returns>The response from the ListDiscoveredResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListDiscoveredResources">REST API Reference for ListDiscoveredResources Operation</seealso>
        ListDiscoveredResourcesResponse ListDiscoveredResources(ListDiscoveredResourcesRequest request);
#endif

        /// <summary>
        /// Lists the resources that are in scope for an environment or project. Results are paginated.
        /// If more results are available, use the <c>nextToken</c> value returned in the response
        /// to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDiscoveredResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDiscoveredResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListDiscoveredResources">REST API Reference for ListDiscoveredResources Operation</seealso>
        Task<ListDiscoveredResourcesResponse> ListDiscoveredResourcesAsync(ListDiscoveredResourcesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the frameworks enabled in a governance environment, optionally narrowed by <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnabledFrameworks service method.</param>
        /// <returns>The response from the ListEnabledFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnabledFrameworks">REST API Reference for ListEnabledFrameworks Operation</seealso>
        ListEnabledFrameworksResponse ListEnabledFrameworks(ListEnabledFrameworksRequest request);
#endif

        /// <summary>
        /// Lists the frameworks enabled in a governance environment, optionally narrowed by <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnabledFrameworks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnabledFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnabledFrameworks">REST API Reference for ListEnabledFrameworks Operation</seealso>
        Task<ListEnabledFrameworksResponse> ListEnabledFrameworksAsync(ListEnabledFrameworksRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the connections for a governance environment. To return only some connections,
        /// specify <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironmentConnections service method.</param>
        /// <returns>The response from the ListEnvironmentConnections service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironmentConnections">REST API Reference for ListEnvironmentConnections Operation</seealso>
        ListEnvironmentConnectionsResponse ListEnvironmentConnections(ListEnvironmentConnectionsRequest request);
#endif

        /// <summary>
        /// Lists the connections for a governance environment. To return only some connections,
        /// specify <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironmentConnections service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironmentConnections service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironmentConnections">REST API Reference for ListEnvironmentConnections Operation</seealso>
        Task<ListEnvironmentConnectionsResponse> ListEnvironmentConnectionsAsync(ListEnvironmentConnectionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists your governance environments. If more results are available, the response includes
        /// a <c>nextToken</c> value. To get the next page, pass that value in your next request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <returns>The response from the ListEnvironments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        ListEnvironmentsResponse ListEnvironments(ListEnvironmentsRequest request);
#endif

        /// <summary>
        /// Lists your governance environments. If more results are available, the response includes
        /// a <c>nextToken</c> value. To get the next page, pass that value in your next request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        Task<ListEnvironmentsResponse> ListEnvironmentsAsync(ListEnvironmentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists evidence items (paginated).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidence service method.</param>
        /// <returns>The response from the ListEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidence">REST API Reference for ListEvidence Operation</seealso>
        ListEvidenceResponse ListEvidence(ListEvidenceRequest request);
#endif

        /// <summary>
        /// Lists evidence items (paginated).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidence">REST API Reference for ListEvidence Operation</seealso>
        Task<ListEvidenceResponse> ListEvidenceAsync(ListEvidenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the annotations on one version of a piece of evidence within a project, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidenceAnnotations service method.</param>
        /// <returns>The response from the ListEvidenceAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidenceAnnotations">REST API Reference for ListEvidenceAnnotations Operation</seealso>
        ListEvidenceAnnotationsResponse ListEvidenceAnnotations(ListEvidenceAnnotationsRequest request);
#endif

        /// <summary>
        /// Lists the annotations on one version of a piece of evidence within a project, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidenceAnnotations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEvidenceAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidenceAnnotations">REST API Reference for ListEvidenceAnnotations Operation</seealso>
        Task<ListEvidenceAnnotationsResponse> ListEvidenceAnnotationsAsync(ListEvidenceAnnotationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists frameworks by type, with optional pagination. When <c>type</c> is omitted, the
        /// operation returns both MANAGED and CUSTOM frameworks.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFrameworks service method.</param>
        /// <returns>The response from the ListFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListFrameworks">REST API Reference for ListFrameworks Operation</seealso>
        ListFrameworksResponse ListFrameworks(ListFrameworksRequest request);
#endif

        /// <summary>
        /// Lists frameworks by type, with optional pagination. When <c>type</c> is omitted, the
        /// operation returns both MANAGED and CUSTOM frameworks.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFrameworks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListFrameworks">REST API Reference for ListFrameworks Operation</seealso>
        Task<ListFrameworksResponse> ListFrameworksAsync(ListFrameworksRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the invitations addressed to your account, across all environments. This operation
        /// returns only the invitations sent to you. You can optionally filter by status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInboundInvitations service method.</param>
        /// <returns>The response from the ListInboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListInboundInvitations">REST API Reference for ListInboundInvitations Operation</seealso>
        ListInboundInvitationsResponse ListInboundInvitations(ListInboundInvitationsRequest request);
#endif

        /// <summary>
        /// Lists the invitations addressed to your account, across all environments. This operation
        /// returns only the invitations sent to you. You can optionally filter by status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInboundInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListInboundInvitations">REST API Reference for ListInboundInvitations Operation</seealso>
        Task<ListInboundInvitationsResponse> ListInboundInvitationsAsync(ListInboundInvitationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the invitations that you extended from an environment you own. Supports pagination
        /// and an optional status filter.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOutboundInvitations service method.</param>
        /// <returns>The response from the ListOutboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListOutboundInvitations">REST API Reference for ListOutboundInvitations Operation</seealso>
        ListOutboundInvitationsResponse ListOutboundInvitations(ListOutboundInvitationsRequest request);
#endif

        /// <summary>
        /// Lists the invitations that you extended from an environment you own. Supports pagination
        /// and an optional status filter.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOutboundInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOutboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListOutboundInvitations">REST API Reference for ListOutboundInvitations Operation</seealso>
        Task<ListOutboundInvitationsResponse> ListOutboundInvitationsAsync(ListOutboundInvitationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists permission set assignments for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSetAssignments service method.</param>
        /// <returns>The response from the ListPermissionSetAssignments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSetAssignments">REST API Reference for ListPermissionSetAssignments Operation</seealso>
        ListPermissionSetAssignmentsResponse ListPermissionSetAssignments(ListPermissionSetAssignmentsRequest request);
#endif

        /// <summary>
        /// Lists permission set assignments for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSetAssignments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPermissionSetAssignments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSetAssignments">REST API Reference for ListPermissionSetAssignments Operation</seealso>
        Task<ListPermissionSetAssignmentsResponse> ListPermissionSetAssignmentsAsync(ListPermissionSetAssignmentsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists permission sets for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSets service method.</param>
        /// <returns>The response from the ListPermissionSets service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSets">REST API Reference for ListPermissionSets Operation</seealso>
        ListPermissionSetsResponse ListPermissionSets(ListPermissionSetsRequest request);
#endif

        /// <summary>
        /// Lists permission sets for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPermissionSets service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSets">REST API Reference for ListPermissionSets Operation</seealso>
        Task<ListPermissionSetsResponse> ListPermissionSetsAsync(ListPermissionSetsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists all projects within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProjects service method.</param>
        /// <returns>The response from the ListProjects service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListProjects">REST API Reference for ListProjects Operation</seealso>
        ListProjectsResponse ListProjects(ListProjectsRequest request);
#endif

        /// <summary>
        /// Lists all projects within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProjects service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProjects service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListProjects">REST API Reference for ListProjects Operation</seealso>
        Task<ListProjectsResponse> ListProjectsAsync(ListProjectsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists task history across assessments for a given task, ordered by most recent first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTaskHistory service method.</param>
        /// <returns>The response from the ListTaskHistory service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTaskHistory">REST API Reference for ListTaskHistory Operation</seealso>
        ListTaskHistoryResponse ListTaskHistory(ListTaskHistoryRequest request);
#endif

        /// <summary>
        /// Lists task history across assessments for a given task, ordered by most recent first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTaskHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTaskHistory service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTaskHistory">REST API Reference for ListTaskHistory Operation</seealso>
        Task<ListTaskHistoryResponse> ListTaskHistoryAsync(ListTaskHistoryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists all tasks within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <returns>The response from the ListTasks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        ListTasksResponse ListTasks(ListTasksRequest request);
#endif

        /// <summary>
        /// Lists all tasks within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTasks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        Task<ListTasksResponse> ListTasksAsync(ListTasksRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Publishes a custom framework, transitioning its status from PENDING to ACTIVE. You
        /// can enable only ACTIVE frameworks on an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishFramework service method.</param>
        /// <returns>The response from the PublishFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PublishFramework">REST API Reference for PublishFramework Operation</seealso>
        PublishFrameworkResponse PublishFramework(PublishFrameworkRequest request);
#endif

        /// <summary>
        /// Publishes a custom framework, transitioning its status from PENDING to ACTIVE. You
        /// can enable only ACTIVE frameworks on an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PublishFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PublishFramework">REST API Reference for PublishFramework Operation</seealso>
        Task<PublishFrameworkResponse> PublishFrameworkAsync(PublishFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Marks a control, or one of its requirements, as not applicable to a project, or makes
        /// it applicable again. The decision applies only to the specified project and framework
        /// version, which must be enabled in the project.
        /// 
        ///  <note> 
        /// <para>
        /// Marking a control or requirement not applicable cancels its open remediation tasks.
        /// Making it applicable again doesn't reopen them.
        /// </para>
        ///  </note> 
        /// <para>
        /// If another request changes the same control at the same time, you receive a <c>ConflictException</c>.
        /// Call <c>GetControlStatus</c> before you retry.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutControlStatusOverride service method.</param>
        /// <returns>The response from the PutControlStatusOverride service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutControlStatusOverride">REST API Reference for PutControlStatusOverride Operation</seealso>
        PutControlStatusOverrideResponse PutControlStatusOverride(PutControlStatusOverrideRequest request);
#endif

        /// <summary>
        /// Marks a control, or one of its requirements, as not applicable to a project, or makes
        /// it applicable again. The decision applies only to the specified project and framework
        /// version, which must be enabled in the project.
        /// 
        ///  <note> 
        /// <para>
        /// Marking a control or requirement not applicable cancels its open remediation tasks.
        /// Making it applicable again doesn't reopen them.
        /// </para>
        ///  </note> 
        /// <para>
        /// If another request changes the same control at the same time, you receive a <c>ConflictException</c>.
        /// Call <c>GetControlStatus</c> before you retry.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutControlStatusOverride service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutControlStatusOverride service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutControlStatusOverride">REST API Reference for PutControlStatusOverride Operation</seealso>
        Task<PutControlStatusOverrideResponse> PutControlStatusOverrideAsync(PutControlStatusOverrideRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds evidence to support a compliance assessment. To add a new version of existing
        /// evidence, specify <c>evidenceId</c>.
        /// 
        ///  
        /// <para>
        /// Provide either the file content in <c>content</c> or a link to the document in <c>reference</c>,
        /// but not both.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvidence service method.</param>
        /// <returns>The response from the PutEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutEvidence">REST API Reference for PutEvidence Operation</seealso>
        PutEvidenceResponse PutEvidence(PutEvidenceRequest request);
#endif

        /// <summary>
        /// Adds evidence to support a compliance assessment. To add a new version of existing
        /// evidence, specify <c>evidenceId</c>.
        /// 
        ///  
        /// <para>
        /// Provide either the file content in <c>content</c> or a link to the document in <c>reference</c>,
        /// but not both.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutEvidence">REST API Reference for PutEvidence Operation</seealso>
        Task<PutEvidenceResponse> PutEvidenceAsync(PutEvidenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Registers a member account of your organization as the delegated administrator for
        /// AWS Assurance. The delegated administrator can then manage organization-scoped environments
        /// together with the management account.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RegisterOrganizationDelegatedAdmin service method.</param>
        /// <returns>The response from the RegisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RegisterOrganizationDelegatedAdmin">REST API Reference for RegisterOrganizationDelegatedAdmin Operation</seealso>
        RegisterOrganizationDelegatedAdminResponse RegisterOrganizationDelegatedAdmin(RegisterOrganizationDelegatedAdminRequest request);
#endif

        /// <summary>
        /// Registers a member account of your organization as the delegated administrator for
        /// AWS Assurance. The delegated administrator can then manage organization-scoped environments
        /// together with the management account.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RegisterOrganizationDelegatedAdmin service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RegisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RegisterOrganizationDelegatedAdmin">REST API Reference for RegisterOrganizationDelegatedAdmin Operation</seealso>
        Task<RegisterOrganizationDelegatedAdminResponse> RegisterOrganizationDelegatedAdminAsync(RegisterOrganizationDelegatedAdminRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Rejects (declines) a pending invitation. Call this operation from the invited account.
        /// This operation is idempotent—re-rejecting an already REJECTED invitation has no effect.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectInvitation service method.</param>
        /// <returns>The response from the RejectInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RejectInvitation">REST API Reference for RejectInvitation Operation</seealso>
        RejectInvitationResponse RejectInvitation(RejectInvitationRequest request);
#endif

        /// <summary>
        /// Rejects (declines) a pending invitation. Call this operation from the invited account.
        /// This operation is idempotent—re-rejecting an already REJECTED invitation has no effect.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RejectInvitation">REST API Reference for RejectInvitation Operation</seealso>
        Task<RejectInvitationResponse> RejectInvitationAsync(RejectInvitationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Revokes a permission set assignment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokePermissionSet service method.</param>
        /// <returns>The response from the RevokePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RevokePermissionSet">REST API Reference for RevokePermissionSet Operation</seealso>
        RevokePermissionSetResponse RevokePermissionSet(RevokePermissionSetRequest request);
#endif

        /// <summary>
        /// Revokes a permission set assignment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RevokePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RevokePermissionSet">REST API Reference for RevokePermissionSet Operation</seealso>
        Task<RevokePermissionSetResponse> RevokePermissionSetAsync(RevokePermissionSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Begins a new assessment for a control or framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessment service method.</param>
        /// <returns>The response from the StartAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessment">REST API Reference for StartAssessment Operation</seealso>
        StartAssessmentResponse StartAssessment(StartAssessmentRequest request);
#endif

        /// <summary>
        /// Begins a new assessment for a control or framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessment">REST API Reference for StartAssessment Operation</seealso>
        Task<StartAssessmentResponse> StartAssessmentAsync(StartAssessmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts preparing an assessment report for a framework in a project. To check progress,
        /// call <c>GetAssessmentReportExport</c> until the export status is <c>COMPLETED</c>.
        /// Then call <c>GetAssessmentReportContent</c> to get the report.
        /// 
        ///  
        /// <para>
        /// If an export for the same scope is already in progress, this operation returns the
        /// identifier of that export instead of starting a new one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessmentReportExport service method.</param>
        /// <returns>The response from the StartAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessmentReportExport">REST API Reference for StartAssessmentReportExport Operation</seealso>
        StartAssessmentReportExportResponse StartAssessmentReportExport(StartAssessmentReportExportRequest request);
#endif

        /// <summary>
        /// Starts preparing an assessment report for a framework in a project. To check progress,
        /// call <c>GetAssessmentReportExport</c> until the export status is <c>COMPLETED</c>.
        /// Then call <c>GetAssessmentReportContent</c> to get the report.
        /// 
        ///  
        /// <para>
        /// If an export for the same scope is already in progress, this operation returns the
        /// identifier of that export instead of starting a new one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessmentReportExport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessmentReportExport">REST API Reference for StartAssessmentReportExport Operation</seealso>
        Task<StartAssessmentReportExportResponse> StartAssessmentReportExportAsync(StartAssessmentReportExportRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a query of the AWS API calls that an artificial intelligence (AI) agent on
        /// Amazon Bedrock AgentCore Runtime made. Use the results to audit which resources the
        /// agent touched in your account. Returns a query ID. To check the status of the query
        /// and get its results, call <c>GetResourceActivitiesQueryResults</c>.
        /// 
        ///  
        /// <para>
        /// The agent runtime that you query must be in your AWS account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceActivitiesQuery service method.</param>
        /// <returns>The response from the StartResourceActivitiesQuery service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartResourceActivitiesQuery">REST API Reference for StartResourceActivitiesQuery Operation</seealso>
        StartResourceActivitiesQueryResponse StartResourceActivitiesQuery(StartResourceActivitiesQueryRequest request);
#endif

        /// <summary>
        /// Starts a query of the AWS API calls that an artificial intelligence (AI) agent on
        /// Amazon Bedrock AgentCore Runtime made. Use the results to audit which resources the
        /// agent touched in your account. Returns a query ID. To check the status of the query
        /// and get its results, call <c>GetResourceActivitiesQueryResults</c>.
        /// 
        ///  
        /// <para>
        /// The agent runtime that you query must be in your AWS account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceActivitiesQuery service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartResourceActivitiesQuery service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartResourceActivitiesQuery">REST API Reference for StartResourceActivitiesQuery Operation</seealso>
        Task<StartResourceActivitiesQueryResponse> StartResourceActivitiesQueryAsync(StartResourceActivitiesQueryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or overwrites tags on a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Modifies the content of an existing comment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateComment service method.</param>
        /// <returns>The response from the UpdateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateComment">REST API Reference for UpdateComment Operation</seealso>
        UpdateCommentResponse UpdateComment(UpdateCommentRequest request);
#endif

        /// <summary>
        /// Modifies the content of an existing comment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateComment">REST API Reference for UpdateComment Operation</seealso>
        Task<UpdateCommentResponse> UpdateCommentAsync(UpdateCommentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a custom control. Supply only the fields you want to change; the operation
        /// leaves omitted fields unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControl service method.</param>
        /// <returns>The response from the UpdateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControl">REST API Reference for UpdateControl Operation</seealso>
        UpdateControlResponse UpdateControl(UpdateControlRequest request);
#endif

        /// <summary>
        /// Updates a custom control. Supply only the fields you want to change; the operation
        /// leaves omitted fields unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControl">REST API Reference for UpdateControl Operation</seealso>
        Task<UpdateControlResponse> UpdateControlAsync(UpdateControlRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a control group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControlGroup service method.</param>
        /// <returns>The response from the UpdateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControlGroup">REST API Reference for UpdateControlGroup Operation</seealso>
        UpdateControlGroupResponse UpdateControlGroup(UpdateControlGroupRequest request);
#endif

        /// <summary>
        /// Updates a control group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControlGroup">REST API Reference for UpdateControlGroup Operation</seealso>
        Task<UpdateControlGroupResponse> UpdateControlGroupAsync(UpdateControlGroupRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        UpdateEnvironmentResponse UpdateEnvironment(UpdateEnvironmentRequest request);
#endif

        /// <summary>
        /// Updates a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        Task<UpdateEnvironmentResponse> UpdateEnvironmentAsync(UpdateEnvironmentRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates evidence metadata and manages control links (add or remove) and re-analysis
        /// without creating a new evidence version.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEvidence service method.</param>
        /// <returns>The response from the UpdateEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEvidence">REST API Reference for UpdateEvidence Operation</seealso>
        UpdateEvidenceResponse UpdateEvidence(UpdateEvidenceRequest request);
#endif

        /// <summary>
        /// Updates evidence metadata and manages control links (add or remove) and re-analysis
        /// without creating a new evidence version.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEvidence">REST API Reference for UpdateEvidence Operation</seealso>
        Task<UpdateEvidenceResponse> UpdateEvidenceAsync(UpdateEvidenceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the title or description of a custom framework. You cannot change its name
        /// or version. You can update only custom frameworks; managed frameworks are read-only.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFramework service method.</param>
        /// <returns>The response from the UpdateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateFramework">REST API Reference for UpdateFramework Operation</seealso>
        UpdateFrameworkResponse UpdateFramework(UpdateFrameworkRequest request);
#endif

        /// <summary>
        /// Updates the title or description of a custom framework. You cannot change its name
        /// or version. You can update only custom frameworks; managed frameworks are read-only.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateFramework">REST API Reference for UpdateFramework Operation</seealso>
        Task<UpdateFrameworkResponse> UpdateFrameworkAsync(UpdateFrameworkRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing permission set. Omitted fields are left unchanged. Returns no
        /// content; retrieve the updated attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePermissionSet service method.</param>
        /// <returns>The response from the UpdatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdatePermissionSet">REST API Reference for UpdatePermissionSet Operation</seealso>
        UpdatePermissionSetResponse UpdatePermissionSet(UpdatePermissionSetRequest request);
#endif

        /// <summary>
        /// Updates an existing permission set. Omitted fields are left unchanged. Returns no
        /// content; retrieve the updated attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdatePermissionSet">REST API Reference for UpdatePermissionSet Operation</seealso>
        Task<UpdatePermissionSetResponse> UpdatePermissionSetAsync(UpdatePermissionSetRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing project. Omit any field to leave it unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProject service method.</param>
        /// <returns>The response from the UpdateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateProject">REST API Reference for UpdateProject Operation</seealso>
        UpdateProjectResponse UpdateProject(UpdateProjectRequest request);
#endif

        /// <summary>
        /// Updates an existing project. Omit any field to leave it unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateProject">REST API Reference for UpdateProject Operation</seealso>
        Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTask service method.</param>
        /// <returns>The response from the UpdateTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateTask">REST API Reference for UpdateTask Operation</seealso>
        UpdateTaskResponse UpdateTask(UpdateTaskRequest request);
#endif

        /// <summary>
        /// Updates an existing task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateTask">REST API Reference for UpdateTask Operation</seealso>
        Task<UpdateTaskResponse> UpdateTaskAsync(UpdateTaskRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonAssuranceConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonAssuranceConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonAssuranceConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonAssuranceConfig to create AmazonAssuranceClient");
            }

            return awsCredentials == null ?
                    new AmazonAssuranceClient(serviceClientConfig) :
                    new AmazonAssuranceClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
