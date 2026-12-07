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
using Amazon.AgentRegistryControl.Model;

#pragma warning disable CS1570

namespace Amazon.AgentRegistryControl
{
    /// <summary>
    /// <para>Interface for accessing AgentRegistryControl</para>
    ///
    /// Amazon Web Services Agent Registry is a managed catalog for publishing and discovering
    /// resources such as MCP servers, agents, and agent skills. Agent Registry Control is
    /// its control-plane API: use it to create and manage registries and the records they
    /// contain, configure discovery and authorization, govern record approval and curation
    /// workflows, and manage automatic detection of resources. Data-plane search and MCP
    /// invocation operations are provided by the companion Agent Registry API.
    /// </summary>
    public partial interface IAmazonAgentRegistryControl : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        IAgentRegistryControlPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Associates a registry record in Amazon Web Services Agent Registry with a publisher
        /// and assigns the record a public identifier under the publisher's verified domain.
        /// The registry record must be <c>APPROVED</c>, and the publisher must be <c>ACTIVE</c>.
        /// A registry record supports only one publisher association. The new association starts
        /// in <c>PENDING_APPROVAL</c>. A curator approves or rejects it by calling <c>UpdatePublisherAssociationApprovalStatus</c>.
        /// 
        ///  
        /// <para>
        /// The request fails with <c>ConflictException</c> in these cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The publisher isn't <c>ACTIVE</c>. Call <c>GetPublisher</c> to check its status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The registry record already has an association. To change it, call <c>DisassociatePublisher</c>
        /// first.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Another registry record already uses the same public identifier. Specify a different
        /// <c>subdomain</c> or different <c>categories</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// To retry safely, repeat the request with the same <c>clientToken</c>. A retry returns
        /// the original association instead of failing.
        /// </para>
        ///  
        /// <para>
        /// If the publisher has reached its association quota, the request fails with <c>ServiceQuotaExceededException</c>.
        /// You can remove an unused association or request a quota increase.
        /// </para>
        ///  
        /// <para>
        /// If your account doesn't own the registry record, the request fails with <c>AccessDeniedException</c>.
        /// Call the operation from the account that owns the registry record.
        /// </para>
        ///  
        /// <para>
        /// If a service that the request depends on is temporarily unavailable, the request fails
        /// with <c>DependencyException</c>. Retry the request.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociatePublisher service method.</param>
        /// <returns>The response from the AssociatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.DependencyException">
        /// A service that the request depends on returned an error or was unavailable. Retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/AssociatePublisher">REST API Reference for AssociatePublisher Operation</seealso>
        AssociatePublisherResponse AssociatePublisher(AssociatePublisherRequest request);
#endif

