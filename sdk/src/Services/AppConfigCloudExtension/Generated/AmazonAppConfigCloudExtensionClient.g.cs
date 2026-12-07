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
using Amazon.AppConfigCloudExtension.Model;
using Amazon.AppConfigCloudExtension.Model.Internal.MarshallTransformations;
using Amazon.AppConfigCloudExtension.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.AppConfigCloudExtension
{
    /// <summary>
    /// <para>Implementation for accessing AppConfigCloudExtension</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Serves AWS AppConfig configurations and feature flags from a local cache through the
    /// AWS Cloud Extensions runtime. By default, send requests to http://localhost:5333/appconfig.
    /// </summary>
    public partial class AmazonAppConfigCloudExtensionClient : AmazonServiceClient, IAmazonAppConfigCloudExtension
    {
        private static IServiceMetadata serviceMetadata = new AmazonAppConfigCloudExtensionMetadata();
        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with the credentials loaded from the application's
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
        public AmazonAppConfigCloudExtensionClient() : base(new AmazonAppConfigCloudExtensionConfig()) { }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with the credentials loaded from the application's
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
        public AmazonAppConfigCloudExtensionClient(RegionEndpoint region) : base(new AmazonAppConfigCloudExtensionConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonAppConfigCloudExtensionClient Configuration Object</param>
        public AmazonAppConfigCloudExtensionClient(AmazonAppConfigCloudExtensionConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonAppConfigCloudExtensionClient(AWSCredentials credentials)
            : this(credentials, new AmazonAppConfigCloudExtensionConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAppConfigCloudExtensionClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonAppConfigCloudExtensionConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Credentials and an
        /// AmazonAppConfigCloudExtensionClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonAppConfigCloudExtensionClient Configuration Object</param>
        public AmazonAppConfigCloudExtensionClient(AWSCredentials credentials, AmazonAppConfigCloudExtensionConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonAppConfigCloudExtensionClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAppConfigCloudExtensionConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAppConfigCloudExtensionClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAppConfigCloudExtensionConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAppConfigCloudExtensionClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonAppConfigCloudExtensionClient Configuration Object</param>
        public AmazonAppConfigCloudExtensionClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonAppConfigCloudExtensionConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonAppConfigCloudExtensionClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAppConfigCloudExtensionConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAppConfigCloudExtensionClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAppConfigCloudExtensionConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAppConfigCloudExtensionClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAppConfigCloudExtensionClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonAppConfigCloudExtensionClient Configuration Object</param>
        public AmazonAppConfigCloudExtensionClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonAppConfigCloudExtensionConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAppConfigCloudExtensionEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAppConfigCloudExtensionAuthSchemeHandler());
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
        public virtual GetConfigurationResponse GetConfiguration(GetConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetConfigurationResponse>(request, options);
        }
#else
        internal virtual GetConfigurationResponse GetConfiguration(GetConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetConfigurationResponse>(request, options);
        }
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
        public virtual Task<GetConfigurationResponse> GetConfigurationAsync(GetConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetConfigurationResponse>(request, options, cancellationToken);
        }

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
        public virtual GetFlagResponse GetFlag(GetFlagRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFlagRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFlagResponseUnmarshaller.Instance;

            return Invoke<GetFlagResponse>(request, options);
        }
#else
        internal virtual GetFlagResponse GetFlag(GetFlagRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFlagRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFlagResponseUnmarshaller.Instance;

            return Invoke<GetFlagResponse>(request, options);
        }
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
        public virtual Task<GetFlagResponse> GetFlagAsync(GetFlagRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFlagRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFlagResponseUnmarshaller.Instance;

            return InvokeAsync<GetFlagResponse>(request, options, cancellationToken);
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
