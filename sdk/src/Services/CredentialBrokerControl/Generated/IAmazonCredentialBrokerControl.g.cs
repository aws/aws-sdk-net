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
using Amazon.CredentialBrokerControl.Model;

#pragma warning disable CS1570

namespace Amazon.CredentialBrokerControl
{
    /// <summary>
    /// <para>Interface for accessing CredentialBrokerControl</para>
    ///
    /// AWS IAM CredentialBroker Control 
    /// <para>
    /// AWS IAM CredentialBroker obtains, refreshes, authorizes and vaults credentials issued
    /// by external identity providers and authorization servers on behalf of your workloads,
    /// so the workloads never handle long-lived secrets directly.
    /// </para>
    /// </summary>
    public partial interface IAmazonCredentialBrokerControl : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        ICredentialBrokerControlPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a CredentialProvider under a parent CredentialProviderPool. The provider type
        /// is determined by which member of <c>providerConfigurationInput</c> you set: <c>oauthConfiguration</c>
        /// creates an <c>OAUTH</c> provider, <c>apiKeyConfiguration</c> an <c>API_KEY</c> provider.
        /// Set exactly one. The operation always returns 202 Accepted.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The provider is returned with a transitional <c>status</c>
        /// and reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProvider</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// Credentials this provider caches are encrypted under the parent pool's encryption
        /// configuration unless the provider overrides it. Within <c>oauthConfiguration</c>,
        /// set <c>providerEncryptionConfiguration</c> to a customer managed key to use that key
        /// in place of the pool's, or to <c>inheritFromPool</c> to follow the pool. A provider
        /// cannot select service-managed encryption on its own, the only way to use the service-owned
        /// key is to inherit it from a pool configured that way. An OAuth provider's response
        /// reports which applies in <c>encryptionSource</c>, as <c>INHERITED</c> or <c>PROVIDER_OVERRIDE</c>,
        /// alongside the resolved <c>encryptionConfiguration</c>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> when you supply the credential value instead,
        /// so that the service stores it in a secret it creates; and <c>kms:CreateGrant</c>,
        /// <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>,
        /// <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer
        /// managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProvider service method.</param>
        /// <returns>The response from the CreateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProvider">REST API Reference for CreateCredentialProvider Operation</seealso>
        CreateCredentialProviderResponse CreateCredentialProvider(CreateCredentialProviderRequest request);
#endif

