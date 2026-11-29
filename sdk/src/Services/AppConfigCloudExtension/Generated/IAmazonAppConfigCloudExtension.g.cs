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
using Amazon.AppConfigCloudExtension.Model;

#pragma warning disable CS1570

namespace Amazon.AppConfigCloudExtension
{
    /// <summary>
    /// <para>Interface for accessing AppConfigCloudExtension</para>
    ///
    /// Serves AWS AppConfig configurations and feature flags from a local cache through the
    /// AWS Cloud Extensions runtime. By default, send requests to http://localhost:5333/appconfig.
    /// </summary>
    public partial interface IAmazonAppConfigCloudExtension : IAmazonService, IDisposable
    {
#if NETFRAMEWORK
        /// <summary>
        /// Returns the latest deployed configuration for an application, environment, and configuration
        /// profile, served from the Extension's local cache. The Extension keeps the cache current
        /// by polling AWS AppConfig in the background, so repeated calls don't call AWS AppConfig.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConfiguration service method.</param>
        /// <returns>The response from the GetConfiguration service method, as returned by AppConfigCloudExtension.</returns>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.AccessDeniedException">
        /// Access was denied. The reason says whether AWS Cloud Extensions couldn't authenticate
        /// the caller, or a service the Extension calls denied it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.BadGatewayException">
        /// No usable answer came back: from the service AWS Cloud Extensions retrieves its profile
        /// from, from the Extension, or from a service the Extension calls. The reason says what
        /// to do, such as fixing the profile or role, checking the Extension's settings, or using
        /// an earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.InternalServerException">
        /// An unexpected internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.LoopDetectedException">
        /// The request is part of a chain of calls that loops back through AWS Cloud Extensions.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.RequestEntityTooLargeException">
        /// The request body is larger than AWS Cloud Extensions accepts.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ServiceUnavailableException">
        /// AWS Cloud Extensions can't serve the request now. Retry it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ThrottlingException">
        /// The call was throttled. Retry after the time Retry-After gives, when it is set. The
        /// reason says what throttled it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.UpgradeRequiredException">
        /// The Extension needs a newer version of AWS Cloud Extensions. Upgrade it, or use an
        /// earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ValidationException">
        /// The request does not fit the operation's model. The message describes every failure
        /// and may change; read reason and errors to act on them.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appconfigcloudextension-2024-10-09/GetConfiguration">REST API Reference for GetConfiguration Operation</seealso>
        GetConfigurationResponse GetConfiguration(GetConfigurationRequest request);
#endif

        /// <summary>
        /// Returns the latest deployed configuration for an application, environment, and configuration
        /// profile, served from the Extension's local cache. The Extension keeps the cache current
        /// by polling AWS AppConfig in the background, so repeated calls don't call AWS AppConfig.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConfiguration service method, as returned by AppConfigCloudExtension.</returns>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.AccessDeniedException">
        /// Access was denied. The reason says whether AWS Cloud Extensions couldn't authenticate
        /// the caller, or a service the Extension calls denied it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.BadGatewayException">
        /// No usable answer came back: from the service AWS Cloud Extensions retrieves its profile
        /// from, from the Extension, or from a service the Extension calls. The reason says what
        /// to do, such as fixing the profile or role, checking the Extension's settings, or using
        /// an earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.InternalServerException">
        /// An unexpected internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.LoopDetectedException">
        /// The request is part of a chain of calls that loops back through AWS Cloud Extensions.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.RequestEntityTooLargeException">
        /// The request body is larger than AWS Cloud Extensions accepts.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ServiceUnavailableException">
        /// AWS Cloud Extensions can't serve the request now. Retry it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ThrottlingException">
        /// The call was throttled. Retry after the time Retry-After gives, when it is set. The
        /// reason says what throttled it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.UpgradeRequiredException">
        /// The Extension needs a newer version of AWS Cloud Extensions. Upgrade it, or use an
        /// earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ValidationException">
        /// The request does not fit the operation's model. The message describes every failure
        /// and may change; read reason and errors to act on them.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appconfigcloudextension-2024-10-09/GetConfiguration">REST API Reference for GetConfiguration Operation</seealso>
        Task<GetConfigurationResponse> GetConfigurationAsync(GetConfigurationRequest request, CancellationToken cancellationToken = default(CancellationToken));

#if NETFRAMEWORK
        /// <summary>
        /// Returns one flag of a feature flag configuration profile from the Extension's local
        /// cache. For a profile with variants, the flag's rules are evaluated locally against
        /// the request context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFlag service method.</param>
        /// <returns>The response from the GetFlag service method, as returned by AppConfigCloudExtension.</returns>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.AccessDeniedException">
        /// Access was denied. The reason says whether AWS Cloud Extensions couldn't authenticate
        /// the caller, or a service the Extension calls denied it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.BadGatewayException">
        /// No usable answer came back: from the service AWS Cloud Extensions retrieves its profile
        /// from, from the Extension, or from a service the Extension calls. The reason says what
        /// to do, such as fixing the profile or role, checking the Extension's settings, or using
        /// an earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.InternalServerException">
        /// An unexpected internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.LoopDetectedException">
        /// The request is part of a chain of calls that loops back through AWS Cloud Extensions.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.RequestEntityTooLargeException">
        /// The request body is larger than AWS Cloud Extensions accepts.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ServiceUnavailableException">
        /// AWS Cloud Extensions can't serve the request now. Retry it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ThrottlingException">
        /// The call was throttled. Retry after the time Retry-After gives, when it is set. The
        /// reason says what throttled it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.UpgradeRequiredException">
        /// The Extension needs a newer version of AWS Cloud Extensions. Upgrade it, or use an
        /// earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ValidationException">
        /// The request does not fit the operation's model. The message describes every failure
        /// and may change; read reason and errors to act on them.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appconfigcloudextension-2024-10-09/GetFlag">REST API Reference for GetFlag Operation</seealso>
        GetFlagResponse GetFlag(GetFlagRequest request);
#endif

