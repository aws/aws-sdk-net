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
using Amazon.CredentialBroker.Model;

#pragma warning disable CS1570

namespace Amazon.CredentialBroker
{
    /// <summary>
    /// <para>Interface for accessing CredentialBroker</para>
    ///
    /// AWS IAM CredentialBroker 
    /// <para>
    /// AWS IAM CredentialBroker manages credentials that your workloads use to call non-AWS
    /// parties. A workload presents its AWS IAM credentials, and the broker returns a credential
    /// obtained from the third party — exchanging and refreshing it against the authorization
    /// server on the workload's behalf — so the workload never holds the third party's long-lived
    /// secrets. Credential providers are configured with the AWS IAM CredentialBroker Control
    /// API. The operations here retrieve credentials from a provider that already exists.
    /// </para>
    /// </summary>
    public partial interface IAmazonCredentialBroker : IAmazonService, IDisposable
    {
#if NETFRAMEWORK
        /// <summary>
        /// Completes a consent session. Call this from the handler at your session-binding URL,
        /// over a session carrying the same end-user identity that started the flow. On a match
        /// the broker obtains the token and holds it for later retrieval. On a mismatch it fails
        /// with AccessDeniedException and reason SESSION_BINDING_IDENTITY_MISMATCH, and no token
        /// is kept.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CompleteOAuthSessionBinding service method.</param>
        /// <returns>The response from the CompleteOAuthSessionBinding service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceUnavailableException">
        /// A downstream dependency the broker relies on is temporarily unavailable, notably the
        /// customer's external IdP token/discovery endpoint (upstream 5xx, <c>server_error</c>,
        /// or <c>temporarily_unavailable</c>). Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/CompleteOAuthSessionBinding">REST API Reference for CompleteOAuthSessionBinding Operation</seealso>
        CompleteOAuthSessionBindingResponse CompleteOAuthSessionBinding(CompleteOAuthSessionBindingRequest request);
#endif

