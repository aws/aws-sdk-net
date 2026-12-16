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
using Amazon.JsonRpc10DataPlane.Model;
using Amazon.JsonRpc10DataPlane.Model.Internal.MarshallTransformations;
using Amazon.JsonRpc10DataPlane.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.JsonRpc10DataPlane
{
    /// <summary>
    /// <para>Implementation for accessing JsonRpc10DataPlane</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    /// </summary>
    public partial class AmazonJsonRpc10DataPlaneClient : AmazonServiceClient, IAmazonJsonRpc10DataPlane
    {
        private static IServiceMetadata serviceMetadata = new AmazonJsonRpc10DataPlaneMetadata();
        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with the credentials loaded from the application's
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
        public AmazonJsonRpc10DataPlaneClient() : base(new AmazonJsonRpc10DataPlaneConfig()) { }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with the credentials loaded from the application's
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
        public AmazonJsonRpc10DataPlaneClient(RegionEndpoint region) : base(new AmazonJsonRpc10DataPlaneConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonJsonRpc10DataPlaneClient Configuration Object</param>
        public AmazonJsonRpc10DataPlaneClient(AmazonJsonRpc10DataPlaneConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonJsonRpc10DataPlaneClient(AWSCredentials credentials)
            : this(credentials, new AmazonJsonRpc10DataPlaneConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonJsonRpc10DataPlaneClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonJsonRpc10DataPlaneConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Credentials and an
        /// AmazonJsonRpc10DataPlaneClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonJsonRpc10DataPlaneClient Configuration Object</param>
        public AmazonJsonRpc10DataPlaneClient(AWSCredentials credentials, AmazonJsonRpc10DataPlaneConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonJsonRpc10DataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonJsonRpc10DataPlaneConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonJsonRpc10DataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonJsonRpc10DataPlaneConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonJsonRpc10DataPlaneClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonJsonRpc10DataPlaneClient Configuration Object</param>
        public AmazonJsonRpc10DataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonJsonRpc10DataPlaneConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonJsonRpc10DataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonJsonRpc10DataPlaneConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonJsonRpc10DataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonJsonRpc10DataPlaneConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonJsonRpc10DataPlaneClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonJsonRpc10DataPlaneClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonJsonRpc10DataPlaneClient Configuration Object</param>
        public AmazonJsonRpc10DataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonJsonRpc10DataPlaneConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonJsonRpc10DataPlaneEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonJsonRpc10DataPlaneAuthSchemeHandler());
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
        /// From Amazon DynamoDB. Deserialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetItem service method.</param>
        /// <returns>The response from the GetItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetItem">REST API Reference for GetItem Operation</seealso>
        public virtual GetItemResponse GetItem(GetItemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetItemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetItemResponseUnmarshaller.Instance;

            return Invoke<GetItemResponse>(request, options);
        }
#else
        internal virtual GetItemResponse GetItem(GetItemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetItemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetItemResponseUnmarshaller.Instance;

            return Invoke<GetItemResponse>(request, options);
        }
#endif

        /// <summary>
        /// From Amazon DynamoDB. Deserialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetItem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetItem">REST API Reference for GetItem Operation</seealso>
        public virtual Task<GetItemResponse> GetItemAsync(GetItemRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetItemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetItemResponseUnmarshaller.Instance;

            return InvokeAsync<GetItemResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <returns>The response from the GetMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        public virtual GetMetricDataResponse GetMetricData(GetMetricDataRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricDataResponseUnmarshaller.Instance;

            return Invoke<GetMetricDataResponse>(request, options);
        }
#else
        internal virtual GetMetricDataResponse GetMetricData(GetMetricDataRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricDataResponseUnmarshaller.Instance;

            return Invoke<GetMetricDataResponse>(request, options);
        }
#endif

        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        public virtual Task<GetMetricDataResponse> GetMetricDataAsync(GetMetricDataRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricDataResponseUnmarshaller.Instance;

            return InvokeAsync<GetMetricDataResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <returns>The response from the Healthcheck service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        public virtual HealthcheckResponse Healthcheck(HealthcheckRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HealthcheckRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HealthcheckResponseUnmarshaller.Instance;

            return Invoke<HealthcheckResponse>(request, options);
        }
#else
        internal virtual HealthcheckResponse Healthcheck(HealthcheckRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HealthcheckRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HealthcheckResponseUnmarshaller.Instance;

            return Invoke<HealthcheckResponse>(request, options);
        }
#endif

        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the Healthcheck service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        public virtual Task<HealthcheckResponse> HealthcheckAsync(HealthcheckRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HealthcheckRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HealthcheckResponseUnmarshaller.Instance;

            return InvokeAsync<HealthcheckResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// From Amazon DynamoDB. Serialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutItem service method.</param>
        /// <returns>The response from the PutItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutItem">REST API Reference for PutItem Operation</seealso>
        public virtual PutItemResponse PutItem(PutItemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutItemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutItemResponseUnmarshaller.Instance;

            return Invoke<PutItemResponse>(request, options);
        }
#else
        internal virtual PutItemResponse PutItem(PutItemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutItemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutItemResponseUnmarshaller.Instance;

            return Invoke<PutItemResponse>(request, options);
        }
#endif

        /// <summary>
        /// From Amazon DynamoDB. Serialization of recursive structures.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutItem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutItem service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutItem">REST API Reference for PutItem Operation</seealso>
        public virtual Task<PutItemResponse> PutItemAsync(PutItemRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutItemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutItemResponseUnmarshaller.Instance;

            return InvokeAsync<PutItemResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <returns>The response from the PutMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        public virtual PutMetricDataResponse PutMetricData(PutMetricDataRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMetricDataResponseUnmarshaller.Instance;

            return Invoke<PutMetricDataResponse>(request, options);
        }
#else
        internal virtual PutMetricDataResponse PutMetricData(PutMetricDataRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMetricDataResponseUnmarshaller.Instance;

            return Invoke<PutMetricDataResponse>(request, options);
        }
#endif

        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutMetricData service method, as returned by JsonRpc10DataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/jsonrpc10dataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        public virtual Task<PutMetricDataResponse> PutMetricDataAsync(PutMetricDataRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMetricDataResponseUnmarshaller.Instance;

            return InvokeAsync<PutMetricDataResponse>(request, options, cancellationToken);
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