        /// <summary>
        /// Returns one flag of a feature flag configuration profile from the Extension's local
        /// cache. For a profile with variants, the flag's rules are evaluated locally against
        /// the request context.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFlag service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFlag service method, as returned by AppConfigCloudExtension.</returns>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.AccessDeniedException">
        /// Access was denied. The reason says whether AWS Cloud Extensions couldn't authenticate
        /// the caller, or a service the Extension calls denied it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.BadGatewayException">
        /// No usable answer came back: from the service AWS Cloud Extensions retrieves its profile
        /// from, from the Extension, or from a service the Extension calls. The reason says what
        /// to do, such as fixing the profile or role, checking the Extension's settings, or using
        /// an earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.InternalServerException">
        /// An unexpected internal error occurred. Retry the request.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.LoopDetectedException">
        /// The request is part of a chain of calls that loops back through AWS Cloud Extensions.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.RequestEntityTooLargeException">
        /// The request body is larger than AWS Cloud Extensions accepts.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ServiceUnavailableException">
        /// AWS Cloud Extensions can't serve the request now. Retry it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ThrottlingException">
        /// The call was throttled. Retry after the time Retry-After gives, when it is set. The
        /// reason says what throttled it.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.UpgradeRequiredException">
        /// The Extension needs a newer version of AWS Cloud Extensions. Upgrade it, or use an
        /// earlier version of the Extension.
        /// </exception>
        /// <exception cref="Amazon.AppConfigCloudExtension.Model.ValidationException">
        /// The request does not fit the operation's model. The message describes every failure
        /// and may change; read reason and errors to act on them.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appconfigcloudextension-2024-10-09/GetFlag">REST API Reference for GetFlag Operation</seealso>
        Task<GetFlagResponse> GetFlagAsync(GetFlagRequest request, CancellationToken cancellationToken = default(CancellationToken));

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
        [System.Diagnostics.CodeAnalysis.DynamicDependency(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties, typeof(AmazonAppConfigCloudExtensionConfig))]
        static ClientConfig IAmazonService.CreateDefaultClientConfig() => new AmazonAppConfigCloudExtensionConfig();

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2026:RequiresUnreferencedCode",
            Justification = "This suppression is here to ignore the warnings caused by CognitoSync. See justification in IAmazonService.")]
        static IAmazonService IAmazonService.CreateDefaultServiceClient(AWSCredentials awsCredentials, ClientConfig clientConfig)
        {
            var serviceClientConfig = clientConfig as AmazonAppConfigCloudExtensionConfig;
            if (serviceClientConfig == null)
            {
                throw new AmazonClientException("ClientConfig is not of type AmazonAppConfigCloudExtensionConfig to create AmazonAppConfigCloudExtensionClient");
            }

            return awsCredentials == null ?
                    new AmazonAppConfigCloudExtensionClient(serviceClientConfig) :
                    new AmazonAppConfigCloudExtensionClient(awsCredentials, serviceClientConfig);
        }
#pragma warning restore CA1033
#endif
    }
}
