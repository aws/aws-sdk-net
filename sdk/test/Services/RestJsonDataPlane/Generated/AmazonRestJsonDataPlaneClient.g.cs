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
using Amazon.RestJsonDataPlane.Model;
using Amazon.RestJsonDataPlane.Model.Internal.MarshallTransformations;
using Amazon.RestJsonDataPlane.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.RestJsonDataPlane
{
    /// <summary>
    /// <para>Implementation for accessing RestJsonDataPlane</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    /// </summary>
    public partial class AmazonRestJsonDataPlaneClient : AmazonServiceClient, IAmazonRestJsonDataPlane
    {
        private static IServiceMetadata serviceMetadata = new AmazonRestJsonDataPlaneMetadata();
        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with the credentials loaded from the application's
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
        public AmazonRestJsonDataPlaneClient() : base(new AmazonRestJsonDataPlaneConfig()) { }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with the credentials loaded from the application's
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
        public AmazonRestJsonDataPlaneClient(RegionEndpoint region) : base(new AmazonRestJsonDataPlaneConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonRestJsonDataPlaneClient Configuration Object</param>
        public AmazonRestJsonDataPlaneClient(AmazonRestJsonDataPlaneConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonRestJsonDataPlaneClient(AWSCredentials credentials)
            : this(credentials, new AmazonRestJsonDataPlaneConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonRestJsonDataPlaneClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonRestJsonDataPlaneConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Credentials and an
        /// AmazonRestJsonDataPlaneClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonRestJsonDataPlaneClient Configuration Object</param>
        public AmazonRestJsonDataPlaneClient(AWSCredentials credentials, AmazonRestJsonDataPlaneConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonRestJsonDataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonRestJsonDataPlaneConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonRestJsonDataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonRestJsonDataPlaneConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonRestJsonDataPlaneClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonRestJsonDataPlaneClient Configuration Object</param>
        public AmazonRestJsonDataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonRestJsonDataPlaneConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonRestJsonDataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonRestJsonDataPlaneConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonRestJsonDataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonRestJsonDataPlaneConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonRestJsonDataPlaneClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonRestJsonDataPlaneClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonRestJsonDataPlaneClient Configuration Object</param>
        public AmazonRestJsonDataPlaneClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonRestJsonDataPlaneConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonRestJsonDataPlaneEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonRestJsonDataPlaneAuthSchemeHandler());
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
        /// From Amazon S3. CopyObject serializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CopyObject service method.</param>
        /// <returns>The response from the CopyObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/CopyObject">REST API Reference for CopyObject Operation</seealso>
        public virtual CopyObjectResponse CopyObject(CopyObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CopyObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CopyObjectResponseUnmarshaller.Instance;

            return Invoke<CopyObjectResponse>(request, options);
        }
#else
        internal virtual CopyObjectResponse CopyObject(CopyObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CopyObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CopyObjectResponseUnmarshaller.Instance;

            return Invoke<CopyObjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// From Amazon S3. CopyObject serializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CopyObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CopyObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/CopyObject">REST API Reference for CopyObject Operation</seealso>
        public virtual Task<CopyObjectResponse> CopyObjectAsync(CopyObjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CopyObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CopyObjectResponseUnmarshaller.Instance;

            return InvokeAsync<CopyObjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricData service method.</param>
        /// <returns>The response from the GetMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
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
        /// <returns>The response from the GetMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetMetricData">REST API Reference for GetMetricData Operation</seealso>
        public virtual Task<GetMetricDataResponse> GetMetricDataAsync(GetMetricDataRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricDataResponseUnmarshaller.Instance;

            return InvokeAsync<GetMetricDataResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon S3 but with a buffered response payload to benchmark that path as
        /// well.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObject service method.</param>
        /// <returns>The response from the GetObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObject">REST API Reference for GetObject Operation</seealso>
        public virtual GetObjectResponse GetObject(GetObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetObjectResponseUnmarshaller.Instance;

            return Invoke<GetObjectResponse>(request, options);
        }
#else
        internal virtual GetObjectResponse GetObject(GetObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetObjectResponseUnmarshaller.Instance;

            return Invoke<GetObjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// As seen in Amazon S3 but with a buffered response payload to benchmark that path as
        /// well.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObject">REST API Reference for GetObject Operation</seealso>
        public virtual Task<GetObjectResponse> GetObjectAsync(GetObjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetObjectResponseUnmarshaller.Instance;

            return InvokeAsync<GetObjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObjectStreaming service method.</param>
        /// <returns>The response from the GetObjectStreaming service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObjectStreaming">REST API Reference for GetObjectStreaming Operation</seealso>
        public virtual GetObjectStreamingResponse GetObjectStreaming(GetObjectStreamingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetObjectStreamingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetObjectStreamingResponseUnmarshaller.Instance;

            return Invoke<GetObjectStreamingResponse>(request, options);
        }
#else
        internal virtual GetObjectStreamingResponse GetObjectStreaming(GetObjectStreamingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetObjectStreamingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetObjectStreamingResponseUnmarshaller.Instance;

            return Invoke<GetObjectStreamingResponse>(request, options);
        }
#endif

        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetObjectStreaming service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetObjectStreaming service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/GetObjectStreaming">REST API Reference for GetObjectStreaming Operation</seealso>
        public virtual Task<GetObjectStreamingResponse> GetObjectStreamingAsync(GetObjectStreamingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetObjectStreamingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetObjectStreamingResponseUnmarshaller.Instance;

            return InvokeAsync<GetObjectStreamingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// From Amazon S3. HeadObject deserializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HeadObject service method.</param>
        /// <returns>The response from the HeadObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/HeadObject">REST API Reference for HeadObject Operation</seealso>
        public virtual HeadObjectResponse HeadObject(HeadObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HeadObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HeadObjectResponseUnmarshaller.Instance;

            return Invoke<HeadObjectResponse>(request, options);
        }
#else
        internal virtual HeadObjectResponse HeadObject(HeadObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HeadObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HeadObjectResponseUnmarshaller.Instance;

            return Invoke<HeadObjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// From Amazon S3. HeadObject deserializes a large set of headers.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the HeadObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the HeadObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/HeadObject">REST API Reference for HeadObject Operation</seealso>
        public virtual Task<HeadObjectResponse> HeadObjectAsync(HeadObjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HeadObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HeadObjectResponseUnmarshaller.Instance;

            return InvokeAsync<HeadObjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// A response that only says "OK", if it can.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Healthcheck service method.</param>
        /// <returns>The response from the Healthcheck service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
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
        /// <returns>The response from the Healthcheck service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/Healthcheck">REST API Reference for Healthcheck Operation</seealso>
        public virtual Task<HealthcheckResponse> HealthcheckAsync(HealthcheckRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = HealthcheckRequestMarshaller.Instance;
            options.ResponseUnmarshaller = HealthcheckResponseUnmarshaller.Instance;

            return InvokeAsync<HealthcheckResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon CloudWatch.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMetricData service method.</param>
        /// <returns>The response from the PutMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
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
        /// <returns>The response from the PutMetricData service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutMetricData">REST API Reference for PutMetricData Operation</seealso>
        public virtual Task<PutMetricDataResponse> PutMetricDataAsync(PutMetricDataRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMetricDataRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMetricDataResponseUnmarshaller.Instance;

            return InvokeAsync<PutMetricDataResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutObject service method.</param>
        /// <returns>The response from the PutObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutObject">REST API Reference for PutObject Operation</seealso>
        public virtual PutObjectResponse PutObject(PutObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutObjectResponseUnmarshaller.Instance;

            return Invoke<PutObjectResponse>(request, options);
        }
#else
        internal virtual PutObjectResponse PutObject(PutObjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutObjectResponseUnmarshaller.Instance;

            return Invoke<PutObjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// As seen in Amazon S3. Object I/O is HTTP payload I/O, and is more of a function of
        /// network and checksum performance than serde. It is here because it's an important
        /// operation, for completeness.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutObject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutObject service method, as returned by RestJsonDataPlane.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/restjsondataplane-1999-12-31/PutObject">REST API Reference for PutObject Operation</seealso>
        public virtual Task<PutObjectResponse> PutObjectAsync(PutObjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutObjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutObjectResponseUnmarshaller.Instance;

            return InvokeAsync<PutObjectResponse>(request, options, cancellationToken);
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