        /// <summary>
        /// Associates a registry record in Amazon Web Services Agent Registry with a publisher
        /// and assigns the record a public identifier under the publisher's verified domain.
        /// The registry record must be <c>APPROVED</c>, and the publisher must be <c>ACTIVE</c>.
        /// A registry record supports only one publisher association. The new association starts
        /// in <c>PENDING_APPROVAL</c>. A curator approves or rejects it by calling <c>UpdatePublisherAssociationApprovalStatus</c>.
        /// 
        ///  
        /// <para>
        /// The request fails with <c>ConflictException</c> in these cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The publisher isn't <c>ACTIVE</c>. Call <c>GetPublisher</c> to check its status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The registry record already has an association. To change it, call <c>DisassociatePublisher</c>
        /// first.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Another registry record already uses the same public identifier. Specify a different
        /// <c>subdomain</c> or different <c>categories</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// To retry safely, repeat the request with the same <c>clientToken</c>. A retry returns
        /// the original association instead of failing.
        /// </para>
        ///  
        /// <para>
        /// If the publisher has reached its association quota, the request fails with <c>ServiceQuotaExceededException</c>.
        /// You can remove an unused association or request a quota increase.
        /// </para>
        ///  
        /// <para>
        /// If your account doesn't own the registry record, the request fails with <c>AccessDeniedException</c>.
        /// Call the operation from the account that owns the registry record.
        /// </para>
        ///  
        /// <para>
        /// If a service that the request depends on is temporarily unavailable, the request fails
        /// with <c>DependencyException</c>. Retry the request.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociatePublisher service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.DependencyException">
        /// A service that the request depends on returned an error or was unavailable. Retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/AssociatePublisher">REST API Reference for AssociatePublisher Operation</seealso>
        Task<AssociatePublisherResponse> AssociatePublisherAsync(AssociatePublisherRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a publisher for a domain that you control. With a publisher, you can assign
        /// public identifiers under your domain to registry records. The publisher starts in
        /// <c>ACTION_REQUIRED</c> and becomes <c>ACTIVE</c> after you complete the <c>domainChallenge</c>
        /// in the response.
        /// 
        ///  
        /// <para>
        /// Your account can have one publisher for each domain. Creating a second publisher for
        /// the same domain fails with <c>ConflictException</c>, unless the request repeats the
        /// original <c>clientToken</c>, which returns the existing publisher. The request also
        /// fails with <c>ConflictException</c> if another account has already verified the domain.
        /// If your account has reached its publisher quota, the request fails with <c>ServiceQuotaExceededException</c>.
        /// You can delete an unused publisher or request a quota increase.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePublisher service method.</param>
        /// <returns>The response from the CreatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/CreatePublisher">REST API Reference for CreatePublisher Operation</seealso>
        CreatePublisherResponse CreatePublisher(CreatePublisherRequest request);
#endif

        /// <summary>
        /// Creates a publisher for a domain that you control. With a publisher, you can assign
        /// public identifiers under your domain to registry records. The publisher starts in
        /// <c>ACTION_REQUIRED</c> and becomes <c>ACTIVE</c> after you complete the <c>domainChallenge</c>
        /// in the response.
        /// 
        ///  
        /// <para>
        /// Your account can have one publisher for each domain. Creating a second publisher for
        /// the same domain fails with <c>ConflictException</c>, unless the request repeats the
        /// original <c>clientToken</c>, which returns the existing publisher. The request also
        /// fails with <c>ConflictException</c> if another account has already verified the domain.
        /// If your account has reached its publisher quota, the request fails with <c>ServiceQuotaExceededException</c>.
        /// You can delete an unused publisher or request a quota increase.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePublisher service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/CreatePublisher">REST API Reference for CreatePublisher Operation</seealso>
        Task<CreatePublisherResponse> CreatePublisherAsync(CreatePublisherRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new registry, a catalog that organizes registry records and defines their
        /// discovery authorization and record approval behavior. Creation is asynchronous: the
        /// registry begins in the CREATING status and becomes usable once it reaches READY.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateRegistry service method.</param>
        /// <returns>The response from the CreateRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/CreateRegistry">REST API Reference for CreateRegistry Operation</seealso>
        CreateRegistryResponse CreateRegistry(CreateRegistryRequest request);
#endif

        /// <summary>
        /// Creates a new registry, a catalog that organizes registry records and defines their
        /// discovery authorization and record approval behavior. Creation is asynchronous: the
        /// registry begins in the CREATING status and becomes usable once it reaches READY.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateRegistry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/CreateRegistry">REST API Reference for CreateRegistry Operation</seealso>
        Task<CreateRegistryResponse> CreateRegistryAsync(CreateRegistryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a registry record within a registry. A registry record describes a discoverable
        /// resource, such as an MCP server, an agent, an agent skill, or a custom resource. For
        /// an agent skill, you can upload a skill package in <c>artifact</c>, or synchronize
        /// the skill from an Amazon S3 or GitHub source. Creation is asynchronous: the operation
        /// returns the record with the <c>CREATING</c> status while the registry processes it.
        /// If a GitHub user must first authorize access to the source, the operation returns
        /// the record with the <c>CREATE_PENDING_AUTH</c> status instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateRegistryRecord service method.</param>
        /// <returns>The response from the CreateRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/CreateRegistryRecord">REST API Reference for CreateRegistryRecord Operation</seealso>
        CreateRegistryRecordResponse CreateRegistryRecord(CreateRegistryRecordRequest request);
#endif

        /// <summary>
        /// Creates a registry record within a registry. A registry record describes a discoverable
        /// resource, such as an MCP server, an agent, an agent skill, or a custom resource. For
        /// an agent skill, you can upload a skill package in <c>artifact</c>, or synchronize
        /// the skill from an Amazon S3 or GitHub source. Creation is asynchronous: the operation
        /// returns the record with the <c>CREATING</c> status while the registry processes it.
        /// If a GitHub user must first authorize access to the source, the operation returns
        /// the record with the <c>CREATE_PENDING_AUTH</c> status instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateRegistryRecord service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/CreateRegistryRecord">REST API Reference for CreateRegistryRecord Operation</seealso>
        Task<CreateRegistryRecordResponse> CreateRegistryRecordAsync(CreateRegistryRecordRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a publisher. You can't delete a publisher that has registry record associations.
        /// Call <c>DisassociatePublisher</c> for each associated registry record first. The request
        /// fails with <c>ConflictException</c> while the publisher has associations or while
        /// another delete of the publisher is in progress. Association removals can take a few
        /// seconds to take effect, so a delete that follows a disassociation can briefly fail
        /// with <c>ConflictException</c>. Retry after a short wait. If the publisher ARN is in
        /// your account and the publisher doesn't exist, the request fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePublisher service method.</param>
        /// <returns>The response from the DeletePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DeletePublisher">REST API Reference for DeletePublisher Operation</seealso>
        DeletePublisherResponse DeletePublisher(DeletePublisherRequest request);
#endif

        /// <summary>
        /// Deletes a publisher. You can't delete a publisher that has registry record associations.
        /// Call <c>DisassociatePublisher</c> for each associated registry record first. The request
        /// fails with <c>ConflictException</c> while the publisher has associations or while
        /// another delete of the publisher is in progress. Association removals can take a few
        /// seconds to take effect, so a delete that follows a disassociation can briefly fail
        /// with <c>ConflictException</c>. Retry after a short wait. If the publisher ARN is in
        /// your account and the publisher doesn't exist, the request fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePublisher service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DeletePublisher">REST API Reference for DeletePublisher Operation</seealso>
        Task<DeletePublisherResponse> DeletePublisherAsync(DeletePublisherRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a registry. Deletion is asynchronous: the registry transitions to the DELETING
        /// status and is removed along with its registry records.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteRegistry service method.</param>
        /// <returns>The response from the DeleteRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DeleteRegistry">REST API Reference for DeleteRegistry Operation</seealso>
        DeleteRegistryResponse DeleteRegistry(DeleteRegistryRequest request);
#endif

        /// <summary>
        /// Deletes a registry. Deletion is asynchronous: the registry transitions to the DELETING
        /// status and is removed along with its registry records.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteRegistry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DeleteRegistry">REST API Reference for DeleteRegistry Operation</seealso>
        Task<DeleteRegistryResponse> DeleteRegistryAsync(DeleteRegistryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a registry record
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteRegistryRecord service method.</param>
        /// <returns>The response from the DeleteRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DeleteRegistryRecord">REST API Reference for DeleteRegistryRecord Operation</seealso>
        DeleteRegistryRecordResponse DeleteRegistryRecord(DeleteRegistryRecordRequest request);
#endif

        /// <summary>
        /// Deletes a registry record
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteRegistryRecord service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DeleteRegistryRecord">REST API Reference for DeleteRegistryRecord Operation</seealso>
        Task<DeleteRegistryRecordResponse> DeleteRegistryRecordAsync(DeleteRegistryRecordRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes the publisher association from a registry record and releases the record's
        /// public identifier. Disassociating a registry record that has no association succeeds.
        /// If another account created the association, the request fails with <c>AccessDeniedException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociatePublisher service method.</param>
        /// <returns>The response from the DisassociatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DisassociatePublisher">REST API Reference for DisassociatePublisher Operation</seealso>
        DisassociatePublisherResponse DisassociatePublisher(DisassociatePublisherRequest request);
#endif

        /// <summary>
        /// Removes the publisher association from a registry record and releases the record's
        /// public identifier. Disassociating a registry record that has no association succeeds.
        /// If another account created the association, the request fails with <c>AccessDeniedException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociatePublisher service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/DisassociatePublisher">REST API Reference for DisassociatePublisher Operation</seealso>
        Task<DisassociatePublisherResponse> DisassociatePublisherAsync(DisassociatePublisherRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Gets a publisher, including its domain verification status and the Domain Name System
        /// (DNS) challenge for its domain. If the publisher ARN is in your account and the publisher
        /// doesn't exist, the request fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPublisher service method.</param>
        /// <returns>The response from the GetPublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/GetPublisher">REST API Reference for GetPublisher Operation</seealso>
        GetPublisherResponse GetPublisher(GetPublisherRequest request);
#endif

        /// <summary>
        /// Gets a publisher, including its domain verification status and the Domain Name System
        /// (DNS) challenge for its domain. If the publisher ARN is in your account and the publisher
        /// doesn't exist, the request fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPublisher service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/GetPublisher">REST API Reference for GetPublisher Operation</seealso>
        Task<GetPublisherResponse> GetPublisherAsync(GetPublisherRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Gets a registry by identifier (ARN or ID)
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRegistry service method.</param>
        /// <returns>The response from the GetRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/GetRegistry">REST API Reference for GetRegistry Operation</seealso>
        GetRegistryResponse GetRegistry(GetRegistryRequest request);
#endif

        /// <summary>
        /// Gets a registry by identifier (ARN or ID)
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRegistry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/GetRegistry">REST API Reference for GetRegistry Operation</seealso>
        Task<GetRegistryResponse> GetRegistryAsync(GetRegistryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the details of a registry record. The response describes the record's latest
        /// revision, including a revision that isn't approved yet. For a skill record, the operation
        /// also returns the skill package in <c>artifact</c> and the source that the registry
        /// last synchronized the skill from in <c>synchronizedSource</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRegistryRecord service method.</param>
        /// <returns>The response from the GetRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/GetRegistryRecord">REST API Reference for GetRegistryRecord Operation</seealso>
        GetRegistryRecordResponse GetRegistryRecord(GetRegistryRecordRequest request);
#endif

        /// <summary>
        /// Retrieves the details of a registry record. The response describes the record's latest
        /// revision, including a revision that isn't approved yet. For a skill record, the operation
        /// also returns the skill package in <c>artifact</c> and the source that the registry
        /// last synchronized the skill from in <c>synchronizedSource</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRegistryRecord service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/GetRegistryRecord">REST API Reference for GetRegistryRecord Operation</seealso>
        Task<GetRegistryRecordResponse> GetRegistryRecordAsync(GetRegistryRecordRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the registry record associations that your account created. Specify <c>publisherArn</c>
        /// to list only the associations for that publisher, or omit it to list associations
        /// across all of your publishers. Results are eventually consistent, so an association
        /// that you just created or removed can take a few seconds to appear in or disappear
        /// from the list.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPublisherAssociations service method.</param>
        /// <returns>The response from the ListPublisherAssociations service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListPublisherAssociations">REST API Reference for ListPublisherAssociations Operation</seealso>
        ListPublisherAssociationsResponse ListPublisherAssociations(ListPublisherAssociationsRequest request);
#endif

        /// <summary>
        /// Lists the registry record associations that your account created. Specify <c>publisherArn</c>
        /// to list only the associations for that publisher, or omit it to list associations
        /// across all of your publishers. Results are eventually consistent, so an association
        /// that you just created or removed can take a few seconds to appear in or disappear
        /// from the list.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPublisherAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPublisherAssociations service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListPublisherAssociations">REST API Reference for ListPublisherAssociations Operation</seealso>
        Task<ListPublisherAssociationsResponse> ListPublisherAssociationsAsync(ListPublisherAssociationsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the publishers that your account owns, followed by the <c>ACTIVE</c> publishers
        /// that are shared with your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPublishers service method.</param>
        /// <returns>The response from the ListPublishers service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListPublishers">REST API Reference for ListPublishers Operation</seealso>
        ListPublishersResponse ListPublishers(ListPublishersRequest request);
#endif

        /// <summary>
        /// Lists the publishers that your account owns, followed by the <c>ACTIVE</c> publishers
        /// that are shared with your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPublishers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPublishers service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListPublishers">REST API Reference for ListPublishers Operation</seealso>
        Task<ListPublishersResponse> ListPublishersAsync(ListPublishersRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the registries in the caller's account and Region, with optional filtering by
        /// status and discovery authorizer type
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRegistries service method.</param>
        /// <returns>The response from the ListRegistries service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListRegistries">REST API Reference for ListRegistries Operation</seealso>
        ListRegistriesResponse ListRegistries(ListRegistriesRequest request);
#endif

        /// <summary>
        /// Lists the registries in the caller's account and Region, with optional filtering by
        /// status and discovery authorizer type
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRegistries service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListRegistries service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListRegistries">REST API Reference for ListRegistries Operation</seealso>
        Task<ListRegistriesResponse> ListRegistriesAsync(ListRegistriesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the registry records within a registry, with optional filtering by name, status,
        /// and record type
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRegistryRecords service method.</param>
        /// <returns>The response from the ListRegistryRecords service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListRegistryRecords">REST API Reference for ListRegistryRecords Operation</seealso>
        ListRegistryRecordsResponse ListRegistryRecords(ListRegistryRecordsRequest request);
#endif

        /// <summary>
        /// Lists the registry records within a registry, with optional filtering by name, status,
        /// and record type
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRegistryRecords service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListRegistryRecords service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListRegistryRecords">REST API Reference for ListRegistryRecords Operation</seealso>
        Task<ListRegistryRecordsResponse> ListRegistryRecordsAsync(ListRegistryRecordsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags associated with the specified Amazon Web Services Agent Registry resource.
        /// Returns the current tag key-value pairs on the resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags associated with the specified Amazon Web Services Agent Registry resource.
        /// Returns the current tag key-value pairs on the resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Quarantines the workload that a registry record describes. The service denies invocations
        /// of the workload and stops its active sessions. The operation is asynchronous, so call
        /// <c>GetRegistryRecord</c> to check the quarantine status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QuarantineRegisteredWorkload service method.</param>
        /// <returns>The response from the QuarantineRegisteredWorkload service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/QuarantineRegisteredWorkload">REST API Reference for QuarantineRegisteredWorkload Operation</seealso>
        QuarantineRegisteredWorkloadResponse QuarantineRegisteredWorkload(QuarantineRegisteredWorkloadRequest request);
#endif

        /// <summary>
        /// Quarantines the workload that a registry record describes. The service denies invocations
        /// of the workload and stops its active sessions. The operation is asynchronous, so call
        /// <c>GetRegistryRecord</c> to check the quarantine status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the QuarantineRegisteredWorkload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the QuarantineRegisteredWorkload service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/QuarantineRegisteredWorkload">REST API Reference for QuarantineRegisteredWorkload Operation</seealso>
        Task<QuarantineRegisteredWorkloadResponse> QuarantineRegisteredWorkloadAsync(QuarantineRegisteredWorkloadRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Submits a DRAFT registry record for approval, moving it into the registry's approval
        /// workflow. Depending on the registry's approval configuration, the record is either
        /// auto-approved or set to PENDING_APPROVAL for a curator to approve or reject.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SubmitRegistryRecordForApproval service method.</param>
        /// <returns>The response from the SubmitRegistryRecordForApproval service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/SubmitRegistryRecordForApproval">REST API Reference for SubmitRegistryRecordForApproval Operation</seealso>
        SubmitRegistryRecordForApprovalResponse SubmitRegistryRecordForApproval(SubmitRegistryRecordForApprovalRequest request);
#endif

        /// <summary>
        /// Submits a DRAFT registry record for approval, moving it into the registry's approval
        /// workflow. Depending on the registry's approval configuration, the record is either
        /// auto-approved or set to PENDING_APPROVAL for a curator to approve or reject.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SubmitRegistryRecordForApproval service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SubmitRegistryRecordForApproval service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/SubmitRegistryRecordForApproval">REST API Reference for SubmitRegistryRecordForApproval Operation</seealso>
        Task<SubmitRegistryRecordForApprovalResponse> SubmitRegistryRecordForApprovalAsync(SubmitRegistryRecordForApprovalRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites one or more tags for the specified Amazon Web Services Agent Registry
        /// resource. Tags are key-value pairs that you can use to categorize and manage Amazon
        /// Web Services resources. If a tag with the same key already exists on the resource,
        /// the service replaces its value with the value you specify.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or overwrites one or more tags for the specified Amazon Web Services Agent Registry
        /// resource. Tags are key-value pairs that you can use to categorize and manage Amazon
        /// Web Services resources. If a tag with the same key already exists on the resource,
        /// the service replaces its value with the value you specify.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lifts the quarantine on the workload that a registry record describes. You can call
        /// this operation from any registry that has auto-detection enabled and whose auto-detected
        /// record comes from the quarantined workload. This operation is asynchronous. Call <c>GetRegistryRecord</c>
        /// to confirm that the record no longer has a quarantine status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UnquarantineRegisteredWorkload service method.</param>
        /// <returns>The response from the UnquarantineRegisteredWorkload service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UnquarantineRegisteredWorkload">REST API Reference for UnquarantineRegisteredWorkload Operation</seealso>
        UnquarantineRegisteredWorkloadResponse UnquarantineRegisteredWorkload(UnquarantineRegisteredWorkloadRequest request);
#endif

        /// <summary>
        /// Lifts the quarantine on the workload that a registry record describes. You can call
        /// this operation from any registry that has auto-detection enabled and whose auto-detected
        /// record comes from the quarantined workload. This operation is asynchronous. Call <c>GetRegistryRecord</c>
        /// to confirm that the record no longer has a quarantine status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UnquarantineRegisteredWorkload service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UnquarantineRegisteredWorkload service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UnquarantineRegisteredWorkload">REST API Reference for UnquarantineRegisteredWorkload Operation</seealso>
        Task<UnquarantineRegisteredWorkloadResponse> UnquarantineRegisteredWorkloadAsync(UnquarantineRegisteredWorkloadRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes one or more tags from the specified Amazon Web Services Agent Registry resource.
        /// The operation removes only the tags whose keys you supply; other tags on the resource
        /// remain unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes one or more tags from the specified Amazon Web Services Agent Registry resource.
        /// The operation removes only the tags whose keys you supply; other tags on the resource
        /// remain unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Records a curator's decision, <c>APPROVED</c> or <c>REJECTED</c>, on the publisher
        /// association of a registry record. Repeating the decision that the association already
        /// has changes nothing. The same <c>approvalStatus</c> with a different <c>approvalStatusReason</c>
        /// updates the reason. If you have no access to a publisher association for the registry
        /// record, the request fails with <c>AccessDeniedException</c>. The request fails with
        /// <c>ConflictException</c> if the association isn't in a status that accepts the decision,
        /// such as <c>SUSPENDED</c>, or if it changed while the request was being applied. Get
        /// the association again before you decide whether to resubmit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePublisherAssociationApprovalStatus service method.</param>
        /// <returns>The response from the UpdatePublisherAssociationApprovalStatus service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdatePublisherAssociationApprovalStatus">REST API Reference for UpdatePublisherAssociationApprovalStatus Operation</seealso>
        UpdatePublisherAssociationApprovalStatusResponse UpdatePublisherAssociationApprovalStatus(UpdatePublisherAssociationApprovalStatusRequest request);
#endif

        /// <summary>
        /// Records a curator's decision, <c>APPROVED</c> or <c>REJECTED</c>, on the publisher
        /// association of a registry record. Repeating the decision that the association already
        /// has changes nothing. The same <c>approvalStatus</c> with a different <c>approvalStatusReason</c>
        /// updates the reason. If you have no access to a publisher association for the registry
        /// record, the request fails with <c>AccessDeniedException</c>. The request fails with
        /// <c>ConflictException</c> if the association isn't in a status that accepts the decision,
        /// such as <c>SUSPENDED</c>, or if it changed while the request was being applied. Get
        /// the association again before you decide whether to resubmit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePublisherAssociationApprovalStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePublisherAssociationApprovalStatus service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdatePublisherAssociationApprovalStatus">REST API Reference for UpdatePublisherAssociationApprovalStatus Operation</seealso>
        Task<UpdatePublisherAssociationApprovalStatusResponse> UpdatePublisherAssociationApprovalStatusAsync(UpdatePublisherAssociationApprovalStatusRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing registry. This operation uses PATCH semantics: specify only the
        /// fields you want to change, and omit the rest to leave them unchanged. Updates are
        /// applied asynchronously and the registry transitions to the UPDATING status while they
        /// are processed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateRegistry service method.</param>
        /// <returns>The response from the UpdateRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdateRegistry">REST API Reference for UpdateRegistry Operation</seealso>
        UpdateRegistryResponse UpdateRegistry(UpdateRegistryRequest request);
#endif

        /// <summary>
        /// Updates an existing registry. This operation uses PATCH semantics: specify only the
        /// fields you want to change, and omit the rest to leave them unchanged. Updates are
        /// applied asynchronously and the registry transitions to the UPDATING status while they
        /// are processed.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateRegistry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateRegistry service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdateRegistry">REST API Reference for UpdateRegistry Operation</seealso>
        Task<UpdateRegistryResponse> UpdateRegistryAsync(UpdateRegistryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a registry record. The update is asynchronous: the operation returns the record
        /// with the <c>UPDATING</c> status while the registry processes it. If a GitHub user
        /// must first authorize access to the record's skill source, the operation returns the
        /// record with the <c>UPDATE_PENDING_AUTH</c> status instead. Fields that use update
        /// wrappers follow PATCH semantics: omit the field to leave it unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateRegistryRecord service method.</param>
        /// <returns>The response from the UpdateRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdateRegistryRecord">REST API Reference for UpdateRegistryRecord Operation</seealso>
        UpdateRegistryRecordResponse UpdateRegistryRecord(UpdateRegistryRecordRequest request);
#endif

        /// <summary>
        /// Updates a registry record. The update is asynchronous: the operation returns the record
        /// with the <c>UPDATING</c> status while the registry processes it. If a GitHub user
        /// must first authorize access to the record's skill source, the operation returns the
        /// record with the <c>UPDATE_PENDING_AUTH</c> status instead. Fields that use update
        /// wrappers follow PATCH semantics: omit the field to leave it unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateRegistryRecord service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateRegistryRecord service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdateRegistryRecord">REST API Reference for UpdateRegistryRecord Operation</seealso>
        Task<UpdateRegistryRecordResponse> UpdateRegistryRecordAsync(UpdateRegistryRecordRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates the status of a registry record as part of the registry's curation workflow,
        /// for example to approve or reject a record that is pending approval, or to deprecate
        /// an approved record so that it is no longer discoverable
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateRegistryRecordStatus service method.</param>
        /// <returns>The response from the UpdateRegistryRecordStatus service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdateRegistryRecordStatus">REST API Reference for UpdateRegistryRecordStatus Operation</seealso>
        UpdateRegistryRecordStatusResponse UpdateRegistryRecordStatus(UpdateRegistryRecordStatusRequest request);
#endif

        /// <summary>
        /// Updates the status of a registry record as part of the registry's curation workflow,
        /// for example to approve or reject a record that is pending approval, or to deprecate
        /// an approved record so that it is no longer discoverable
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateRegistryRecordStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateRegistryRecordStatus service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/UpdateRegistryRecordStatus">REST API Reference for UpdateRegistryRecordStatus Operation</seealso>
        Task<UpdateRegistryRecordStatusResponse> UpdateRegistryRecordStatusAsync(UpdateRegistryRecordStatusRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Restarts domain verification for a publisher that is <c>FAILED</c> or <c>SUSPENDED</c>.
        /// The publisher returns to <c>ACTION_REQUIRED</c> with a new <c>domainChallenge</c>,
        /// which the response includes. Update the Domain Name System (DNS) TXT record with the
        /// new <c>recordValue</c>. The previous value no longer verifies the domain. The request
        /// fails with <c>ConflictException</c> if the publisher is <c>ACTIVE</c>, verification
        /// is already in progress (<c>ACTION_REQUIRED</c>), or the publisher is being deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ValidatePublisher service method.</param>
        /// <returns>The response from the ValidatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ValidatePublisher">REST API Reference for ValidatePublisher Operation</seealso>
        ValidatePublisherResponse ValidatePublisher(ValidatePublisherRequest request);
#endif

        /// <summary>
        /// Restarts domain verification for a publisher that is <c>FAILED</c> or <c>SUSPENDED</c>.
        /// The publisher returns to <c>ACTION_REQUIRED</c> with a new <c>domainChallenge</c>,
        /// which the response includes. Update the Domain Name System (DNS) TXT record with the
        /// new <c>recordValue</c>. The previous value no longer verifies the domain. The request
        /// fails with <c>ConflictException</c> if the publisher is <c>ACTIVE</c>, verification
        /// is already in progress (<c>ACTION_REQUIRED</c>), or the publisher is being deleted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ValidatePublisher service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ValidatePublisher service method, as returned by AgentRegistryControl.</returns>
        /// <exception cref="Amazon.AgentRegistryControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the requested action.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.InternalServerException">
        /// The request failed due to an unexpected internal error; the caller may retry.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ThrottlingException">
        /// The request was denied due to request throttling; the caller may retry after a delay.
        /// </exception>
        /// <exception cref="Amazon.AgentRegistryControl.Model.ValidationException">
        /// The request failed validation of one or more input fields.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/agent-registry-control-2025-12-01/ValidatePublisher">REST API Reference for ValidatePublisher Operation</seealso>
        Task<ValidatePublisherResponse> ValidatePublisherAsync(ValidatePublisherRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonAgentRegistryControlConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonAgentRegistryControlConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonAgentRegistryControlConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonAgentRegistryControlConfig to create AmazonAgentRegistryControlClient");
            }

            return awsCredentials == null ?
                    new AmazonAgentRegistryControlClient(serviceClientConfig) :
                    new AmazonAgentRegistryControlClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
