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
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net;
using Amazon.CloudExtensions.Model;
using Amazon.CloudExtensions.Model.Internal.MarshallTransformations;
using Amazon.CloudExtensions.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.CloudExtensions
{
    /// <summary>
    /// <para>Implementation for accessing CloudExtensions</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS Cloud Extensions runs extensions on your hosts. An extension is a WebAssembly
    /// module that an AWS service publishes, and the Cloud Extensions Runtime runs it on
    /// a host and serves it to local clients. Use this API to find released extensions, add
    /// them to profiles as profile entries, and configure each entry's version policy, settings,
    /// approved capabilities, and authentication. A Cloud Extensions Runtime syncs one profile
    /// and runs that profile's entries.
    /// </summary>
    public partial class AmazonCloudExtensionsClient : AmazonServiceClient, IAmazonCloudExtensions
    {
        private static IServiceMetadata serviceMetadata = new AmazonCloudExtensionsMetadata();
        private ICloudExtensionsPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public ICloudExtensionsPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new CloudExtensionsPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        public AmazonCloudExtensionsClient() : base(new AmazonCloudExtensionsConfig()) { }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="region">The region to connect.</param>
        public AmazonCloudExtensionsClient(RegionEndpoint region) : base(new AmazonCloudExtensionsConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with the credentials loaded from the application's
        /// default configuration, and if unsuccessful from the Instance Profile service on an EC2 instance.
        /// 
        /// Example App.config with credentials set. 
        /// <code>
        /// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
        /// &lt;configuration&gt;
        ///     &lt;appSettings&gt;
        ///         &lt;add key="AWSProfileName" value="AWS Default"/&gt;
        ///     &lt;/appSettings&gt;
        /// &lt;/configuration&gt;
        /// </code>
        /// 
        /// </summary>
        /// <param name="config">The AmazonCloudExtensionsClient Configuration Object</param>
        public AmazonCloudExtensionsClient(AmazonCloudExtensionsConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonCloudExtensionsClient(AWSCredentials credentials)
            : this(credentials, new AmazonCloudExtensionsConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCloudExtensionsClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonCloudExtensionsConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Credentials and an
        /// AmazonCloudExtensionsClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonCloudExtensionsClient Configuration Object</param>
        public AmazonCloudExtensionsClient(AWSCredentials credentials, AmazonCloudExtensionsConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonCloudExtensionsClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCloudExtensionsConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCloudExtensionsClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCloudExtensionsConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCloudExtensionsClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonCloudExtensionsClient Configuration Object</param>
        public AmazonCloudExtensionsClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonCloudExtensionsConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonCloudExtensionsClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCloudExtensionsConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCloudExtensionsClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCloudExtensionsConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCloudExtensionsClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCloudExtensionsClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonCloudExtensionsClient Configuration Object</param>
        public AmazonCloudExtensionsClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonCloudExtensionsConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, clientConfig)
        {
        }

        /// <summary>
        /// Customizes the runtime pipeline.
        /// </summary>
        /// <param name="pipeline">Runtime pipeline for the current client.</param>
        protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
        {
            pipeline.RemoveHandler<Amazon.Runtime.Internal.EndpointResolver>();
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCloudExtensionsEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCloudExtensionsAuthSchemeHandler());
        }

        /// <summary>
        /// Capture metadata for the service.
        /// </summary>
        protected override IServiceMetadata ServiceMetadata
        {
            get
            {
                return serviceMetadata;
            }
        }

        /// <summary>
        /// Disposes the service client.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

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
        public virtual CreateProfileResponse CreateProfile(CreateProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileResponseUnmarshaller.Instance;

            return Invoke<CreateProfileResponse>(request, options);
        }
#else
        internal virtual CreateProfileResponse CreateProfile(CreateProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileResponseUnmarshaller.Instance;

            return Invoke<CreateProfileResponse>(request, options);
        }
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
        public virtual Task<CreateProfileResponse> CreateProfileAsync(CreateProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProfileResponse>(request, options, cancellationToken);
        }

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
        public virtual CreateProfileEntryResponse CreateProfileEntry(CreateProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileEntryResponseUnmarshaller.Instance;

            return Invoke<CreateProfileEntryResponse>(request, options);
        }
#else
        internal virtual CreateProfileEntryResponse CreateProfileEntry(CreateProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileEntryResponseUnmarshaller.Instance;

            return Invoke<CreateProfileEntryResponse>(request, options);
        }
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
        public virtual Task<CreateProfileEntryResponse> CreateProfileEntryAsync(CreateProfileEntryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileEntryResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProfileEntryResponse>(request, options, cancellationToken);
        }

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
        public virtual DeleteProfileResponse DeleteProfile(DeleteProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileResponseUnmarshaller.Instance;

            return Invoke<DeleteProfileResponse>(request, options);
        }
#else
        internal virtual DeleteProfileResponse DeleteProfile(DeleteProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileResponseUnmarshaller.Instance;

            return Invoke<DeleteProfileResponse>(request, options);
        }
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
        public virtual Task<DeleteProfileResponse> DeleteProfileAsync(DeleteProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProfileResponse>(request, options, cancellationToken);
        }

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
        public virtual DeleteProfileEntryResponse DeleteProfileEntry(DeleteProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileEntryResponseUnmarshaller.Instance;

            return Invoke<DeleteProfileEntryResponse>(request, options);
        }
#else
        internal virtual DeleteProfileEntryResponse DeleteProfileEntry(DeleteProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileEntryResponseUnmarshaller.Instance;

            return Invoke<DeleteProfileEntryResponse>(request, options);
        }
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
        public virtual Task<DeleteProfileEntryResponse> DeleteProfileEntryAsync(DeleteProfileEntryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileEntryResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProfileEntryResponse>(request, options, cancellationToken);
        }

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
        public virtual GetExtensionResponse GetExtension(GetExtensionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetExtensionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetExtensionResponseUnmarshaller.Instance;

            return Invoke<GetExtensionResponse>(request, options);
        }
#else
        internal virtual GetExtensionResponse GetExtension(GetExtensionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetExtensionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetExtensionResponseUnmarshaller.Instance;

            return Invoke<GetExtensionResponse>(request, options);
        }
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
        public virtual Task<GetExtensionResponse> GetExtensionAsync(GetExtensionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetExtensionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetExtensionResponseUnmarshaller.Instance;

            return InvokeAsync<GetExtensionResponse>(request, options, cancellationToken);
        }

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
        public virtual GetProfileResponse GetProfile(GetProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProfileResponseUnmarshaller.Instance;

            return Invoke<GetProfileResponse>(request, options);
        }
#else
        internal virtual GetProfileResponse GetProfile(GetProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProfileResponseUnmarshaller.Instance;

            return Invoke<GetProfileResponse>(request, options);
        }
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
        public virtual Task<GetProfileResponse> GetProfileAsync(GetProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProfileResponseUnmarshaller.Instance;

            return InvokeAsync<GetProfileResponse>(request, options, cancellationToken);
        }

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
        public virtual GetProfileEntryResponse GetProfileEntry(GetProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProfileEntryResponseUnmarshaller.Instance;

            return Invoke<GetProfileEntryResponse>(request, options);
        }
#else
        internal virtual GetProfileEntryResponse GetProfileEntry(GetProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProfileEntryResponseUnmarshaller.Instance;

            return Invoke<GetProfileEntryResponse>(request, options);
        }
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
        public virtual Task<GetProfileEntryResponse> GetProfileEntryAsync(GetProfileEntryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProfileEntryResponseUnmarshaller.Instance;

            return InvokeAsync<GetProfileEntryResponse>(request, options, cancellationToken);
        }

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
        public virtual ListExtensionVersionsResponse ListExtensionVersions(ListExtensionVersionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExtensionVersionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExtensionVersionsResponseUnmarshaller.Instance;

            return Invoke<ListExtensionVersionsResponse>(request, options);
        }
#else
        internal virtual ListExtensionVersionsResponse ListExtensionVersions(ListExtensionVersionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExtensionVersionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExtensionVersionsResponseUnmarshaller.Instance;

            return Invoke<ListExtensionVersionsResponse>(request, options);
        }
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
        public virtual Task<ListExtensionVersionsResponse> ListExtensionVersionsAsync(ListExtensionVersionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExtensionVersionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExtensionVersionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListExtensionVersionsResponse>(request, options, cancellationToken);
        }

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
        public virtual ListExtensionsResponse ListExtensions(ListExtensionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExtensionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExtensionsResponseUnmarshaller.Instance;

            return Invoke<ListExtensionsResponse>(request, options);
        }
#else
        internal virtual ListExtensionsResponse ListExtensions(ListExtensionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExtensionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExtensionsResponseUnmarshaller.Instance;

            return Invoke<ListExtensionsResponse>(request, options);
        }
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
        public virtual Task<ListExtensionsResponse> ListExtensionsAsync(ListExtensionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExtensionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExtensionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListExtensionsResponse>(request, options, cancellationToken);
        }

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
        public virtual ListProfileEntriesResponse ListProfileEntries(ListProfileEntriesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfileEntriesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfileEntriesResponseUnmarshaller.Instance;

            return Invoke<ListProfileEntriesResponse>(request, options);
        }
#else
        internal virtual ListProfileEntriesResponse ListProfileEntries(ListProfileEntriesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfileEntriesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfileEntriesResponseUnmarshaller.Instance;

            return Invoke<ListProfileEntriesResponse>(request, options);
        }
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
        public virtual Task<ListProfileEntriesResponse> ListProfileEntriesAsync(ListProfileEntriesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfileEntriesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfileEntriesResponseUnmarshaller.Instance;

            return InvokeAsync<ListProfileEntriesResponse>(request, options, cancellationToken);
        }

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
        public virtual ListProfilesResponse ListProfiles(ListProfilesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfilesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfilesResponseUnmarshaller.Instance;

            return Invoke<ListProfilesResponse>(request, options);
        }
#else
        internal virtual ListProfilesResponse ListProfiles(ListProfilesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfilesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfilesResponseUnmarshaller.Instance;

            return Invoke<ListProfilesResponse>(request, options);
        }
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
        public virtual Task<ListProfilesResponse> ListProfilesAsync(ListProfilesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfilesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfilesResponseUnmarshaller.Instance;

            return InvokeAsync<ListProfilesResponse>(request, options, cancellationToken);
        }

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
        public virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
#else
        internal virtual ListTagsForResourceResponse ListTagsForResource(ListTagsForResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return Invoke<ListTagsForResourceResponse>(request, options);
        }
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
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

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
        public virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
#else
        internal virtual TagResourceResponse TagResource(TagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return Invoke<TagResourceResponse>(request, options);
        }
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
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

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
        public virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
#else
        internal virtual UntagResourceResponse UntagResource(UntagResourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return Invoke<UntagResourceResponse>(request, options);
        }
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
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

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
        public virtual UpdateProfileResponse UpdateProfile(UpdateProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileResponseUnmarshaller.Instance;

            return Invoke<UpdateProfileResponse>(request, options);
        }
#else
        internal virtual UpdateProfileResponse UpdateProfile(UpdateProfileRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileResponseUnmarshaller.Instance;

            return Invoke<UpdateProfileResponse>(request, options);
        }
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
        public virtual Task<UpdateProfileResponse> UpdateProfileAsync(UpdateProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProfileResponse>(request, options, cancellationToken);
        }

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
        public virtual UpdateProfileEntryResponse UpdateProfileEntry(UpdateProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileEntryResponseUnmarshaller.Instance;

            return Invoke<UpdateProfileEntryResponse>(request, options);
        }
#else
        internal virtual UpdateProfileEntryResponse UpdateProfileEntry(UpdateProfileEntryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileEntryResponseUnmarshaller.Instance;

            return Invoke<UpdateProfileEntryResponse>(request, options);
        }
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
        public virtual Task<UpdateProfileEntryResponse> UpdateProfileEntryAsync(UpdateProfileEntryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileEntryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileEntryResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProfileEntryResponse>(request, options, cancellationToken);
        }

        /// <summary>
        /// Returns the endpoint that will be used for a particular request.
        /// </summary>
        /// <param name="request">Request for the desired service operation.</param>
        /// <returns>The resolved endpoint for the given request.</returns>
        public Amazon.Runtime.Endpoints.Endpoint DetermineServiceOperationEndpoint(AmazonWebServiceRequest request)
        {
            var parameters = new ServiceOperationEndpointParameters(request);
            return Config.DetermineServiceOperationEndpoint(parameters);
        }
    }
}