        /// <summary>
        /// Creates a CredentialProvider under a parent CredentialProviderPool. The provider type
        /// is determined by which member of <c>providerConfigurationInput</c> you set: <c>oauthConfiguration</c>
        /// creates an <c>OAUTH</c> provider, <c>apiKeyConfiguration</c> an <c>API_KEY</c> provider.
        /// Set exactly one. The operation always returns 202 Accepted.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The provider is returned with a transitional <c>status</c>
        /// and reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProvider</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// Credentials this provider caches are encrypted under the parent pool's encryption
        /// configuration unless the provider overrides it. Within <c>oauthConfiguration</c>,
        /// set <c>providerEncryptionConfiguration</c> to a customer managed key to use that key
        /// in place of the pool's, or to <c>inheritFromPool</c> to follow the pool. A provider
        /// cannot select service-managed encryption on its own, the only way to use the service-owned
        /// key is to inherit it from a pool configured that way. An OAuth provider's response
        /// reports which applies in <c>encryptionSource</c>, as <c>INHERITED</c> or <c>PROVIDER_OVERRIDE</c>,
        /// alongside the resolved <c>encryptionConfiguration</c>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> when you supply the credential value instead,
        /// so that the service stores it in a secret it creates; and <c>kms:CreateGrant</c>,
        /// <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>,
        /// <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer
        /// managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProvider">REST API Reference for CreateCredentialProvider Operation</seealso>
        Task<CreateCredentialProviderResponse> CreateCredentialProviderAsync(CreateCredentialProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a CredentialProviderPool. The customer provides the pool name; the service
        /// generates the pool id and ARN.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The operation returns the pool with a transitional <c>status</c>,
        /// and the pool reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// The encryption configuration you set here governs every credential provider in the
        /// pool: a provider encrypts the credentials it caches under the pool's configuration
        /// unless it overrides that with a customer managed key of its own. A provider that inherits
        /// follows the pool, so setting or changing the pool's key later moves those providers
        /// onto the new key, while a provider that set its own key is unaffected.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> this operation needs additional permissions depending
        /// on how you configure the pool. If you associate an IAM Identity Center instance, you
        /// also need <c>sso:CreateApplication</c>, <c>sso:PutApplicationAuthenticationMethod</c>,
        /// <c>sso:PutApplicationGrant</c>, and <c>sso:PutApplicationAssignmentConfiguration</c>.
        /// If you encrypt with a customer managed KMS key, you also need <c>kms:CreateGrant</c>
        /// and <c>kms:DescribeKey</c> on that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProviderPool service method.</param>
        /// <returns>The response from the CreateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProviderPool">REST API Reference for CreateCredentialProviderPool Operation</seealso>
        CreateCredentialProviderPoolResponse CreateCredentialProviderPool(CreateCredentialProviderPoolRequest request);
#endif

        /// <summary>
        /// Creates a CredentialProviderPool. The customer provides the pool name; the service
        /// generates the pool id and ARN.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The operation returns the pool with a transitional <c>status</c>,
        /// and the pool reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// The encryption configuration you set here governs every credential provider in the
        /// pool: a provider encrypts the credentials it caches under the pool's configuration
        /// unless it overrides that with a customer managed key of its own. A provider that inherits
        /// follows the pool, so setting or changing the pool's key later moves those providers
        /// onto the new key, while a provider that set its own key is unaffected.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> this operation needs additional permissions depending
        /// on how you configure the pool. If you associate an IAM Identity Center instance, you
        /// also need <c>sso:CreateApplication</c>, <c>sso:PutApplicationAuthenticationMethod</c>,
        /// <c>sso:PutApplicationGrant</c>, and <c>sso:PutApplicationAssignmentConfiguration</c>.
        /// If you encrypt with a customer managed KMS key, you also need <c>kms:CreateGrant</c>
        /// and <c>kms:DescribeKey</c> on that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProviderPool">REST API Reference for CreateCredentialProviderPool Operation</seealso>
        Task<CreateCredentialProviderPoolResponse> CreateCredentialProviderPoolAsync(CreateCredentialProviderPoolRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Accepts an asynchronous request to delete a CredentialProvider of any provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProvider</c> until it returns a
        /// resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>secretsmanager:DeleteSecret</c> on your behalf, but only when the provider's
        /// credential is held in a secret the service created. A provider that references a secret
        /// you own leaves that secret untouched.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProvider service method.</param>
        /// <returns>The response from the DeleteCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProvider">REST API Reference for DeleteCredentialProvider Operation</seealso>
        DeleteCredentialProviderResponse DeleteCredentialProvider(DeleteCredentialProviderRequest request);
#endif

        /// <summary>
        /// Accepts an asynchronous request to delete a CredentialProvider of any provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProvider</c> until it returns a
        /// resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>secretsmanager:DeleteSecret</c> on your behalf, but only when the provider's
        /// credential is held in a secret the service created. A provider that references a secret
        /// you own leaves that secret untouched.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProvider">REST API Reference for DeleteCredentialProvider Operation</seealso>
        Task<DeleteCredentialProviderResponse> DeleteCredentialProviderAsync(DeleteCredentialProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a CredentialProviderPool. Deletion is asynchronous; the pool transitions to
        /// DELETING.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProviderPool</c> until it returns
        /// a resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>sso:DeleteApplication</c> on your behalf, but only when the pool is associated
        /// with an IAM Identity Center instance.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProviderPool service method.</param>
        /// <returns>The response from the DeleteCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProviderPool">REST API Reference for DeleteCredentialProviderPool Operation</seealso>
        DeleteCredentialProviderPoolResponse DeleteCredentialProviderPool(DeleteCredentialProviderPoolRequest request);
#endif

        /// <summary>
        /// Deletes a CredentialProviderPool. Deletion is asynchronous; the pool transitions to
        /// DELETING.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProviderPool</c> until it returns
        /// a resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>sso:DeleteApplication</c> on your behalf, but only when the pool is associated
        /// with an IAM Identity Center instance.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProviderPool">REST API Reference for DeleteCredentialProviderPool Operation</seealso>
        Task<DeleteCredentialProviderPoolResponse> DeleteCredentialProviderPoolAsync(DeleteCredentialProviderPoolRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a CredentialProvider of any provider type. Credential material is never
        /// returned: the response reports the Amazon Resource Name of the secret holding each
        /// credential, not its value. Nor does the response include the provider's tags; call
        /// <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the provider
        /// no longer exists, so this operation returns <c>ResourceNotFoundException</c> rather
        /// than a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProvider service method.</param>
        /// <returns>The response from the GetCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProvider">REST API Reference for GetCredentialProvider Operation</seealso>
        GetCredentialProviderResponse GetCredentialProvider(GetCredentialProviderRequest request);
#endif

        /// <summary>
        /// Retrieves a CredentialProvider of any provider type. Credential material is never
        /// returned: the response reports the Amazon Resource Name of the secret holding each
        /// credential, not its value. Nor does the response include the provider's tags; call
        /// <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the provider
        /// no longer exists, so this operation returns <c>ResourceNotFoundException</c> rather
        /// than a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProvider">REST API Reference for GetCredentialProvider Operation</seealso>
        Task<GetCredentialProviderResponse> GetCredentialProviderAsync(GetCredentialProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a CredentialProviderPool by identifier. The response does not include the
        /// pool's tags; call <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the pool no
        /// longer exists, so this operation returns <c>ResourceNotFoundException</c> rather than
        /// a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProviderPool service method.</param>
        /// <returns>The response from the GetCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProviderPool">REST API Reference for GetCredentialProviderPool Operation</seealso>
        GetCredentialProviderPoolResponse GetCredentialProviderPool(GetCredentialProviderPoolRequest request);
#endif

        /// <summary>
        /// Retrieves a CredentialProviderPool by identifier. The response does not include the
        /// pool's tags; call <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the pool no
        /// longer exists, so this operation returns <c>ResourceNotFoundException</c> rather than
        /// a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProviderPool">REST API Reference for GetCredentialProviderPool Operation</seealso>
        Task<GetCredentialProviderPoolResponse> GetCredentialProviderPoolAsync(GetCredentialProviderPoolRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the CredentialProviderPools in your account, optionally filtered by name substring.
        /// Each entry is a summary that omits the pool's encryption and IAM Identity Center configuration;
        /// call <c>GetCredentialProviderPool</c> for a single pool's full detail.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviderPools service method.</param>
        /// <returns>The response from the ListCredentialProviderPools service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviderPools">REST API Reference for ListCredentialProviderPools Operation</seealso>
        ListCredentialProviderPoolsResponse ListCredentialProviderPools(ListCredentialProviderPoolsRequest request);
#endif

        /// <summary>
        /// Lists the CredentialProviderPools in your account, optionally filtered by name substring.
        /// Each entry is a summary that omits the pool's encryption and IAM Identity Center configuration;
        /// call <c>GetCredentialProviderPool</c> for a single pool's full detail.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviderPools service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCredentialProviderPools service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviderPools">REST API Reference for ListCredentialProviderPools Operation</seealso>
        Task<ListCredentialProviderPoolsResponse> ListCredentialProviderPoolsAsync(ListCredentialProviderPoolsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the CredentialProviders in a pool, optionally filtered by name substring and
        /// provider type. Each entry is a summary that omits the provider's type-specific configuration;
        /// call <c>GetCredentialProvider</c> for a single provider's full detail.
        /// 
        ///  
        /// <para>
        /// Results are returned in no particular order, and the order may change between calls.
        /// Do not rely on it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviders service method.</param>
        /// <returns>The response from the ListCredentialProviders service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviders">REST API Reference for ListCredentialProviders Operation</seealso>
        ListCredentialProvidersResponse ListCredentialProviders(ListCredentialProvidersRequest request);
#endif

        /// <summary>
        /// Lists the CredentialProviders in a pool, optionally filtered by name substring and
        /// provider type. Each entry is a summary that omits the provider's type-specific configuration;
        /// call <c>GetCredentialProvider</c> for a single provider's full detail.
        /// 
        ///  
        /// <para>
        /// Results are returned in no particular order, and the order may change between calls.
        /// Do not rely on it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCredentialProviders service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviders">REST API Reference for ListCredentialProviders Operation</seealso>
        Task<ListCredentialProvidersResponse> ListCredentialProvidersAsync(ListCredentialProvidersRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags attached to a credential provider pool or a credential provider. Returns
        /// an empty map when the resource has no tags.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags attached to a credential provider pool or a credential provider. Returns
        /// an empty map when the resource has no tags.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds or replaces tags on a credential provider pool or a credential provider. A key
        /// that is already present on the resource has its value overwritten; keys that are not
        /// named are left alone. Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds or replaces tags on a credential provider pool or a credential provider. A key
        /// that is already present on the resource has its value overwritten; keys that are not
        /// named are left alone. Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a credential provider pool or a credential provider. Keys that are
        /// not present on the resource are ignored, so removing the same keys twice succeeds.
        /// Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes tags from a credential provider pool or a credential provider. Keys that are
        /// not present on the resource are ignored, so removing the same keys twice succeeds.
        /// Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a CredentialProvider asynchronously. Supply only the fields to change; omitted
        /// fields are left unchanged (partial update). The configuration member you set must
        /// match the provider's existing type — an update cannot change the provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. It returns the provider with a transitional <c>status</c>;
        /// poll <c>GetCredentialProvider</c> to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> and <c>secretsmanager:PutSecretValue</c> when
        /// you supply the credential value instead, so that the service stores it in a secret
        /// it creates or updates; <c>secretsmanager:DeleteSecret</c> when an update leaves a
        /// service-created secret no longer needed; and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>,
        /// <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>,
        /// <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProvider service method.</param>
        /// <returns>The response from the UpdateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProvider">REST API Reference for UpdateCredentialProvider Operation</seealso>
        UpdateCredentialProviderResponse UpdateCredentialProvider(UpdateCredentialProviderRequest request);
#endif

        /// <summary>
        /// Updates a CredentialProvider asynchronously. Supply only the fields to change; omitted
        /// fields are left unchanged (partial update). The configuration member you set must
        /// match the provider's existing type — an update cannot change the provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. It returns the provider with a transitional <c>status</c>;
        /// poll <c>GetCredentialProvider</c> to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> and <c>secretsmanager:PutSecretValue</c> when
        /// you supply the credential value instead, so that the service stores it in a secret
        /// it creates or updates; <c>secretsmanager:DeleteSecret</c> when an update leaves a
        /// service-created secret no longer needed; and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>,
        /// <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>,
        /// <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProvider">REST API Reference for UpdateCredentialProvider Operation</seealso>
        Task<UpdateCredentialProviderResponse> UpdateCredentialProviderAsync(UpdateCredentialProviderRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a CredentialProviderPool. Partial update, only provided fields are modified;
        /// omitted fields are left unchanged.
        /// 
        ///  
        /// <para>
        /// The update is applied asynchronously and the operation is idempotent. The operation
        /// returns the pool with a transitional <c>status</c>; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>sso:CreateApplication</c>,
        /// <c>sso:PutApplicationAuthenticationMethod</c>, <c>sso:PutApplicationGrant</c>, and
        /// <c>sso:PutApplicationAssignmentConfiguration</c> when the request associates an IAM
        /// Identity Center instance; <c>sso:DeleteApplication</c> when it disassociates one;
        /// and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
        /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
        /// when it sets or changes a customer managed KMS key, which re-encrypts the pool's stored
        /// credentials under that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProviderPool service method.</param>
        /// <returns>The response from the UpdateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProviderPool">REST API Reference for UpdateCredentialProviderPool Operation</seealso>
        UpdateCredentialProviderPoolResponse UpdateCredentialProviderPool(UpdateCredentialProviderPoolRequest request);
#endif

        /// <summary>
        /// Updates a CredentialProviderPool. Partial update, only provided fields are modified;
        /// omitted fields are left unchanged.
        /// 
        ///  
        /// <para>
        /// The update is applied asynchronously and the operation is idempotent. The operation
        /// returns the pool with a transitional <c>status</c>; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>sso:CreateApplication</c>,
        /// <c>sso:PutApplicationAuthenticationMethod</c>, <c>sso:PutApplicationGrant</c>, and
        /// <c>sso:PutApplicationAssignmentConfiguration</c> when the request associates an IAM
        /// Identity Center instance; <c>sso:DeleteApplication</c> when it disassociates one;
        /// and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
        /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
        /// when it sets or changes a customer managed KMS key, which re-encrypts the pool's stored
        /// credentials under that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProviderPool">REST API Reference for UpdateCredentialProviderPool Operation</seealso>
        Task<UpdateCredentialProviderPoolResponse> UpdateCredentialProviderPoolAsync(UpdateCredentialProviderPoolRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonCredentialBrokerControlConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonCredentialBrokerControlConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonCredentialBrokerControlConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonCredentialBrokerControlConfig to create AmazonCredentialBrokerControlClient");
            }

            return awsCredentials == null ?
                    new AmazonCredentialBrokerControlClient(serviceClientConfig) :
                    new AmazonCredentialBrokerControlClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