        /// <summary>
        /// Completes a consent session. Call this from the handler at your session-binding URL,
        /// over a session carrying the same end-user identity that started the flow. On a match
        /// the broker obtains the token and holds it for later retrieval. On a mismatch it fails
        /// with AccessDeniedException and reason SESSION_BINDING_IDENTITY_MISMATCH, and no token
        /// is kept.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CompleteOAuthSessionBinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CompleteOAuthSessionBinding service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceUnavailableException">
        /// A downstream dependency the broker relies on is temporarily unavailable, notably the
        /// customer's external IdP token/discovery endpoint (upstream 5xx, <c>server_error</c>,
        /// or <c>temporarily_unavailable</c>). Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/CompleteOAuthSessionBinding">REST API Reference for CompleteOAuthSessionBinding Operation</seealso>
        Task<CompleteOAuthSessionBindingResponse> CompleteOAuthSessionBindingAsync(CompleteOAuthSessionBindingRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the API key held by an API key credential provider. The broker reads the
        /// key from the AWS Secrets Manager secret the provider was configured with and returns
        /// it, so your workload does not need its own access to that secret.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApiKey service method.</param>
        /// <returns>The response from the GetApiKey service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/GetApiKey">REST API Reference for GetApiKey Operation</seealso>
        GetApiKeyResponse GetApiKey(GetApiKeyRequest request);
#endif

        /// <summary>
        /// Retrieves the API key held by an API key credential provider. The broker reads the
        /// key from the AWS Secrets Manager secret the provider was configured with and returns
        /// it, so your workload does not need its own access to that secret.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApiKey service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetApiKey service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/GetApiKey">REST API Reference for GetApiKey Operation</seealso>
        Task<GetApiKeyResponse> GetApiKeyAsync(GetApiKeyRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves an OAuth access token from a credential provider. The broker authenticates
        /// to the provider's authorization server with the client credentials configured on the
        /// provider, obtains a token, and returns it — so your workload never handles the provider's
        /// client secret.
        /// 
        ///  
        /// <para>
        /// The broker caches the access token it obtains until that token expires, or for up
        /// to one hour when the token's own lifetime is longer than an hour. A call made while
        /// a cached token is still valid returns that token instead of requesting a new one;
        /// set <c>forceAuthentication</c> to bypass the cache and force a fresh request to the
        /// authorization server.
        /// </para>
        ///  
        /// <para>
        /// The grant type you name must be one the provider allows. CLIENT_CREDENTIALS returns
        /// a token representing the workload itself; TOKEN_EXCHANGE returns a token that preserves
        /// the identity of the caller the workload is acting for; AUTHORIZATION_CODE returns
        /// a token representing an end user who granted consent, and requires a consent session
        /// that user has already completed, named in <c>sessionUri</c>; JWT_AUTHORIZATION_GRANT
        /// presents a signed JWT as the grant, so no client secret is sent on the token request.
        /// Of the supported vendors, only Microsoft Entra ID accepts this grant today: Entra
        /// implements on-behalf-of delegation with the RFC 7523 JWT bearer grant (<c>urn:ietf:params:oauth:grant-type:jwt-bearer</c>),
        /// where other authorization servers use RFC 8693 token exchange.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOAuthToken service method.</param>
        /// <returns>The response from the GetOAuthToken service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceUnavailableException">
        /// A downstream dependency the broker relies on is temporarily unavailable, notably the
        /// customer's external IdP token/discovery endpoint (upstream 5xx, <c>server_error</c>,
        /// or <c>temporarily_unavailable</c>). Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/GetOAuthToken">REST API Reference for GetOAuthToken Operation</seealso>
        GetOAuthTokenResponse GetOAuthToken(GetOAuthTokenRequest request);
#endif

        /// <summary>
        /// Retrieves an OAuth access token from a credential provider. The broker authenticates
        /// to the provider's authorization server with the client credentials configured on the
        /// provider, obtains a token, and returns it — so your workload never handles the provider's
        /// client secret.
        /// 
        ///  
        /// <para>
        /// The broker caches the access token it obtains until that token expires, or for up
        /// to one hour when the token's own lifetime is longer than an hour. A call made while
        /// a cached token is still valid returns that token instead of requesting a new one;
        /// set <c>forceAuthentication</c> to bypass the cache and force a fresh request to the
        /// authorization server.
        /// </para>
        ///  
        /// <para>
        /// The grant type you name must be one the provider allows. CLIENT_CREDENTIALS returns
        /// a token representing the workload itself; TOKEN_EXCHANGE returns a token that preserves
        /// the identity of the caller the workload is acting for; AUTHORIZATION_CODE returns
        /// a token representing an end user who granted consent, and requires a consent session
        /// that user has already completed, named in <c>sessionUri</c>; JWT_AUTHORIZATION_GRANT
        /// presents a signed JWT as the grant, so no client secret is sent on the token request.
        /// Of the supported vendors, only Microsoft Entra ID accepts this grant today: Entra
        /// implements on-behalf-of delegation with the RFC 7523 JWT bearer grant (<c>urn:ietf:params:oauth:grant-type:jwt-bearer</c>),
        /// where other authorization servers use RFC 8693 token exchange.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOAuthToken service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOAuthToken service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceUnavailableException">
        /// A downstream dependency the broker relies on is temporarily unavailable, notably the
        /// customer's external IdP token/discovery endpoint (upstream 5xx, <c>server_error</c>,
        /// or <c>temporarily_unavailable</c>). Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/GetOAuthToken">REST API Reference for GetOAuthToken Operation</seealso>
        Task<GetOAuthTokenResponse> GetOAuthTokenAsync(GetOAuthTokenRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Starts a consent session so an end user can authorize the broker to obtain tokens
        /// on their behalf. Returns a URL to send the user's browser to, and a handle identifying
        /// the session.
        /// 
        ///  
        /// <para>
        /// Call this when GetOAuthToken returns no token for a provider that requires user consent.
        /// When a valid token is already available, this returns it directly and no consent is
        /// needed.
        /// </para>
        ///  
        /// <para>
        /// The operation is not idempotent and takes no idempotency token: it is an OAuth consent-flow
        /// step rather than durable resource creation. A replayed session is rejected by <c>CompleteOAuthSessionBinding</c>
        /// with <c>SESSION_STATE_CONFLICT</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartOAuthSession service method.</param>
        /// <returns>The response from the StartOAuthSession service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceUnavailableException">
        /// A downstream dependency the broker relies on is temporarily unavailable, notably the
        /// customer's external IdP token/discovery endpoint (upstream 5xx, <c>server_error</c>,
        /// or <c>temporarily_unavailable</c>). Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/StartOAuthSession">REST API Reference for StartOAuthSession Operation</seealso>
        StartOAuthSessionResponse StartOAuthSession(StartOAuthSessionRequest request);
#endif

        /// <summary>
        /// Starts a consent session so an end user can authorize the broker to obtain tokens
        /// on their behalf. Returns a URL to send the user's browser to, and a handle identifying
        /// the session.
        /// 
        ///  
        /// <para>
        /// Call this when GetOAuthToken returns no token for a provider that requires user consent.
        /// When a valid token is already available, this returns it directly and no consent is
        /// needed.
        /// </para>
        ///  
        /// <para>
        /// The operation is not idempotent and takes no idempotency token: it is an OAuth consent-flow
        /// step rather than durable resource creation. A replayed session is rejected by <c>CompleteOAuthSessionBinding</c>
        /// with <c>SESSION_STATE_CONFLICT</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartOAuthSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartOAuthSession service method, as returned by CredentialBroker.</returns>
        /// <exception cref="Amazon.CredentialBroker.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ServiceUnavailableException">
        /// A downstream dependency the broker relies on is temporarily unavailable, notably the
        /// customer's external IdP token/discovery endpoint (upstream 5xx, <c>server_error</c>,
        /// or <c>temporarily_unavailable</c>). Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBroker.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-2026-07-01/StartOAuthSession">REST API Reference for StartOAuthSession Operation</seealso>
        Task<StartOAuthSessionResponse> StartOAuthSessionAsync(StartOAuthSessionRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonCredentialBrokerConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonCredentialBrokerConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonCredentialBrokerConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonCredentialBrokerConfig to create AmazonCredentialBrokerClient");
            }

            return awsCredentials == null ?
                    new AmazonCredentialBrokerClient(serviceClientConfig) :
                    new AmazonCredentialBrokerClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
