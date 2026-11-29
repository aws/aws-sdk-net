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
using Amazon.CloudExtensions.Model;

#pragma warning disable CS1570

namespace Amazon.CloudExtensions
{
    /// <summary>
    /// <para>Interface for accessing CloudExtensions</para>
    ///
    /// AWS Cloud Extensions runs extensions on your hosts. An extension is a WebAssembly
    /// module that an AWS service publishes, and the Cloud Extensions Runtime runs it on
    /// a host and serves it to local clients. Use this API to find released extensions, add
    /// them to profiles as profile entries, and configure each entry's version policy, settings,
    /// approved capabilities, and authentication. A Cloud Extensions Runtime syncs one profile
    /// and runs that profile's entries.
    /// </summary>
    public partial interface IAmazonCloudExtensions : IAmazonService, IDisposable
    {
        /// <summary>
        /// Paginators for the service
        /// </summary>
        ICloudExtensionsPaginatorFactory Paginators { get; }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new profile. The profile name must be unique within the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfile service method.</param>
        /// <returns>The response from the CreateProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for the account.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/CreateProfile">REST API Reference for CreateProfile Operation</seealso>
        CreateProfileResponse CreateProfile(CreateProfileRequest request);
#endif

        /// <summary>
        /// Creates a new profile. The profile name must be unique within the account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for the account.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/CreateProfile">REST API Reference for CreateProfile Operation</seealso>
        Task<CreateProfileResponse> CreateProfileAsync(CreateProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Creates a profile entry that binds an extension to a profile. The extension must exist
        /// and the profile must not already have an entry for that extension.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfileEntry service method.</param>
        /// <returns>The response from the CreateProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for the account.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/CreateProfileEntry">REST API Reference for CreateProfileEntry Operation</seealso>
        CreateProfileEntryResponse CreateProfileEntry(CreateProfileEntryRequest request);
#endif

        /// <summary>
        /// Creates a profile entry that binds an extension to a profile. The extension must exist
        /// and the profile must not already have an entry for that extension.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfileEntry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota for the account.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/CreateProfileEntry">REST API Reference for CreateProfileEntry Operation</seealso>
        Task<CreateProfileEntryResponse> CreateProfileEntryAsync(CreateProfileEntryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a profile and its profile entries.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfile service method.</param>
        /// <returns>The response from the DeleteProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/DeleteProfile">REST API Reference for DeleteProfile Operation</seealso>
        DeleteProfileResponse DeleteProfile(DeleteProfileRequest request);
#endif

        /// <summary>
        /// Deletes a profile and its profile entries.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/DeleteProfile">REST API Reference for DeleteProfile Operation</seealso>
        Task<DeleteProfileResponse> DeleteProfileAsync(DeleteProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes a profile entry, unbinding the extension from the profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfileEntry service method.</param>
        /// <returns>The response from the DeleteProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/DeleteProfileEntry">REST API Reference for DeleteProfileEntry Operation</seealso>
        DeleteProfileEntryResponse DeleteProfileEntry(DeleteProfileEntryRequest request);
#endif

        /// <summary>
        /// Removes a profile entry, unbinding the extension from the profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfileEntry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/DeleteProfileEntry">REST API Reference for DeleteProfileEntry Operation</seealso>
        Task<DeleteProfileEntryResponse> DeleteProfileEntryAsync(DeleteProfileEntryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a released extension by its id. By default returns the latest version; use
        /// the version parameter to retrieve a specific release.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExtension service method.</param>
        /// <returns>The response from the GetExtension service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/GetExtension">REST API Reference for GetExtension Operation</seealso>
        GetExtensionResponse GetExtension(GetExtensionRequest request);
#endif

        /// <summary>
        /// Retrieves a released extension by its id. By default returns the latest version; use
        /// the version parameter to retrieve a specific release.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExtension service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetExtension service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/GetExtension">REST API Reference for GetExtension Operation</seealso>
        Task<GetExtensionResponse> GetExtensionAsync(GetExtensionRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a profile by its identifier (id or name).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProfile service method.</param>
        /// <returns>The response from the GetProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/GetProfile">REST API Reference for GetProfile Operation</seealso>
        GetProfileResponse GetProfile(GetProfileRequest request);
#endif

        /// <summary>
        /// Retrieves a profile by its identifier (id or name).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/GetProfile">REST API Reference for GetProfile Operation</seealso>
        Task<GetProfileResponse> GetProfileAsync(GetProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a profile entry by its profile identifier and entry identifier.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProfileEntry service method.</param>
        /// <returns>The response from the GetProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/GetProfileEntry">REST API Reference for GetProfileEntry Operation</seealso>
        GetProfileEntryResponse GetProfileEntry(GetProfileEntryRequest request);
#endif

        /// <summary>
        /// Retrieves a profile entry by its profile identifier and entry identifier.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProfileEntry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/GetProfileEntry">REST API Reference for GetProfileEntry Operation</seealso>
        Task<GetProfileEntryResponse> GetProfileEntryAsync(GetProfileEntryRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the released versions of an extension, newest first, optionally filtered by
        /// a version selector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExtensionVersions service method.</param>
        /// <returns>The response from the ListExtensionVersions service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListExtensionVersions">REST API Reference for ListExtensionVersions Operation</seealso>
        ListExtensionVersionsResponse ListExtensionVersions(ListExtensionVersionsRequest request);
#endif

        /// <summary>
        /// Lists the released versions of an extension, newest first, optionally filtered by
        /// a version selector.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExtensionVersions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListExtensionVersions service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListExtensionVersions">REST API Reference for ListExtensionVersions Operation</seealso>
        Task<ListExtensionVersionsResponse> ListExtensionVersionsAsync(ListExtensionVersionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists released extensions. Returns the latest version of each extension.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExtensions service method.</param>
        /// <returns>The response from the ListExtensions service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListExtensions">REST API Reference for ListExtensions Operation</seealso>
        ListExtensionsResponse ListExtensions(ListExtensionsRequest request);
#endif

        /// <summary>
        /// Lists released extensions. Returns the latest version of each extension.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExtensions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListExtensions service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListExtensions">REST API Reference for ListExtensions Operation</seealso>
        Task<ListExtensionsResponse> ListExtensionsAsync(ListExtensionsRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists profile entries for a given profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfileEntries service method.</param>
        /// <returns>The response from the ListProfileEntries service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListProfileEntries">REST API Reference for ListProfileEntries Operation</seealso>
        ListProfileEntriesResponse ListProfileEntries(ListProfileEntriesRequest request);
#endif

        /// <summary>
        /// Lists profile entries for a given profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfileEntries service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProfileEntries service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListProfileEntries">REST API Reference for ListProfileEntries Operation</seealso>
        Task<ListProfileEntriesResponse> ListProfileEntriesAsync(ListProfileEntriesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists profiles in the account, optionally filtered by name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfiles service method.</param>
        /// <returns>The response from the ListProfiles service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListProfiles">REST API Reference for ListProfiles Operation</seealso>
        ListProfilesResponse ListProfiles(ListProfilesRequest request);
#endif

        /// <summary>
        /// Lists profiles in the account, optionally filtered by name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfiles service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProfiles service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListProfiles">REST API Reference for ListProfiles Operation</seealso>
        Task<ListProfilesResponse> ListProfilesAsync(ListProfilesRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags on a profile or profile entry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request);
#endif

        /// <summary>
        /// Lists the tags on a profile or profile entry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to a profile or profile entry. A tag whose key the resource already has
        /// replaces that tag's value.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/TagResource">REST API Reference for TagResource Operation</seealso>
        TagResourceResponse TagResource(TagResourceRequest request);
#endif

        /// <summary>
        /// Adds tags to a profile or profile entry. A tag whose key the resource already has
        /// replaces that tag's value.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/TagResource">REST API Reference for TagResource Operation</seealso>
        Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a profile or profile entry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/UntagResource">REST API Reference for UntagResource Operation</seealso>
        UntagResourceResponse UntagResource(UntagResourceRequest request);
#endif

        /// <summary>
        /// Removes tags from a profile or profile entry.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/UntagResource">REST API Reference for UntagResource Operation</seealso>
        Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a profile's mutable properties. Only provided fields are changed; omitted
        /// fields remain unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfile service method.</param>
        /// <returns>The response from the UpdateProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/UpdateProfile">REST API Reference for UpdateProfile Operation</seealso>
        UpdateProfileResponse UpdateProfile(UpdateProfileRequest request);
#endif

        /// <summary>
        /// Updates a profile's mutable properties. Only provided fields are changed; omitted
        /// fields remain unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProfile service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/UpdateProfile">REST API Reference for UpdateProfile Operation</seealso>
        Task<UpdateProfileResponse> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Updates a profile entry's configuration. Only provided fields are changed; omitted
        /// fields remain unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfileEntry service method.</param>
        /// <returns>The response from the UpdateProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/UpdateProfileEntry">REST API Reference for UpdateProfileEntry Operation</seealso>
        UpdateProfileEntryResponse UpdateProfileEntry(UpdateProfileEntryRequest request);
#endif

        /// <summary>
        /// Updates a profile entry's configuration. Only provided fields are changed; omitted
        /// fields remain unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfileEntry service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProfileEntry service method, as returned by CloudExtensions.</returns>
        /// <exception cref="Amazon.CloudExtensions.Model.AccessDeniedException">
        /// The caller does not have permission to perform the operation.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.InternalServerException">
        /// The service couldn't process the request because of an internal error. Retry with
        /// capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ResourceNotFoundException">
        /// The specified resource does not exist or the caller does not have permission to access
        /// it.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ThrottlingException">
        /// The request rate exceeded a limit. Retry with capped exponential backoff and jitter.
        /// </exception>
        /// <exception cref="Amazon.CloudExtensions.Model.ValidationException">
        /// The request was malformed or contained invalid parameter values.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/cloudextensions-2026-11-29/UpdateProfileEntry">REST API Reference for UpdateProfileEntry Operation</seealso>
        Task<UpdateProfileEntryResponse> UpdateProfileEntryAsync(UpdateProfileEntryRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonCloudExtensionsConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonCloudExtensionsConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonCloudExtensionsConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonCloudExtensionsConfig to create AmazonCloudExtensionsClient");
            }

            return awsCredentials == null ?
                    new AmazonCloudExtensionsClient(serviceClientConfig) :
                    new AmazonCloudExtensionsClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
