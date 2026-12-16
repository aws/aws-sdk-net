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
using Amazon.Startups.Model;
using Amazon.Startups.Model.Internal.MarshallTransformations;
using Amazon.Startups.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Startups
{
    /// <summary>
    /// <para>Implementation for accessing Startups</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS Startups
    /// </summary>
    public partial class AmazonStartupsClient : AmazonServiceClient, IAmazonStartups
    {
        private static IServiceMetadata serviceMetadata = new AmazonStartupsMetadata();
        /// <summary>
        /// Constructs AmazonStartupsClient with the credentials loaded from the application's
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
        public AmazonStartupsClient() : base(new AmazonStartupsConfig()) { }

        /// <summary>
        /// Constructs AmazonStartupsClient with the credentials loaded from the application's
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
        public AmazonStartupsClient(RegionEndpoint region) : base(new AmazonStartupsConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonStartupsClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonStartupsClient Configuration Object</param>
        public AmazonStartupsClient(AmazonStartupsConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonStartupsClient(AWSCredentials credentials)
            : this(credentials, new AmazonStartupsConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonStartupsClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonStartupsConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Credentials and an
        /// AmazonStartupsClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonStartupsClient Configuration Object</param>
        public AmazonStartupsClient(AWSCredentials credentials, AmazonStartupsConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonStartupsClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonStartupsConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonStartupsClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonStartupsConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonStartupsClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonStartupsClient Configuration Object</param>
        public AmazonStartupsClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonStartupsConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonStartupsClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonStartupsConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonStartupsClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonStartupsConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonStartupsClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonStartupsClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonStartupsClient Configuration Object</param>
        public AmazonStartupsClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonStartupsConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonStartupsEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonStartupsAuthSchemeHandler());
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
        /// A startup-centric summary of the key spend metrics for your account
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpendSummary service method.</param>
        /// <returns>The response from the GetSpendSummary service method, as returned by Startups.</returns>
        /// <exception cref="Amazon.Startups.Model.AccessDeniedException">
        /// The calling identity has insufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Startups.Model.InternalServerException">
        /// An internal service error occurred.
        /// </exception>
        /// <exception cref="Amazon.Startups.Model.ThrottlingException">
        /// The request was throttled and should be retried.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/startups-2026-05-15/GetSpendSummary">REST API Reference for GetSpendSummary Operation</seealso>
        public virtual GetSpendSummaryResponse GetSpendSummary(GetSpendSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSpendSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSpendSummaryResponseUnmarshaller.Instance;

            return Invoke<GetSpendSummaryResponse>(request, options);
        }
#else
        internal virtual GetSpendSummaryResponse GetSpendSummary(GetSpendSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSpendSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSpendSummaryResponseUnmarshaller.Instance;

            return Invoke<GetSpendSummaryResponse>(request, options);
        }
#endif

        /// <summary>
        /// A startup-centric summary of the key spend metrics for your account
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSpendSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSpendSummary service method, as returned by Startups.</returns>
        /// <exception cref="Amazon.Startups.Model.AccessDeniedException">
        /// The calling identity has insufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.Startups.Model.InternalServerException">
        /// An internal service error occurred.
        /// </exception>
        /// <exception cref="Amazon.Startups.Model.ThrottlingException">
        /// The request was throttled and should be retried.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/startups-2026-05-15/GetSpendSummary">REST API Reference for GetSpendSummary Operation</seealso>
        public virtual Task<GetSpendSummaryResponse> GetSpendSummaryAsync(GetSpendSummaryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSpendSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSpendSummaryResponseUnmarshaller.Instance;

            return InvokeAsync<GetSpendSummaryResponse>(request, options, cancellationToken);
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
