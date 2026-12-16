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
using Amazon.CODAAccess.Model;

#pragma warning disable CS1570

namespace Amazon.CODAAccess
{
    /// <summary>
    /// <para>Interface for accessing CODAAccess</para>
    ///
    /// Amazon Web Services IAM CODA Access provides access to the IAM role that a capability
    /// grant has in its linked account. An operator is a principal that an access group's
    /// resource policy allows to call IssueGrantContext. The operator specifies an access
    /// group and a capability grant. If the access group's resource policy allows the operator,
    /// the grant is associated with the access group, the grant is <c>ACTIVE</c>, and its
    /// delegation is <c>ACCEPTED</c>, IAM CODA returns a grant context, which the operator
    /// presents to the STS AssumeRole operation to obtain credentials. No grant context is
    /// issued for a <c>DELEGATION_ONLY</c> grant, which has no role. Capability providers
    /// call the IssueGrantContext operation of IAM CODA Capability instead. To manage capabilities,
    /// delegations, and access groups, use the IAM CODA API.
    /// </summary>
    public partial interface IAmazonCODAAccess : IAmazonService, IDisposable
    {
#if NETFRAMEWORK
        /// <summary>
        /// Returns a grant context for a capability grant. To assume the grant's role, call the
        /// STS AssumeRole operation with the grant context's <c>RoleArn</c> as the role to assume
        /// and its <c>ProvidedContext</c> as an entry in <c>ProvidedContexts</c>. You must have
        /// permission for <c>sts:AssumeRole</c> and <c>sts:SetContext</c> on the role.
        /// 
        ///  
        /// <para>
        /// The access group's resource policy must allow you, and the grant must be associated
        /// with the access group. The grant must be <c>ACTIVE</c> and of type <c>DELEGATION_AND_ACCESS</c>,
        /// and its delegation must be <c>ACCEPTED</c> and not about to expire. Otherwise, or
        /// if the access group or the grant does not exist or is not in your account, the operation
        /// fails with <c>AccessDeniedException</c>. The session context mapping of your account
        /// must set <c>Operator</c> and <c>OperatorEntity</c>, and both must resolve for the
        /// calling principal; otherwise, the operation fails with <c>ValidationException</c>.
        /// </para>
        ///  
        /// <para>
        /// The grant context is valid only for the calling principal and only for the role in
        /// its <c>RoleArn</c>. The session that you obtain lasts up to 1 hour and ends no later
        /// than the delegation's <c>ExpiresAt</c>. IAM CODA does not issue credentials, and a
        /// grant context does not guarantee that the role's trust policy allows you to assume
        /// the role. Each call returns a new grant context, and an unused grant context expires.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueGrantContext service method.</param>
        /// <returns>The response from the IssueGrantContext service method, as returned by CODAAccess.</returns>
        /// <exception cref="Amazon.CODAAccess.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-access-2026-10-07/IssueGrantContext">REST API Reference for IssueGrantContext Operation</seealso>
        IssueGrantContextResponse IssueGrantContext(IssueGrantContextRequest request);
#endif

        /// <summary>
        /// Returns a grant context for a capability grant. To assume the grant's role, call the
        /// STS AssumeRole operation with the grant context's <c>RoleArn</c> as the role to assume
        /// and its <c>ProvidedContext</c> as an entry in <c>ProvidedContexts</c>. You must have
        /// permission for <c>sts:AssumeRole</c> and <c>sts:SetContext</c> on the role.
        /// 
        ///  
        /// <para>
        /// The access group's resource policy must allow you, and the grant must be associated
        /// with the access group. The grant must be <c>ACTIVE</c> and of type <c>DELEGATION_AND_ACCESS</c>,
        /// and its delegation must be <c>ACCEPTED</c> and not about to expire. Otherwise, or
        /// if the access group or the grant does not exist or is not in your account, the operation
        /// fails with <c>AccessDeniedException</c>. The session context mapping of your account
        /// must set <c>Operator</c> and <c>OperatorEntity</c>, and both must resolve for the
        /// calling principal; otherwise, the operation fails with <c>ValidationException</c>.
        /// </para>
        ///  
        /// <para>
        /// The grant context is valid only for the calling principal and only for the role in
        /// its <c>RoleArn</c>. The session that you obtain lasts up to 1 hour and ends no later
        /// than the delegation's <c>ExpiresAt</c>. IAM CODA does not issue credentials, and a
        /// grant context does not guarantee that the role's trust policy allows you to assume
        /// the role. Each call returns a new grant context, and an unused grant context expires.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueGrantContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the IssueGrantContext service method, as returned by CODAAccess.</returns>
        /// <exception cref="Amazon.CODAAccess.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-access-2026-10-07/IssueGrantContext">REST API Reference for IssueGrantContext Operation</seealso>
        Task<IssueGrantContextResponse> IssueGrantContextAsync(IssueGrantContextRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonCODAAccessConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonCODAAccessConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonCODAAccessConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonCODAAccessConfig to create AmazonCODAAccessClient");
            }

            return awsCredentials == null ?
                    new AmazonCODAAccessClient(serviceClientConfig) :
                    new AmazonCODAAccessClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
